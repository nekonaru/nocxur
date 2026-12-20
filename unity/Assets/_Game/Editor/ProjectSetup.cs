using System;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using Nocxur.Data;
using Nocxur.Presentation;
using Nocxur.UI;

namespace Nocxur.EditorTools
{
    // One-shot project setup for batchmode and for humans opening the editor:
    // creates data assets, the three minimal scenes, URP pipeline, player
    // settings, and the build scene list. Scenes stay minimal on purpose;
    // controllers build their UI and visuals from code at runtime.
    public static class ProjectSetup
    {
        private const string DatabasePath = "Assets/_Game/Resources/GameDatabase.asset";
        private const string PipelinePath = "Assets/_Game/Settings/URPAsset.asset";
        private const string RendererPath = "Assets/_Game/Settings/Renderer2D.asset";

        [MenuItem("Nocxur/Setup Project")]
        public static void SetupAll()
        {
            EnsureFolders();
            CreateDatabaseAsset();
            var dbAsset = AssetDatabase.LoadAssetAtPath<GameDatabase>(DatabasePath);
            if (dbAsset != null)
            {
                CsvImporter.ImportAll(dbAsset);
                var errors = DataValidator.Validate(dbAsset);
                foreach (string error in errors) Debug.LogError("Balance validation: " + error);
                if (errors.Count > 0) throw new InvalidOperationException($"Balance validation failed with {errors.Count} error(s).");
                EditorUtility.SetDirty(dbAsset);
            }
            ConfigureCc0Imports();
            CreateScenes();
            TryCreateUrpPipeline();
            ApplyPlayerSettings();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("Nocxur project setup complete.");
        }

        public static void RunFromCommandLine()
        {
            try
            {
                SetupAll();
                EditorApplication.Exit(0);
            }
            catch (Exception e)
            {
                Debug.LogError("Nocxur setup failed: " + e);
                EditorApplication.Exit(1);
            }
        }

        private static void EnsureFolders()
        {
            foreach (string folder in new[]
            {
                "Assets/_Game", "Assets/_Game/Resources", "Assets/_Game/Scenes",
                "Assets/_Game/Settings", "Assets/_Game/ScriptableObjects",
            })
            {
                if (!AssetDatabase.IsValidFolder(folder)) AssetDatabase.CreateFolder(Path.GetDirectoryName(folder) ?? "Assets", Path.GetFileName(folder));
            }
        }

        private static void CreateDatabaseAsset()
        {
            var fresh = BalanceFactory.CreateDatabase();
            var existing = AssetDatabase.LoadAssetAtPath<GameDatabase>(DatabasePath);
            if (existing != null)
            {
                // Refresh entry lists from the factory so new content lands in
                // the asset without manual inspector work.
                existing.enemies = fresh.enemies;
                existing.weapons = fresh.weapons;
                existing.passives = fresh.passives;
                existing.characters = fresh.characters;
                existing.areas = fresh.areas;
                existing.trials = fresh.trials;
                existing.relics = fresh.relics;
                existing.researchNodes = fresh.researchNodes;
                EditorUtility.SetDirty(existing);
                Debug.Log("GameDatabase asset refreshed from BalanceFactory.");
                return;
            }
            AssetDatabase.CreateAsset(fresh, DatabasePath);
        }

        private static void CreateScene(string sceneName, Action buildContents)
        {
            string path = $"Assets/_Game/Scenes/{sceneName}.unity";
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            buildContents();
            EditorSceneManager.SaveScene(scene, path);
        }

        private static void ConfigureCc0Imports()
        {
            string folder = "Assets/_Game/Resources/CC0";
            if (!AssetDatabase.IsValidFolder(folder)) return;
            foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { folder }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                var importer = AssetImporter.GetAtPath(path) as TextureImporter;
                if (importer == null) continue;
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.spritePixelsPerUnit = 16f;
                importer.filterMode = FilterMode.Point;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.wrapMode = path.Contains("floor_") ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;
                // Ground compositing reads pixels on the ArenaController side.
                importer.isReadable = path.Contains("floor_");
                importer.alphaIsTransparency = true;
                EditorUtility.SetDirty(importer);
                importer.SaveAndReimport();
            }
        }

