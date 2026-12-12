using System.Collections;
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
    }
}
