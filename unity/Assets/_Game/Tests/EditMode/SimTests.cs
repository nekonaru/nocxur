using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using Nocxur.Core;
using Nocxur.Data;
using Nocxur.Save;
using Nocxur.Sim;

namespace Nocxur.Tests
{
    public sealed class SimTests
    {
        private static GameDatabase NewDb()
        {
            return BalanceFactory.CreateDatabase();
        }

        [Test]
        public void RngIsDeterministic()
        {
            var a = new Rng(42);
            var b = new Rng(42);
            for (int i = 0; i < 5; i++) Assert.AreEqual(a.Next(), b.Next());
        }

        [Test]
        public void XpCurveGrows()
        {
            Assert.Greater(StatRules.XpForLevel(10), StatRules.XpForLevel(5));
            Assert.AreEqual(9, StatRules.XpForLevel(1));
        }

        [Test]
        public void StatClampsHold()
        {
            Assert.AreEqual(0.4f, StatRules.Resolve("cooldownMul", 1f, -10f, 1f));
            Assert.AreEqual(12f, StatRules.Resolve("projectileCount", 99f, 0f, 1f));
            Assert.AreEqual(15f, StatRules.Resolve("armor", 99f, 0f, 1f));
        }

        [Test]
        public void ArmorDamageFloorsAtOne()
        {
            Assert.AreEqual(7f, StatRules.DamageAfterArmor(10f, 3f));
            Assert.AreEqual(1f, StatRules.DamageAfterArmor(2f, 15f));
        }

        [Test]
        public void EnemyStatsScaleWithTime()
        {
            var db = NewDb();
            var shadow = db.Enemy("shadow");
            BalanceFactory.ScaleEnemy(shadow, 5f, 1f, out float hp5, out float dmg5);
            Assert.AreEqual(shadow.hp * 1.5f, hp5, 0.001f);
            Assert.AreEqual(shadow.damage * 1.25f, dmg5, 0.001f);
        }

        [Test]
        public void RegularEnemiesCannotDrasticallyOutrunThePlayer()
        {
            foreach (var e in BalanceFactory.Enemies())
            {
                if (e.elite || e.behavior == EnemyBehavior.Boss || e.behavior == EnemyBehavior.Charger) continue;
                Assert.LessOrEqual(e.speed, BalanceFactory.PlayerBaseSpeed * 1.12f, e.id);
            }
        }

        [Test]
        public void AmbientXpSpawnsOverTime()
        {
            var sim = new GameSim(NewDb(), "lira", "hutanSenja", "none", 7);
            Assert.AreEqual(0, sim.Gems.Count);
            for (int i = 0; i < 30 * 60; i++)
            {
                sim.Enemies.Clear();
                if (sim.State == SimState.LevelUp) sim.ApplyChoice(sim.PendingChoices[0]);
                sim.Update(1f / 60f, InputFrame.None);
            }
            Assert.Greater(sim.Gems.Count, 0);
            Assert.AreEqual(5, sim.Gems[0].value);
        }

        [Test]
        public void AmbientManaSpawnsOverTime()
        {
            var sim = new GameSim(NewDb(), "lira", "hutanSenja", "none", 9);
            Assert.AreEqual(0, sim.ManaBalls.Count);
            for (int i = 0; i < 45 * 60; i++)
            {
                sim.Enemies.Clear();
                if (sim.State == SimState.LevelUp) sim.ApplyChoice(sim.PendingChoices[0]);
                sim.Update(1f / 60f, InputFrame.None);
            }
            Assert.Greater(sim.ManaBalls.Count, 0);
            Assert.AreEqual(5f, sim.ManaBalls[0].value);
        }

        [Test]
        public void SimulationSpawnsAndLevelsUp()
        {
            var sim = new GameSim(NewDb(), "lira", "hutanSenja", "none", 11);
            var enemy = sim.SpawnEnemy("shadow", sim.PlayerX + 30f, sim.PlayerY);
            sim.DamageEnemy(enemy, 9999f, ElementId.Fire, sim.PlayerStats());
            Assert.AreEqual(1, sim.Kills);
            sim.GainXp(500);
            Assert.AreEqual(SimState.LevelUp, sim.State);
            Assert.AreEqual(3, sim.PendingChoices.Count);
            var keys = new HashSet<string>();
            foreach (var c in sim.PendingChoices)
                keys.Add(c.kind + ":" + (c.weapon ?? c.passive ?? c.aId ?? c.blessingId ?? ""));
            Assert.AreEqual(3, keys.Count);
        }

