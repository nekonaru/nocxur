using System;
using System.IO;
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
            var existing = AssetDatabase.LoadAssetAtPath<GameDatabase>(DatabasePath);
            if (existing != null)
            {
                Debug.Log("GameDatabase asset already exists, keeping designer values.");
                return;
            }
            var db = BalanceFactory.CreateDatabase();
            AssetDatabase.CreateAsset(db, DatabasePath);
        }

        private static void CreateScene(string sceneName, Action buildContents)
        {
            string path = $"Assets/_Game/Scenes/{sceneName}.unity";
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            buildContents();
            EditorSceneManager.SaveScene(scene, path);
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
                var rendererType = Type.GetType("UnityEngine.Rendering.Universal.Renderer2DData, Unity.RenderPipelines.Universal.Runtime")
                    ?? Type.GetType("UnityEngine.Rendering.Universal.Renderer2DData, Unity.RenderPipelines.Universal.Runtime, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null");
                if (rendererType == null)
                {
                    Debug.LogWarning("Nocxur setup: 2D renderer type not found, keeping built-in pipeline.");
                    return;
                }
                var rendererData = ScriptableObject.CreateInstance(rendererType);
                AssetDatabase.CreateAsset(rendererData, RendererPath);

                var pipelineType = Type.GetType("UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset, Unity.RenderPipelines.Universal.Runtime");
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

        private static void ApplyPlayerSettings()
        {
            PlayerSettings.companyName = "NekoNaru";
            PlayerSettings.productName = "Nocxur";
            PlayerSettings.bundleVersion = "0.1.0";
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
                var prop = so.FindProperty("m_ActiveInputHandler");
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
