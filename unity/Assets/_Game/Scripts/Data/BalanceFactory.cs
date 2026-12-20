using System.Collections.Generic;
using UnityEngine;

namespace Nocxur.Data
{
    // Creates the default balance set in code. Numbers mirror src/data.js in the
    // web build so the Unity build plays the same until assets are retuned.
    public static class BalanceFactory
    {
        public static GameDatabase CreateDatabase()
        {
            var db = ScriptableObject.CreateInstance<GameDatabase>();
            db.enemies = Enemies();
            db.weapons = Weapons();
            db.passives = Passives();
            db.characters = Characters();
            db.areas = Areas();
            db.trials = Trials();
            db.relics = Relics();
            db.researchNodes = ResearchNodes();
            return db;
        }

        private static EnemyData E(string id, int hp, float speed, float damage, int xp, float radius, EnemyBehavior behavior, float range = 0f, float shootCd = 0f, bool elite = false, string nameKey = null, float armor = 0f)
        {
            return new EnemyData { id = id, hp = hp, speed = speed, damage = damage, xp = xp, radius = radius, behavior = behavior, range = range, shootCd = shootCd, elite = elite, nameKey = nameKey, armor = armor };
        }

        public static EnemyData[] Enemies()
        {
            return new[]
            {
                E("shadow", 10, 145f, 5f, 1, 13f, EnemyBehavior.Chase),
                E("bat", 6, 185f, 4f, 1, 11f, EnemyBehavior.Zigzag),
                E("golem", 60, 90f, 12f, 4, 22f, EnemyBehavior.Chase),
                E("archer", 14, 120f, 6f, 3, 13f, EnemyBehavior.Ranged, 300f, 3f),
                E("charger", 18, 140f, 15f, 3, 15f, EnemyBehavior.Charger),
                E("bomber", 14, 165f, 18f, 2, 14f, EnemyBehavior.Chase),
                E("brute", 220, 70f, 20f, 6, 26f, EnemyBehavior.Chase, 0f, 0f, false, null, 3f),
                E("spitter", 20, 110f, 10f, 3, 13f, EnemyBehavior.Ranged, 340f, 3.4f),
                E("wisp", 10, 170f, 8f, 3, 11f, EnemyBehavior.Weave),
                E("splitter", 34, 105f, 10f, 2, 18f, EnemyBehavior.Chase),
                E("necromancer", 30, 95f, 9f, 5, 15f, EnemyBehavior.Ranged, 320f, 3.2f),
                E("eliteCharger", 400, 140f, 20f, 0, 30f, EnemyBehavior.Charger, 0f, 0f, true, "elite_ashKnight"),
                E("eliteSummoner", 380, 110f, 16f, 0, 28f, EnemyBehavior.Ranged, 340f, 2.4f, true, "elite_mistWitch"),
                E("eliteTank", 520, 90f, 22f, 0, 34f, EnemyBehavior.Chase, 0f, 0f, true, "elite_crackedGolem"),
                E("eliteBatQueen", 360, 200f, 14f, 0, 26f, EnemyBehavior.Zigzag, 0f, 0f, true, "elite_batQueen"),
                E("boss", 4000, 100f, 25f, 0, 46f, EnemyBehavior.Boss),
            };
        }

        public const float PlayerBaseSpeed = 168f;

        // Shared run timing and event thresholds, mirroring the web TIMING data.
        public const float DashCooldown = 6f;
        public const float DashDuration = 0.18f;
        public const float FogAt = 180f;
        public const float MerchantAt = 300f;
        public const float MeteorAt = 360f;
        public const float BlessingAt = 420f;
        public const float DawnAt = 480f;
        public const float MeteorDamageBase = 18f;
        public const float MeteorDamagePerMinute = 2f;
        public const float ClassPointAt = 300f;

        public static void ScaleEnemy(EnemyData baseData, float minute, float areaMul, out float hp, out float damage)
        {
            hp = baseData.hp * (1f + 0.10f * minute) * areaMul;
            damage = baseData.damage * (1f + 0.05f * minute) * Mathf.Sqrt(areaMul);
        }

        private static WeaponData W(string id, ElementId element, WeaponForm form, float damage, float cooldown, int count, int pierce, float area, string paired)
        {
            return new WeaponData { id = id, element = element, form = form, damage = damage, cooldown = cooldown, count = count, pierce = pierce, area = area, pairedPassive = paired };
        }

