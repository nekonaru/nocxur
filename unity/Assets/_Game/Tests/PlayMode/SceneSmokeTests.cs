using System.Collections;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using Nocxur.Presentation;

namespace Nocxur.PlayModeTests
{
    // PlayMode smoke tests: actually load the shipped scenes and run frames.
    // These catch runtime build errors (like the stuck menu) that EditMode
    // tests cannot see.
    public sealed class SceneSmokeTests
    {
        [UnityTest]
        public IEnumerator MenuSceneBuildsButtonsAtRuntime()
        {
            yield return SceneManager.LoadSceneAsync("MainMenu");
            for (int i = 0; i < 10; i++) yield return null;
            var buttons = Object.FindObjectsOfType<Button>();
            Assert.GreaterOrEqual(buttons.Length, 8);
        }

        [UnityTest]
        public IEnumerator MenuStartButtonLoadsArena()
        {
            yield return SceneManager.LoadSceneAsync("MainMenu");
            for (int i = 0; i < 10; i++) yield return null;
            Button start = null;
            foreach (var button in Object.FindObjectsOfType<Button>())
            {
                var label = button.GetComponentInChildren<Text>();
                if (label != null && label.text == Nocxur.UI.Localization.T("startNight")) { start = button; break; }
            }
            Assert.IsNotNull(start, "start button not found by label");
            var eventData = new PointerEventData(EventSystem.current);
            ExecuteEvents.Execute(start.gameObject, eventData, ExecuteEvents.pointerClickHandler);
            ArenaController arena = null;
            for (int frame = 0; frame < 600; frame++)
            {
                yield return null;
                arena = Object.FindObjectOfType<ArenaController>();
                if (arena != null) break;
            }
            Assert.IsNotNull(arena, "arena scene did not load after start click");
        }

        [UnityTest]
        public IEnumerator ArenaSceneRunsSimulationFrames()
        {
            yield return SceneManager.LoadSceneAsync("Arena");
            ArenaController arena = null;
            for (int frame = 0; frame < 900; frame++)
            {
                yield return null;
                if (arena == null) arena = Object.FindObjectOfType<ArenaController>();
                if (arena != null && arena.SimForTests != null && arena.SimForTests.Time > 2f)
                    break;
            }
            Assert.IsNotNull(arena);
            Assert.IsNotNull(arena.SimForTests);
            Assert.Greater(arena.SimForTests.Time, 1f);
            Assert.Greater(arena.SimForTests.Enemies.Count, 0);
        }

        private static bool ClickButtonByLabel(string label)
        {
            foreach (var button in Object.FindObjectsOfType<Button>())
            {
                var text = button.GetComponentInChildren<Text>();
                if (text != null && text.text == label)
                {
                    var eventData = new PointerEventData(EventSystem.current);
                    ExecuteEvents.Execute(button.gameObject, eventData, ExecuteEvents.pointerClickHandler);
                    return true;
                }
            }
            return false;
        }

        [UnityTest]
        public IEnumerator MenuPanelsOpenWithThumbnailsAndScrolling()
        {
            yield return SceneManager.LoadSceneAsync("MainMenu");
            for (int i = 0; i < 20; i++) yield return null;
            Assert.IsTrue(ClickButtonByLabel(Nocxur.UI.Localization.T("area")), "area button not found");
            for (int i = 0; i < 10; i++) yield return null;
            int thumbs = 0;
            foreach (var tr in Object.FindObjectsOfType<Transform>())
                if (tr.name == "AreaThumb") thumbs++;
            Assert.AreEqual(4, thumbs, "area rows should carry thumbnails");
            Assert.IsTrue(ClickButtonByLabel(Nocxur.UI.Localization.T("close")), "close button not found");
            for (int i = 0; i < 5; i++) yield return null;
            Assert.IsTrue(ClickButtonByLabel(Nocxur.UI.Localization.T("research")), "research button not found");
            for (int i = 0; i < 15; i++) yield return null;
            var scroll = Object.FindObjectOfType<ScrollRect>();
            Assert.IsNotNull(scroll, "panel scroll rect not found");
            Assert.Greater(scroll.content.rect.height, 1500f, "research content should grow past the viewport instead of compressing rows");
        }

        [UnityTest]
        public IEnumerator BossBannerShowsAndEliteNamesLocalize()
        {
            yield return SceneManager.LoadSceneAsync("Arena");
            ArenaController arena = null;
            for (int frame = 0; frame < 600 && arena == null; frame++)
            {
                yield return null;
                arena = Object.FindObjectOfType<ArenaController>();
            }
            Assert.IsNotNull(arena);
            var arenaType = typeof(ArenaController);
            var showMethod = arenaType.GetMethod("ShowBossBanner", BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.IsNotNull(showMethod);
            showMethod.Invoke(arena, new object[] { "BOSS\nTest", Color.gold });
            yield return null;
            var bannerField = arenaType.GetField("bossBanner", BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.IsNotNull(bannerField);
            var banner = bannerField.GetValue(arena) as Text;
            Assert.IsNotNull(banner);
            Assert.IsTrue(banner.gameObject.activeSelf);
            Assert.AreEqual("BOSS\nTest", banner.text);
            var eliteMethod = arenaType.GetMethod("EliteName", BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.IsNotNull(eliteMethod);
            string eliteName = eliteMethod.Invoke(arena, new object[] { "eliteCharger" }) as string;
            Assert.AreNotEqual("elite_ashKnight", eliteName);
            Assert.Greater(eliteName.Length, 0);
        }
    }
}