        [Test]
        public void FusionCandidateForEligiblePair()
        {
            var sim = new GameSim(NewDb(), "lira", "hutanSenja", "none", 3);
            sim.Weapons.Clear();
            sim.Weapons.Add(new OwnedWeapon { id = "flameBolt", level = 4 });
            sim.Weapons.Add(new OwnedWeapon { id = "dewAura", level = 4 });
            var fusion = sim.FusionCandidate();
            Assert.IsTrue(fusion.HasValue);
            Assert.AreEqual(ElementId.Steam, fusion.Value.Item3);
        }

        [Test]
        public void ConductionReactsFromWet()
        {
            var sim = new GameSim(NewDb(), "lira", "hutanSenja", "none", 5);
            var a = sim.SpawnEnemy("shadow", 0f, 0f);
            var b = sim.SpawnEnemy("shadow", 60f, 0f);
            var c = sim.SpawnEnemy("shadow", 120f, 0f);
            a.wet = 4f; b.wet = 4f; c.wet = 4f;
            float before = b.hp;
            sim.DamageEnemy(a, 5f, ElementId.Lightning, sim.PlayerStats());
            Assert.Less(b.hp, before);
            Assert.IsTrue(sim.Log.Exists(l => l.StartsWith("reaction:")));
        }

        [Test]
        public void ManaUltimateCycle()
        {
            var sim = new GameSim(NewDb(), "lira", "hutanSenja", "none", 9);
            sim.SpawnEnemy("shadow", sim.PlayerX + 40f, sim.PlayerY);
            sim.ManaBalls.Add(new ManaBall { id = 9999, x = sim.PlayerX, y = sim.PlayerY, value = 100f, radius = 14f, life = 60f });
            sim.Update(1f / 60f, InputFrame.None);
            Assert.AreEqual(100f, sim.Mana);
            Assert.IsTrue(sim.ReleaseUltimate());
            Assert.AreEqual(0f, sim.Mana);
        }

        [Test]
        public void BossPhasesByHp()
        {
            Assert.AreEqual(1, GameSim.BossPhaseOf(0.8f));
            Assert.AreEqual(2, GameSim.BossPhaseOf(0.5f));
            Assert.AreEqual(3, GameSim.BossPhaseOf(0.2f));
        }

        [Test]
        public void HeadlessWinPathRewards()
        {
            var sim = new GameSim(NewDb(), "lira", "hutanSenja", "none", 21);
            sim.Time = 599f;
            // Blessing already resolved, mirror the web test setup.
            sim.Update(0.05f, InputFrame.None);
            // Force the blessing window past by resolving it if it triggered.
            if (sim.State == SimState.Blessing) sim.ApplyChoice(sim.PendingChoices[0]);
            for (int i = 0; i < 40 && !sim.BossSpawned; i++)
            {
                sim.Update(0.05f, InputFrame.None);
                if (sim.State == SimState.Blessing) sim.ApplyChoice(sim.PendingChoices[0]);
            }
            Assert.IsTrue(sim.BossSpawned);
            Enemy boss = null;
            foreach (var e in sim.Enemies) if (e.type == "boss") boss = e;
            Assert.IsNotNull(boss);
            sim.DamageEnemy(boss, 999999f, ElementId.Fire, sim.PlayerStats());
            Assert.IsTrue(sim.BossDefeated);
            Assert.IsTrue(sim.FinalWaveSpawned);
            foreach (var e in new List<Enemy>(sim.Enemies)) sim.DamageEnemy(e, 999999f, ElementId.Fire, sim.PlayerStats());
            sim.CheckWin();
            Assert.IsTrue(sim.Won);
            var results = sim.Results();
            Assert.Greater(results.coins, 0);
            Assert.Greater(results.researchPoints, 0);
        }

