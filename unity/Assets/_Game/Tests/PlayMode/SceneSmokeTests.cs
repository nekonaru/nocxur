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
        public IEnumerator WeaponOrbsAndBossTicksExist()
        {
            yield return SceneManager.LoadSceneAsync("Arena");
            ArenaController arena = null;
            for (int frame = 0; frame < 900; frame++)
            {
                yield return null;
                if (arena == null) arena = Object.FindObjectOfType<ArenaController>();
                if (arena != null && arena.SimForTests != null && arena.SimForTests.Time > 1f) break;
            }
            Assert.IsNotNull(arena);
            var arenaType = typeof(ArenaController);
            var orbField = arenaType.GetField("weaponOrbViews", BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.IsNotNull(orbField);
            var orbs = orbField.GetValue(arena) as IList;
            Assert.IsNotNull(orbs);
            Assert.AreEqual(arena.SimForTests.Weapons.Count, orbs.Count, "one orbit orb per owned weapon");
            Assert.Greater(orbs.Count, 0);
            foreach (object orbObj in orbs)
            {
                var orbGo = orbObj as GameObject;
                Assert.IsTrue(orbGo.activeSelf);
            }
            var bossRootField = arenaType.GetField("bossBarRoot", BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.IsNotNull(bossRootField);
            var bossRoot = bossRootField.GetValue(arena) as GameObject;
            Assert.IsNotNull(bossRoot);
            int ticks = 0;
            foreach (Transform child in bossRoot.transform) if (child.name == "PhaseTick") ticks++;
            Assert.AreEqual(2, ticks, "boss bar should carry both phase ticks");
        }

        [UnityTest]
        public IEnumerator DashSpawnsGhostAfterimages()
        {
            yield return SceneManager.LoadSceneAsync("Arena");
            ArenaController arena = null;
            for (int frame = 0; frame < 900; frame++)
            {
                yield return null;
                if (arena == null) arena = Object.FindObjectOfType<ArenaController>();
                if (arena != null && arena.SimForTests != null && arena.SimForTests.Time > 1f) break;
            }
            Assert.IsNotNull(arena);
            var sim = arena.SimForTests;
            Assert.IsNotNull(sim);
            var particlesField = typeof(ArenaController).GetField("particles", BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.IsNotNull(particlesField);
            bool found = false;
            for (int frame = 0; frame < 90 && !found; frame++)
            {
                sim.dashTimer = 0.5f;
                yield return null;
                var particles = particlesField.GetValue(arena) as IList;
                foreach (object pt in particles)
                {
                    var alphaField = pt.GetType().GetField("alphaMul");
                    if (alphaField != null && System.Math.Abs((float)alphaField.GetValue(pt) - 0.45f) < 0.01f) { found = true; break; }
                }
            }
            Assert.IsTrue(found, "dash should spawn ghost afterimage particles");
        }

        [UnityTest]
        public IEnumerator DamagedEnemyShowsHealthBar()
        {
            yield return SceneManager.LoadSceneAsync("Arena");
            ArenaController arena = null;
            for (int frame = 0; frame < 900; frame++)
            {
                yield return null;
                if (arena == null) arena = Object.FindObjectOfType<ArenaController>();
                if (arena != null && arena.SimForTests != null && arena.SimForTests.Enemies.Count > 0) break;
            }
            Assert.IsNotNull(arena);
            var sim = arena.SimForTests;
            Assert.IsNotNull(sim);
            var enemy = sim.Enemies[0];
            enemy.hp = enemy.maxHp * 0.75f;
            var arenaType = typeof(ArenaController);
            var bgField = arenaType.GetField("hpBarBgViews", BindingFlags.NonPublic | BindingFlags.Instance);
            var fgField = arenaType.GetField("hpBarFgViews", BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.IsNotNull(bgField);
            Assert.IsNotNull(fgField);
            int barCount = 0;
            for (int frame = 0; frame < 120; frame++)
            {
                yield return null;
                var bg = bgField.GetValue(arena) as System.Collections.IDictionary;
                if (bg != null && bg.Count > 0) { barCount = bg.Count; break; }
            }
            Assert.Greater(barCount, 0, "damaged enemy should gain a health bar");
            var bgDict = bgField.GetValue(arena) as System.Collections.IDictionary;
            var fgDict = fgField.GetValue(arena) as System.Collections.IDictionary;
            Assert.AreEqual(bgDict.Count, fgDict.Count);
            foreach (System.Collections.DictionaryEntry entry in bgDict)
            {
                var bgGo = entry.Value as GameObject;
                var fgGo = fgDict[entry.Key] as GameObject;
                Assert.IsTrue(bgGo.activeSelf);
                Assert.IsTrue(fgGo.activeSelf);
                Assert.Less(fgGo.transform.localScale.x, bgGo.transform.localScale.x);
                break;
            }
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