        public static WeaponData[] Weapons()
        {
            var lightArrow = W("lightArrow", ElementId.Light, WeaponForm.Projectile, 12f, 0.8f, 1, 0, 1f, "twinEcho");
            lightArrow.speed = 520f; lightArrow.life = 1.2f; lightArrow.evolutionKey = "evo_holyRain";
            var flameBolt = W("flameBolt", ElementId.Fire, WeaponForm.Projectile, 18f, 1.4f, 1, 0, 1.1f, "fireGauntlet");
            flameBolt.speed = 440f; flameBolt.life = 1.4f; flameBolt.evolutionKey = "evo_rainOfLight";
            var earthOrbit = W("earthOrbit", ElementId.Earth, WeaponForm.Orbit, 9f, 0.5f, 2, 99, 1.5f, "runeMirror");
            earthOrbit.orbitRadius = 66f; earthOrbit.orbitSpeed = 2.4f; earthOrbit.radius = 26f; earthOrbit.evolutionKey = "evo_eclipseRing";
            var chain = W("chainLightning", ElementId.Lightning, WeaponForm.Chain, 14f, 1.6f, 3, 0, 1f, "hourglass");
            chain.range = 340f; chain.jumps = 3; chain.evolutionKey = "evo_endlessStorm";
            var aura = W("dewAura", ElementId.Water, WeaponForm.Aura, 5f, 0.8f, 1, 99, 1.6f, "dawnLeaf");
            aura.radius = 88f; aura.evolutionKey = "evo_smallSun";
            var mine = W("runeMine", ElementId.Earth, WeaponForm.Mine, 24f, 2.2f, 1, 0, 1.3f, "oldCrystal");
            mine.radius = 62f; mine.triggerRadius = 44f; mine.life = 14f; mine.evolutionKey = "evo_runeField";
            var zephyr = W("zephyrBlade", ElementId.Wind, WeaponForm.Projectile, 9f, 0.5f, 1, 1, 1f, "windBoots");
            zephyr.speed = 640f; zephyr.life = 0.9f; zephyr.evolutionKey = "evo_tempestFan";
            var tidal = W("tidalBolt", ElementId.Water, WeaponForm.Projectile, 10f, 0.9f, 1, 0, 1f, "magnetStone");
            tidal.speed = 480f; tidal.life = 1.1f; tidal.evolutionKey = "evo_tidalLance";
            var stormOrbit = W("stormOrbit", ElementId.Lightning, WeaponForm.Orbit, 7f, 0.5f, 2, 99, 1.4f, "hourglass");
            stormOrbit.orbitRadius = 72f; stormOrbit.orbitSpeed = 2.6f; stormOrbit.radius = 26f; stormOrbit.evolutionKey = "evo_tempestCrown";
            var stoneChain = W("stoneChain", ElementId.Earth, WeaponForm.Chain, 16f, 1.8f, 3, 0, 1f, "moonArmor");
            stoneChain.range = 330f; stoneChain.jumps = 3; stoneChain.evolutionKey = "evo_mountainChain";
            var gale = W("galeAura", ElementId.Wind, WeaponForm.Aura, 6f, 0.7f, 1, 99, 1.5f, "windBoots");
            gale.radius = 95f; gale.evolutionKey = "evo_skyCyclone";
            var dawnChain = W("dawnChain", ElementId.Light, WeaponForm.Chain, 11f, 1.5f, 4, 0, 1f, "dawnLeaf");
            dawnChain.range = 360f; dawnChain.jumps = 4; dawnChain.evolutionKey = "evo_dawnVerdict";
            var emberMine = W("emberMine", ElementId.Fire, WeaponForm.Mine, 26f, 2.4f, 1, 0, 1.4f, "oldCrystal");
            emberMine.radius = 66f; emberMine.triggerRadius = 46f; emberMine.life = 14f; emberMine.evolutionKey = "evo_hellforgeField";
            var cometMortar = W("cometMortar", ElementId.Fire, WeaponForm.Mortar, 30f, 2.6f, 1, 0, 1.2f, "fireGauntlet");
            cometMortar.speed = 430f; cometMortar.life = 1.6f; cometMortar.radius = 80f; cometMortar.evolutionKey = "evo_cometFall";
            var galeBoomer = W("galeBoomer", ElementId.Wind, WeaponForm.Boomerang, 15f, 1.15f, 1, 99, 1.1f, "windBoots");
            galeBoomer.speed = 560f; galeBoomer.life = 1.5f; galeBoomer.evolutionKey = "evo_returningGale";
            var frostFan = W("frostFan", ElementId.Ice, WeaponForm.Projectile, 8f, 0.45f, 1, 1, 1f, "critStone");
            frostFan.speed = 600f; frostFan.life = 0.9f; frostFan.evolutionKey = "evo_frostTempest";
            return new[] { lightArrow, flameBolt, earthOrbit, chain, aura, mine, zephyr, tidal, stormOrbit, stoneChain, gale, dawnChain, emberMine, cometMortar, galeBoomer, frostFan };
        }