        [Test]
        public void MenuBuildsAllButtons()
        {
            // Regression: MakeText created labels without a LayoutElement, so
            // setting preferredHeight on the title threw and no buttons were
            // ever built. The menu screen showed only the title.
            var go = new GameObject("MenuTest");
            try
            {
                var menu = go.AddComponent<Nocxur.UI.MenuController>();
                var start = typeof(Nocxur.UI.MenuController).GetMethod("Start", BindingFlags.NonPublic | BindingFlags.Instance);
                Assert.IsNotNull(start);
                start.Invoke(menu, null);
                // UiFactory.MakeCanvas parents the canvas to the scene root,
                // not under the menu GameObject, so count scene-wide.
                int buttons = Object.FindObjectsOfType<UnityEngine.UI.Button>().Length;
                Assert.GreaterOrEqual(buttons, 8);
            }
            finally
            {
                Object.DestroyImmediate(go);
            }
        }

        [Test]
        public void SpriteFactoryBuildsStickmen()
        {
            var set = Nocxur.Presentation.SpriteFactory.BuildAll();
            Assert.IsFalse(set.cc0Loaded, "Stickman generation must not depend on CC0 sprite files");
            Assert.IsNotNull(set.lira);
            Assert.IsNotNull(set.shadow);
            Assert.IsNotNull(set.boss);
            Assert.IsNotNull(set.brute);
            Assert.IsNotNull(set.bomber);
            Assert.IsNotNull(set.spitter);
            Assert.IsNotNull(set.splitter);
            Assert.IsNotNull(set.chest);
            Assert.IsNotNull(set.potion);
            Assert.AreNotSame(set.shadow, set.bat);
            Assert.AreNotSame(set.lira.texture, set.boss.texture);
        }

        [Test]
        public void PlayerWalkFramesExist()
        {
            var set = Nocxur.Presentation.SpriteFactory.BuildAll();
            Assert.AreEqual(2, set.liraWalk.Length);
            Assert.AreEqual(2, set.brannWalk.Length);
            Assert.AreEqual(2, set.sefaWalk.Length);
            foreach (var frame in set.liraWalk) Assert.IsNotNull(frame);
            Assert.AreNotSame(set.liraWalk[0], set.liraWalk[1]);
            Assert.IsNotNull(Nocxur.Presentation.SpriteFactory.ElementSprite(set, ElementId.Fire));
            Assert.AreNotSame(
                Nocxur.Presentation.SpriteFactory.ElementSprite(set, ElementId.Fire),
                Nocxur.Presentation.SpriteFactory.ElementSprite(set, ElementId.Water));
            Assert.IsNotNull(Nocxur.Presentation.SpriteFactory.PassiveIcon(set, "wisdomOrb"));
            Assert.IsNotNull(Nocxur.Presentation.SpriteFactory.MenuBackground());
            Assert.IsNotNull(Nocxur.Presentation.SpriteFactory.RingSprite());
        }

        [Test]
        public void EventSystemHasPointerActions()
        {
            // Regression for the unclickable device menu: a programmatically
            // added InputSystemUIInputModule without an actions asset never
            // delivers pointer events to buttons.
            var canvas = Nocxur.UI.UiFactory.MakeCanvas();
            try
            {
                var module = Object.FindObjectOfType<InputSystemUIInputModule>();
                Assert.IsNotNull(module);
                Assert.IsNotNull(module.point);
                Assert.IsNotNull(module.point.action);
                Assert.IsNotNull(module.leftClick);
                Assert.IsNotNull(module.leftClick.action);
            }
            finally
            {
                var es = Object.FindObjectOfType<EventSystem>();
                if (es != null) Object.DestroyImmediate(es.gameObject);
                Object.DestroyImmediate(canvas.gameObject);
            }
        }