        private static void CreateScenes()
        {
            CreateScene("Boot", () =>
            {
                var go = new GameObject("Boot");
                go.AddComponent<BootController>();
                var camGo = new GameObject("Main Camera") { tag = "MainCamera" };
                var cam = camGo.AddComponent<Camera>();
                cam.backgroundColor = new Color(0.106f, 0.063f, 0.204f);
                cam.orthographic = true;
            });
            CreateScene("MainMenu", () =>
            {
                var go = new GameObject("Menu");
                go.AddComponent<MenuController>();
                var camGo = new GameObject("Main Camera") { tag = "MainCamera" };
                var cam = camGo.AddComponent<Camera>();
                cam.backgroundColor = new Color(0.059f, 0.106f, 0.239f);
                cam.orthographic = true;
            });
            CreateScene("Arena", () =>
            {
                var camGo = new GameObject("Main Camera") { tag = "MainCamera" };
                var cam = camGo.AddComponent<Camera>();
                cam.backgroundColor = new Color(0.059f, 0.106f, 0.239f);
                cam.orthographic = true;
                cam.orthographicSize = 5.4f;
                camGo.AddComponent<AudioListener>();
                var pixelType = FindTypeByName("PixelPerfectCamera");
                if (pixelType != null)
                {
                    var pixel = camGo.AddComponent(pixelType);
                    void TrySet(string prop, object value)
                    {
                        var pi = pixelType.GetProperty(prop);
                        if (pi != null && pi.CanWrite) pi.SetValue(pixel, value);
                    }
                    TrySet("assetsPPU", 16);
                    TrySet("upscaleRenderTexture", true);
                    TrySet("pixelSnapping", true);
                }
                var go = new GameObject("Arena");
                go.AddComponent<ArenaController>();
            });

            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene("Assets/_Game/Scenes/Boot.unity", true),
                new EditorBuildSettingsScene("Assets/_Game/Scenes/MainMenu.unity", true),
                new EditorBuildSettingsScene("Assets/_Game/Scenes/Arena.unity", true),
            };
        }

        private static void TryCreateUrpPipeline()
        {
            try
            {
                if (AssetDatabase.LoadAssetAtPath<ScriptableObject>(PipelinePath) != null) return;
                var rendererType = FindTypeByName("Renderer2DData") ?? FindTypeByName("UniversalRenderer2DData");
                if (rendererType == null)
                {
                    Debug.LogWarning("Nocxur setup: 2D renderer type not found, keeping built-in pipeline.");
                    return;
                }
                var rendererData = ScriptableObject.CreateInstance(rendererType);
                AssetDatabase.CreateAsset(rendererData, RendererPath);

                var pipelineType = FindTypeByName("UniversalRenderPipelineAsset");
                var pipelineAsset = ScriptableObject.CreateInstance(pipelineType);
                var so = new SerializedObject(pipelineAsset);
                var listProp = so.FindProperty("m_RendererDataList");
                if (listProp != null)
                {
                    listProp.arraySize = 1;
                    listProp.GetArrayElementAtIndex(0).objectReferenceValue = rendererData;
                    so.ApplyModifiedPropertiesWithoutUndo();
                }
                AssetDatabase.CreateAsset(pipelineAsset, PipelinePath);

                var graphics = GraphicsSettings.GetGraphicsSettings();
                var gso = new SerializedObject(graphics);
                var pipeProp = gso.FindProperty("m_CustomRenderPipeline");
                if (pipeProp != null)
                {
                    pipeProp.objectReferenceValue = pipelineAsset;
                    gso.ApplyModifiedPropertiesWithoutUndo();
                }
                Debug.Log("Nocxur setup: URP pipeline assigned.");
            }
            catch (Exception e)
            {
                Debug.LogWarning("Nocxur setup: URP creation skipped (" + e.Message + "). Built-in pipeline still works for sprites.");
            }
        }

        private static Type FindTypeByName(string simpleName)
        {
            foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                Type[] types;
                try { types = assembly.GetTypes(); }
                catch (ReflectionTypeLoadException ex) { types = ex.Types; }
                catch { continue; }
                foreach (var t in types)
                {
                    if (t != null && t.Name == simpleName) return t;
                }
            }
            return null;
        }

        private static void ApplyPlayerSettings()
        {
            PlayerSettings.companyName = "NekoNaru";
            PlayerSettings.productName = "Nocxur";
            PlayerSettings.bundleVersion = "1.43.0";
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.nekonaru.nocxur");
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel25;
            SetActiveInputHandlerBoth();
            QualitySettings.vSyncCount = 0;
        }

        private static void SetActiveInputHandlerBoth()
        {
            // Unity 6 removed PlayerSettings.activeInputHandler. The serialized
            // project settings asset still carries m_ActiveInputHandler:
            // 0 = old, 1 = new, 2 = both. We need both for keyboard testing in
            // the editor plus Input System touch and UI on device.
            try
            {
                var asset = AssetDatabase.LoadMainAssetAtPath("ProjectSettings/ProjectSettings.asset");
                if (asset == null) return;
                var so = new SerializedObject(asset);
                var prop = so.FindProperty("activeInputHandler") ?? so.FindProperty("m_ActiveInputHandler");
                if (prop != null)
                {
                    prop.intValue = 2;
                    so.ApplyModifiedPropertiesWithoutUndo();
                }
            }
            catch (Exception e)
            {
                Debug.LogWarning("Nocxur setup: could not set active input handler (" + e.Message + ").");
            }
        }
    }
}