        public sealed class LevelStats
        {
            public WeaponData data;
            public int level;
            public float damage;
            public float cooldown;
            public int count;
            public int pierce;
            public float area;
            public float radius;
            public int jumps;
            public ElementId element;
            public int bounce;
        }

        public static LevelStats WeaponAtLevel(WeaponData w, int level)
        {
            int lv = Mathf.Clamp(level, 1, 8);
            int bonus = (lv >= 3 ? 1 : 0) + (lv >= 5 ? 1 : 0) + (lv >= 7 ? 1 : 0);
            return new LevelStats
            {
                data = w,
                level = lv,
                damage = w.damage * (1f + 0.24f * (lv - 1)),
                cooldown = w.cooldown * Mathf.Max(0.55f, 1f - 0.05f * (lv - 1)),
                count = w.form == WeaponForm.Projectile ? w.count + bonus : w.count + (lv - 1) / 2,
                pierce = w.pierce == 99 ? 99 : w.pierce + (lv >= 6 ? 1 : 0),
                area = w.area * (1f + 0.06f * (lv - 1)),
                radius = w.radius * (1f + 0.06f * (lv - 1)),
                jumps = w.jumps + (lv - 1) / 3,
                element = w.element,
                bounce = 0,
            };
        }

        public static PassiveData[] Passives()
        {
            return new[]
            {
                new PassiveData { id = "ironHeart", maxHp = 20f },
                new PassiveData { id = "windBoots", speedMul = 0.08f },
                new PassiveData { id = "magnetStone", magnetMul = 0.3f },
                new PassiveData { id = "fireGauntlet", damageMul = 0.10f },
                new PassiveData { id = "hourglass", cooldownAdd = -0.08f },
                new PassiveData { id = "moonArmor", armor = 1f },
                new PassiveData { id = "dawnLeaf", regen = 0.4f },
                new PassiveData { id = "runeMirror", areaMul = 0.12f },
                new PassiveData { id = "oldCrystal", durationMul = 0.15f },
                new PassiveData { id = "twinEcho", projectileAdd = 1 },
                new PassiveData { id = "critStone", critChance = 0.05f },
                new PassiveData { id = "bloodChalice", lifesteal = 0.01f },
                new PassiveData { id = "wisdomOrb", xpMul = 0.08f },
                new PassiveData { id = "critCharm", critDamage = 0.15f },
                new PassiveData { id = "greedOrb", coinMul = 0.12f },
            };
        }

        public static CharacterData[] Characters()
        {
            return new[]
            {
                new CharacterData { id = "lira", weaponId = "lightArrow", maxHpMod = 0f, speedMul = 1f, dashCdMul = 1f, passiveAreaPer5Levels = 0.1f },
                new CharacterData { id = "brann", weaponId = "earthOrbit", maxHpMod = 40f, speedMul = 0.95f, dashCdMul = 1f, armor = 1f, hitInvuln = 0.5f },
                new CharacterData { id = "sefa", weaponId = "chainLightning", maxHpMod = -20f, speedMul = 1.15f, dashCdMul = 0.7f },
            };
        }

        private static SpawnBand Band(float from, float to, float rate, params string[] pool)
        {
            return new SpawnBand { from = from, to = to, rate = rate, pool = pool };
        }