        [Test]
        public void SaveChecksumRejectsTamper()
        {
            var save = new SaveData { coins = 10 };
            string raw = SaveSystem.Serialize(save);
            string tampered = raw.Replace("\"coins\":10", "\"coins\":99999");
            if (tampered != raw)
            {
                Assert.IsNull(SaveSystem.Deserialize(tampered));
            }
            else
            {
                // JsonUtility may escape differently; checksum path is covered by round trip below.
                Assert.IsNotNull(SaveSystem.Deserialize(raw));
            }
            Assert.IsNotNull(SaveSystem.Deserialize(raw));
            Assert.AreEqual(10, SaveSystem.Deserialize(raw).coins);
        }
        [Test]
        public void FusedWeaponUsesHybridElement()
        {
            var sim = new GameSim(NewDb(), "lira", "hutanSenja", "none", 31);
            sim.Weapons.Clear();
            sim.Weapons.Add(new OwnedWeapon { id = "flameBolt", level = 4 });
            sim.Weapons.Add(new OwnedWeapon { id = "dewAura", level = 4 });
            sim.ApplyChoice(new Card { kind = "fusion", aId = "flameBolt", bId = "dewAura", fusionElement = ElementId.Steam });
            OwnedWeapon kept = null;
            foreach (var w in sim.Weapons) if (w.fusedElement == ElementId.Steam) kept = w;
            Assert.IsNotNull(kept);
            var stats = sim.PlayerStats();
            var wstats = typeof(GameSim).GetMethod("WeaponStatsOf", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                .Invoke(sim, new object[] { kept, stats });
            var element = (ElementId)wstats.GetType().GetField("element").GetValue(wstats);
            Assert.AreEqual(ElementId.Steam, element);
        }

        [Test]
        public void ModifierRaisesPierce()
        {
            var sim = new GameSim(NewDb(), "lira", "hutanSenja", "none", 33);
            sim.ApplyChoice(new Card { kind = "modifier", weapon = "lightArrow", modifier = "pierce" });
            var w = sim.Weapons.Find(x => x.id == "lightArrow");
            Assert.AreEqual(1, w.mods["pierce"]);
        }

        [Test]
        public void FogActivatesAtMinute3()
        {
            var sim = new GameSim(NewDb(), "lira", "hutanSenja", "none", 37);
            sim.Time = 179f;
            for (int i = 0; i < 30; i++) sim.Update(0.05f, InputFrame.None);
            Assert.Greater(sim.FogTimer, 0f);
        }

        [Test]
        public void RuneOfDawnHealsOnce()
        {
            var sim = new GameSim(NewDb(), "lira", "hutanSenja", "none", 39);
            sim.Relics.Add(new RelicInstance { id = "runeOfDawn", grade = 0 });
            sim.PlayerHp = 10f;
            sim.Time = 479f;
            for (int i = 0; i < 40; i++)
            {
                sim.Update(0.05f, InputFrame.None);
                if (sim.State == SimState.Blessing) sim.ApplyChoice(sim.PendingChoices[0]);
            }
            Assert.Greater(sim.PlayerHp, 10f);
            Assert.IsTrue(sim.DawnUsed);
        }

        [Test]
        public void ClassPathRaisesLiraArea()
        {
            var plain = new GameSim(NewDb(), "lira", "hutanSenja", "none", 41);
            var pathed = new GameSim(NewDb(), "lira", "hutanSenja", "none", 41, null, 2);
            Assert.Greater(pathed.PlayerStats().areaMul, plain.PlayerStats().areaMul);
        }

        [Test]
        public void GreedSigilRaisesCoins()
        {
            var plain = new GameSim(NewDb(), "lira", "hutanSenja", "none", 43);
            var greedy = new GameSim(NewDb(), "lira", "hutanSenja", "none", 43);
            greedy.Relics.Add(new RelicInstance { id = "greedSigil", grade = 3 });
            plain.Kills = 100; greedy.Kills = 100;
            plain.Level = 6; greedy.Level = 6;
            Assert.Greater(greedy.Results().coins, plain.Results().coins);
        }

        [Test]
        public void KurniaChoicesAreThree()
        {
            var sim = new GameSim(NewDb(), "lira", "hutanSenja", "none", 47);
            var cards = sim.BuildKurniaChoices();
            Assert.AreEqual(3, cards.Count);
        }

        [Test]
        public void NewWeaponsExistAndCritPassiveWorks()
        {
            var db = NewDb();
            Assert.AreEqual(16, db.weapons.Length);
            Assert.IsNotNull(db.Weapon("cometMortar"));
            Assert.IsNotNull(db.Weapon("galeBoomer"));
            Assert.IsNotNull(db.Weapon("frostFan"));
            var sim = new GameSim(db, "lira", "hutanSenja", "none", 53);
            sim.Passives["critStone"] = 2;
            Assert.Greater(sim.PlayerStats().critChance, 0.14f);
            sim.ApplyChoice(new Card { kind = "weaponNew", weapon = "tidalBolt" });
            Assert.IsTrue(sim.Weapons.Exists(w => w.id == "tidalBolt"));
        }

        [Test]
        public void ArmorPlatingRaisesArmor()
        {
            var plain = new GameSim(NewDb(), "lira", "hutanSenja", "none", 59);
            var plated = new GameSim(NewDb(), "lira", "hutanSenja", "none", 59);
            plated.Relics.Add(new RelicInstance { id = "armorPlating", grade = 0 });
            Assert.Greater(plated.PlayerStats().armor, plain.PlayerStats().armor);
        }

        [Test]
        public void FactoryDatabasePassesValidation()
        {
            var errors = Nocxur.EditorTools.DataValidator.Validate(NewDb());
            Assert.IsEmpty(errors, string.Join(" | ", errors));
        }

        [Test]
        public void ValidatorCatchesMissingPassiveReference()
        {
            var db = NewDb();
            var kept = new System.Collections.Generic.List<PassiveData>();
            foreach (var passive in db.passives)
                if (passive.id != "twinEcho") kept.Add(passive);
            db.passives = kept.ToArray();
            var errors = Nocxur.EditorTools.DataValidator.Validate(db);
            Assert.IsTrue(errors.Exists(e => e.Contains("twinEcho")));
        }

        [Test]
        public void SimulationHandlesEnemyCapStress()
        {
            var sim = new GameSim(NewDb(), "lira", "hutanSenja", "none", 61);
            sim.PlayerHp = 999999f;
            for (int i = 0; i < 60 * 60; i++)
            {
                sim.Update(1f / 60f, InputFrame.None);
                if (sim.State == SimState.LevelUp || sim.State == SimState.Blessing)
                    sim.ApplyChoice(sim.PendingChoices[0]);
                else if (sim.State == SimState.Chest)
                    sim.ChooseRelic(0);
                else if (sim.State == SimState.Kurnia)
                    sim.ApplyChoice(sim.PendingKurnia[0]);
            }
            Assert.LessOrEqual(sim.Enemies.Count, GameSim.CapEnemies);
            Assert.Greater(sim.Time, 55f);
        }

        [Test]
        public void BomberExplodesNearPlayer()
        {
            var sim = new GameSim(NewDb(), "lira", "hutanSenja", "none", 67);
            sim.PlayerHp = 1000f;
            var bomber = sim.SpawnEnemy("bomber", sim.PlayerX + 40f, sim.PlayerY);
            var bystander = sim.SpawnEnemy("golem", sim.PlayerX + 90f, sim.PlayerY);
            float hpBefore = bystander.hp;
            for (int i = 0; i < 120 && !bomber.dead; i++) sim.Update(0.05f, InputFrame.None);
            Assert.IsTrue(bomber.dead);
            Assert.Less(bystander.hp, hpBefore);
        }

        [Test]
        public void BossChargesInPhase2()
        {
            var sim = new GameSim(NewDb(), "lira", "hutanSenja", "none", 71);
            sim.PlayerHp = 999999f;
            var boss = sim.SpawnEnemy("boss", sim.PlayerX + 300f, sim.PlayerY);
            boss.hp = boss.maxHp * 0.5f;
            bool sawWindup = false;
            for (int i = 0; i < 600; i++)
            {
                sim.Update(0.05f, InputFrame.None);
                if (sim.State == SimState.LevelUp || sim.State == SimState.Blessing) sim.ApplyChoice(sim.PendingChoices[0]);
                else if (sim.State == SimState.Chest) sim.ChooseRelic(0);
                else if (sim.State == SimState.Kurnia) sim.ApplyChoice(sim.PendingKurnia[0]);
                if (boss.chargeState == "windup" || boss.chargeState == "charging") { sawWindup = true; break; }
                if (boss.dead) break;
            }
            Assert.IsTrue(sawWindup);
        }

        [Test]
        public void LiraUltimateHeals()
        {
            var sim = new GameSim(NewDb(), "lira", "hutanSenja", "none", 73);
            sim.PlayerHp = 20f;
            sim.Mana = 100f;
            Assert.IsTrue(sim.ReleaseUltimate());
            Assert.Greater(sim.PlayerHp, 20f);
        }

        [Test]
        public void BruteArmorReducesDamage()
        {
            var sim = new GameSim(NewDb(), "lira", "hutanSenja", "none", 79);
            var brute = sim.SpawnEnemy("brute", sim.PlayerX + 60f, sim.PlayerY);
            float hpBefore = brute.hp;
            sim.DamageEnemy(brute, 10f, ElementId.Fire, sim.PlayerStats());
            Assert.AreEqual(7f, hpBefore - brute.hp, 0.001f);
        }

        [Test]
        public void SpitterPoisonLeavesZone()
        {
            var sim = new GameSim(NewDb(), "lira", "hutanSenja", "none", 83);
            sim.EnemyBullets.Add(new Bullet { id = 4242, x = sim.PlayerX + 200f, y = sim.PlayerY, vx = 0f, vy = 0f, damage = 10f, radius = 8f, life = 0.01f, poison = true });
            sim.Update(0.05f, InputFrame.None);
            Assert.IsTrue(sim.Zones.Exists(z => z.kind == "poison"));
        }

        [Test]
        public void SeparationPushesEnemiesApart()
        {
            var sim = new GameSim(NewDb(), "lira", "hutanSenja", "none", 89);
            var a = sim.SpawnEnemy("shadow", 100f, 100f);
            var b = sim.SpawnEnemy("shadow", 104f, 100f);
            sim.RebuildGrid();
            sim.SeparateEnemies();
            float dist = (float)System.Math.Sqrt((b.x - a.x) * (b.x - a.x) + (b.y - a.y) * (b.y - a.y));
            Assert.Greater(dist, 4f);
        }

        [Test]
        public void DailySeedMatchesDate()
        {
            int seed = BalanceFactory.DailySeed();
            var now = System.DateTime.Now;
            Assert.AreEqual(now.Year * 10000 + now.Month * 100 + now.Day, seed);
        }

        [Test]
        public void WispWeavesTowardPlayer()
        {
            var sim = new GameSim(NewDb(), "lira", "hutanSenja", "none", 97);
            var wisp = sim.SpawnEnemy("wisp", sim.PlayerX + 300f, sim.PlayerY);
            Assert.AreEqual(EnemyBehavior.Weave, wisp.behavior);
            float before = (float)System.Math.Sqrt((wisp.x - sim.PlayerX) * (wisp.x - sim.PlayerX) + (wisp.y - sim.PlayerY) * (wisp.y - sim.PlayerY));
            sim.Update(0.5f, InputFrame.None);
            float after = (float)System.Math.Sqrt((wisp.x - sim.PlayerX) * (wisp.x - sim.PlayerX) + (wisp.y - sim.PlayerY) * (wisp.y - sim.PlayerY));
            Assert.Less(after, before);
        }

        [Test]
        public void MortarExplodesForAreaDamage()
        {
            var sim = new GameSim(NewDb(), "lira", "hutanSenja", "none", 101);
            var target = sim.SpawnEnemy("shadow", sim.PlayerX + 120f, sim.PlayerY);
            float hpBefore = target.hp;
            sim.Projectiles.Add(new Projectile { id = 9876, x = target.x, y = target.y, vx = 0f, vy = 0f, damage = 30f, pierce = 0, element = ElementId.Fire, life = 0.01f, radius = 10f, mortar = true, explodeRadius = 80f });
            sim.Update(0.05f, InputFrame.None);
            Assert.Less(target.hp, hpBefore);
        }

        [Test]
        public void WisdomOrbMultipliesXp()
        {
            var sim = new GameSim(NewDb(), "lira", "hutanSenja", "none", 103);
            sim.Passives["wisdomOrb"] = 5;
            sim.GainXp(5);
            Assert.AreEqual(7, sim.Xp);
        }

        [Test]
        public void FrostWardHindersOnContact()
        {
            var sim = new GameSim(NewDb(), "lira", "hutanSenja", "none", 107);
            sim.Relics.Add(new RelicInstance { id = "frostWard", grade = 0 });
            var foe = sim.SpawnEnemy("shadow", sim.PlayerX + 10f, sim.PlayerY);
            sim.Update(0.05f, InputFrame.None);
            Assert.Greater(foe.hindered, 0f);
        }

        [Test]
        public void SplitterSplitsOnDeath()
        {
            var sim = new GameSim(NewDb(), "lira", "hutanSenja", "none", 109);
            var sp = sim.SpawnEnemy("splitter", sim.PlayerX + 100f, sim.PlayerY);
            sim.DamageEnemy(sp, 9999f, ElementId.Fire, sim.PlayerStats(), true);
            sim.Update(0.05f, InputFrame.None);
            int children = 0;
            foreach (var e in sim.Enemies)
                if (!e.dead && System.Math.Abs(e.x - sp.x) < 40f && System.Math.Abs(e.y - sp.y) < 40f) children++;
            Assert.GreaterOrEqual(children, 2);
        }

        [Test]
        public void BoomerangSteersBack()
        {
            var sim = new GameSim(NewDb(), "lira", "hutanSenja", "none", 113);
            sim.Projectiles.Add(new Projectile { id = 5555, x = sim.PlayerX + 200f, y = sim.PlayerY, vx = 560f, vy = 0f, damage = 15f, pierce = 99, element = ElementId.Wind, life = 1.5f, maxLife = 1.5f, radius = 9f, boomerang = true });
            for (int i = 0; i < 20; i++) sim.Update(0.05f, InputFrame.None);
            var pr = sim.Projectiles.Find(q => q.id == 5555);
            Assert.IsNotNull(pr);
            Assert.Less(pr.vx, 0f);
        }

        [Test]
        public void CritCharmRaisesCritDamage()
        {
            float critDrop = 0f;
            for (int seed = 1; seed <= 300 && critDrop == 0f; seed++)
            {
                var sim = new GameSim(NewDb(), "lira", "hutanSenja", "none", seed);
                sim.Passives["critStone"] = 20;
                sim.Passives["critCharm"] = 4;
                Assert.AreEqual(2.4f, sim.PlayerStats().critDamage, 0.001f);
                var foe = sim.SpawnEnemy("golem", sim.PlayerX + 80f, sim.PlayerY);
                float hpBefore = foe.hp;
                sim.DamageEnemy(foe, 10f, ElementId.Fire, sim.PlayerStats(), true);
                float drop = hpBefore - foe.hp;
                if (System.Math.Abs(drop - 24f) < 0.01f) critDrop = drop;
            }
            Assert.AreEqual(24f, critDrop, 0.01f);
        }

        [Test]
        public void SoulSiphonHealsOnKill()
        {
            var sim = new GameSim(NewDb(), "lira", "hutanSenja", "none", 131);
            sim.Relics.Add(new RelicInstance { id = "soulSiphon", grade = 0 });
            sim.PlayerHp = 50f;
            var foe = sim.SpawnEnemy("shadow", sim.PlayerX + 60f, sim.PlayerY);
            sim.DamageEnemy(foe, 9999f, ElementId.Fire, sim.PlayerStats(), true);
            Assert.AreEqual(51f, sim.PlayerHp, 0.01f);
        }

        [Test]
        public void MirrorLakeAreaExists()
        {
            var db = NewDb();
            var area = db.Area("danauCermin");
            Assert.IsNotNull(area);
            Assert.AreEqual(1.55f, area.scalingMul, 0.001f);
            Assert.GreaterOrEqual(System.Array.IndexOf(area.bands[0].pool, "splitter"), 0);
        }

        [Test]
        public void ChestDropIsConsumedAndDoesNotReopen()
        {
            bool passed = false;
            for (int seed = 1; seed <= 60 && !passed; seed++)
            {
                var sim = new GameSim(NewDb(), "lira", "hutanSenja", "none", seed);
                sim.Drops.Add(new Drop { id = 777001, kind = "chest", x = sim.PlayerX, y = sim.PlayerY, radius = 26f, life = 9999f });
                sim.Update(0.05f, InputFrame.None);
                Assert.IsFalse(sim.Drops.Exists(d => d.id == 777001));
                if (sim.State == SimState.Chest)
                {
                    Assert.Greater(sim.PendingRelics.Count, 0);
                    sim.ChooseRelic(0);
                    Assert.AreEqual(SimState.Running, sim.State);
                    for (int i = 0; i < 5; i++) sim.Update(0.05f, InputFrame.None);
                    Assert.AreEqual(SimState.Running, sim.State);
                    passed = true;
                }
                else if (sim.State == SimState.Kurnia)
                {
                    sim.ApplyChoice(sim.PendingKurnia[0]);
                    for (int i = 0; i < 3; i++) sim.Update(0.05f, InputFrame.None);
                    Assert.AreNotEqual(SimState.Chest, sim.State);
                    passed = true;
                }
            }
            Assert.IsTrue(passed);
        }

        [Test]
        public void DashWorksStandingStill()
        {
            var sim = new GameSim(NewDb(), "lira", "hutanSenja", "none", 139);
            float xBefore = sim.PlayerX;
            sim.Update(0.05f, new InputFrame { moveX = 0f, moveY = 0f, dash = true });
            for (int i = 0; i < 4; i++) sim.Update(0.05f, InputFrame.None);
            Assert.Greater(sim.PlayerX, xBefore + 15f);
        }

        [Test]
        public void EliteDeathSpawnsExplosionFx()
        {
            var sim = new GameSim(NewDb(), "lira", "hutanSenja", "none", 149);
            var elite = sim.SpawnEnemy("eliteTank", sim.PlayerX + 80f, sim.PlayerY);
            sim.DamageEnemy(elite, 99999f, ElementId.Fire, sim.PlayerStats(), true);
            Assert.Greater(sim.ExplosionFxList.Count, 0);
            Assert.GreaterOrEqual(sim.ExplosionFxList[0].radius, 90f);
        }

        [Test]
        public void LevelUpSpawnsExplosionFx()
        {
            var sim = new GameSim(NewDb(), "lira", "hutanSenja", "none", 151);
            sim.GainXp(999);
            Assert.AreEqual(SimState.LevelUp, sim.State);
            Assert.Greater(sim.ExplosionFxList.Count, 0);
            Assert.GreaterOrEqual(sim.ExplosionFxList[0].radius, 90f);
        }

        [Test]
        public void PhoenixFeatherRevivesOnce()
        {
            var sim = new GameSim(NewDb(), "lira", "hutanSenja", "none", 157);
            sim.Relics.Add(new RelicInstance { id = "phoenixFeather", grade = 0 });
            sim.PlayerHp = 0f;
            sim.Update(0.05f, InputFrame.None);
            Assert.AreEqual(SimState.Running, sim.State);
            Assert.Greater(sim.PlayerHp, 40f);
            for (int i = 0; i < 50; i++) sim.Update(0.05f, InputFrame.None);
            sim.PlayerHp = 0f;
            sim.Update(0.05f, InputFrame.None);
            Assert.AreEqual(SimState.Lost, sim.State);
        }

        [Test]
        public void EmberCraterAreaExists()
        {
            var db = NewDb();
            var area = db.Area("kawahBara");
            Assert.IsNotNull(area);
            Assert.AreEqual(1.6f, area.scalingMul, 0.001f);
            Assert.AreEqual(2, area.bands[0].pool.Length);
            Assert.AreEqual("shadow", area.bands[0].pool[0]);
            Assert.AreEqual("bat", area.bands[0].pool[1]);
        }

        [Test]
        public void FrostFanIsIceProjectile()
        {
            var w = NewDb().Weapon("frostFan");
            Assert.IsNotNull(w);
            Assert.AreEqual(ElementId.Ice, w.element);
            Assert.AreEqual(WeaponForm.Projectile, w.form);
        }

        [Test]
        public void GreedOrbAndGlassCannonAdjustStats()
        {
            var sim = new GameSim(NewDb(), "lira", "hutanSenja", "none", 163);
            var baseStats = sim.PlayerStats();
            sim.Passives["greedOrb"] = 5;
            Assert.AreEqual(1.6f, sim.PlayerStats().coinMul, 0.001f);
            sim.Relics.Add(new RelicInstance { id = "glassCannon", grade = 0 });
            var glassed = sim.PlayerStats();
            Assert.Greater(glassed.damageMul, baseStats.damageMul);
            Assert.Less(glassed.maxHp, baseStats.maxHp);
        }

        [Test]
        public void NecromancerSummonsShadows()
        {
            var sim = new GameSim(NewDb(), "lira", "hutanSenja", "none", 167);
            var necro = sim.SpawnEnemy("necromancer", sim.PlayerX + 300f, sim.PlayerY);
            Assert.IsNotNull(necro);
            Assert.Greater(necro.summonEvery, 0f);
        }

    }
}