        public static AreaData[] Areas()
        {
            return new[]
            {
                new AreaData
                {
                    id = "hutanSenja", nameKey = "area_hutanSenja", nightLength = 600f, chestKillEvery = 200, finalWaveCount = 30, scalingMul = 1f,
                    groundA = new Color(0.086f, 0.125f, 0.18f), groundB = new Color(0.063f, 0.094f, 0.141f),
                    bands = new[]
                    {
                        Band(0f, 60f, 1.6f, "shadow"),
                        Band(60f, 180f, 3.6f, "shadow", "bat"),
                        Band(180f, 300f, 6f, "shadow", "bat", "golem", "archer"),
                        Band(300f, 480f, 8.8f, "shadow", "bat", "golem", "archer", "charger", "bomber", "brute", "spitter", "wisp", "splitter", "necromancer"),
                        Band(480f, 600f, 12.8f, "shadow", "bat", "golem", "archer", "charger", "bomber", "brute", "spitter", "wisp", "splitter", "necromancer"),
                    },
                },
                new AreaData
                {
                    id = "reruntuhanKristal", nameKey = "area_reruntuhan", nightLength = 600f, chestKillEvery = 180, finalWaveCount = 36, scalingMul = 1.3f,
                    groundA = new Color(0.141f, 0.102f, 0.2f), groundB = new Color(0.102f, 0.071f, 0.149f),
                    bands = new[]
                    {
                        Band(0f, 120f, 3.2f, "shadow", "bat", "charger"),
                        Band(120f, 300f, 6.4f, "shadow", "bat", "golem", "archer", "charger", "bomber", "brute", "spitter", "wisp", "splitter", "necromancer"),
                        Band(300f, 480f, 9.6f, "shadow", "bat", "golem", "archer", "charger", "bomber", "brute", "spitter", "wisp", "splitter", "necromancer"),
                        Band(480f, 600f, 14.4f, "shadow", "bat", "golem", "archer", "charger", "bomber", "brute", "spitter", "wisp", "splitter", "necromancer"),
                    },
                },
                new AreaData
                {
                    id = "danauCermin", nameKey = "area_danauCermin", nightLength = 600f, chestKillEvery = 160, finalWaveCount = 42, scalingMul = 1.55f,
                    groundA = new Color(0.07f, 0.14f, 0.17f), groundB = new Color(0.05f, 0.1f, 0.125f),
                    bands = new[]
                    {
                        Band(0f, 120f, 4f, "shadow", "bat", "splitter"),
                        Band(120f, 300f, 7.2f, "shadow", "bat", "splitter", "golem", "archer", "charger"),
                        Band(300f, 480f, 10.4f, "shadow", "bat", "splitter", "golem", "archer", "charger", "bomber", "brute", "spitter", "wisp"),
                        Band(480f, 600f, 15.2f, "shadow", "bat", "splitter", "golem", "archer", "charger", "bomber", "brute", "spitter", "wisp"),
                    },
                },
                new AreaData
                {
                    id = "kawahBara", nameKey = "area_kawahBara", nightLength = 600f, chestKillEvery = 140, finalWaveCount = 48, scalingMul = 1.6f,
                    groundA = new Color(0.17f, 0.09f, 0.06f), groundB = new Color(0.11f, 0.06f, 0.04f),
                    bands = new[]
                    {
                        Band(0f, 120f, 4.8f, "shadow", "bat"),
                        Band(120f, 300f, 8f, "shadow", "golem", "charger", "bomber", "splitter", "necromancer"),
                        Band(300f, 480f, 11.2f, "shadow", "golem", "archer", "charger", "bomber", "brute", "spitter", "wisp", "splitter", "necromancer"),
                        Band(480f, 600f, 16.8f, "shadow", "bat", "golem", "archer", "charger", "bomber", "brute", "spitter", "wisp", "splitter", "necromancer"),
                    },
                },
            };
        }

        public static TrialData[] Trials()
        {
            return new[]
            {
                new TrialData { id = "none", rewardMul = 1f },
                new TrialData { id = "swiftNight", rewardMul = 1.5f, enemySpeedMul = 1.15f },
                new TrialData { id = "thickHides", rewardMul = 1.5f, enemyHpMul = 1.25f },
                new TrialData { id = "hungryDark", rewardMul = 1.8f, enemySpeedMul = 1.1f, enemyHpMul = 1.15f },
                new TrialData { id = "glassLantern", rewardMul = 1.8f, playerHpMul = 0.75f },
                new TrialData { id = "endlessHorde", rewardMul = 2.0f, spawnMul = 1.3f },
            };
        }

        public static RelicData[] Relics()
        {
            return new[]
            {
                new RelicData { id = "dashTrail", gradeWeights = new[] { 50, 30, 15, 5 } },
                new RelicData { id = "killExplode", gradeWeights = new[] { 55, 28, 12, 5 } },
                new RelicData { id = "manaHarvest", gradeWeights = new[] { 50, 32, 13, 5 } },
                new RelicData { id = "thornWard", gradeWeights = new[] { 60, 25, 11, 4 } },
                new RelicData { id = "eliteSense", gradeWeights = new[] { 60, 25, 10, 5 } },
                new RelicData { id = "greedSigil", gradeWeights = new[] { 45, 35, 15, 5 } },
                new RelicData { id = "secondWind", gradeWeights = new[] { 70, 20, 8, 2 } },
                new RelicData { id = "runeOfEmbers", rune = true, gradeWeights = new[] { 55, 30, 11, 4 } },
                new RelicData { id = "runeOfTides", rune = true, gradeWeights = new[] { 55, 30, 11, 4 } },
                new RelicData { id = "runeOfDawn", rune = true, gradeWeights = new[] { 65, 24, 9, 2 } },
                new RelicData { id = "xpSurge", gradeWeights = new[] { 55, 30, 11, 4 } },
                new RelicData { id = "armorPlating", gradeWeights = new[] { 55, 30, 11, 4 } },
                new RelicData { id = "dashEcho", rune = true, gradeWeights = new[] { 60, 26, 10, 4 } },
                new RelicData { id = "soulLantern", rune = true, gradeWeights = new[] { 55, 30, 11, 4 } },
                new RelicData { id = "frostWard", gradeWeights = new[] { 60, 25, 11, 4 } },
                new RelicData { id = "soulSiphon", gradeWeights = new[] { 55, 30, 11, 4 } },
                new RelicData { id = "phoenixFeather", gradeWeights = new[] { 70, 20, 8, 2 } },
                new RelicData { id = "glassCannon", gradeWeights = new[] { 55, 30, 11, 4 } },
            };
        }

        public static ResearchNodeData[] ResearchNodes()
        {
            var branches = new[]
            {
                new { branch = "vitality", stat = "maxHp", perTier = 5f, baseCost = 30 },
                new { branch = "power", stat = "damageMul", perTier = 0.03f, baseCost = 40 },
                new { branch = "magnet", stat = "magnetMul", perTier = 0.08f, baseCost = 25 },
                new { branch = "luck", stat = "luck", perTier = 0.05f, baseCost = 45 },
                new { branch = "speed", stat = "speedMul", perTier = 0.02f, baseCost = 30 },
                new { branch = "armor", stat = "armor", perTier = 1f, baseCost = 50 },
                new { branch = "regen", stat = "regen", perTier = 0.1f, baseCost = 35 },
                new { branch = "duration", stat = "durationMul", perTier = 0.05f, baseCost = 30 },
            };
            var list = new List<ResearchNodeData>();
            foreach (var b in branches)
            {
                for (int tier = 1; tier <= 5; tier++)
                {
                    list.Add(new ResearchNodeData
                    {
                        id = b.branch + "_" + tier,
                        branch = b.branch,
                        tier = tier,
                        stat = b.stat,
                        perTier = b.perTier,
                        cost = Mathf.RoundToInt(b.baseCost * Mathf.Pow(1.5f, tier - 1)),
                    });
                }
            }
            return list.ToArray();
        }

        public static int DailySeed()
        {
            var now = System.DateTime.Now;
            return now.Year * 10000 + now.Month * 100 + now.Day;
        }

        public static readonly string[] RelicGrades = { "common", "rare", "epic", "legendary" };
        public static readonly float[] RelicGradeMul = { 1f, 1.4f, 1.9f, 2.6f };

        public static Dictionary<string, ElementId> Fusions()
        {
            return new Dictionary<string, ElementId>
            {
                { "fire|water", ElementId.Steam },
                { "earth|fire", ElementId.Lava },
                { "fire|light", ElementId.Solar },
                { "fire|wind", ElementId.EmberStorm },
                { "water|wind", ElementId.Ice },
                { "lightning|water", ElementId.Storm },
                { "earth|light", ElementId.Crystal },
                { "lightning|wind", ElementId.Tempest },
            };
        }
    }
}
