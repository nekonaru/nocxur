using System;
using System.Collections.Generic;
using Nocxur.Core;
using Nocxur.Data;

namespace Nocxur.Sim
{
    public enum SimState { Running, LevelUp, Chest, Merchant, Blessing, Kurnia, Paused, Won, Lost }

    public sealed class OwnedWeapon
    {
        public string id;
        public int level = 1;
        public float timer;
        public bool evolved;
        public ElementId? fusedElement;
        public float orbitAngle;
        public Dictionary<string, int> mods = new Dictionary<string, int>();
        public List<Vector2Like> orbPoints = new List<Vector2Like>();
    }

    public sealed class RelicInstance
    {
        public string id;
        public int grade;
    }

    public sealed class Enemy
    {
        public int id;
        public string type;
        public float hp;
        public float maxHp;
        public float speed;
        public float damage;
        public int xp;
        public float radius;
        public EnemyBehavior behavior;
        public bool elite;
        public float x, y;
        public float range;
        public float shootCd;
        public float shootTimer;
        public float summonEvery;
        public float summonTimer;
        public string chargeState = "chase";
        public float chargeTimer;
        public float chargeDirX, chargeDirY;
        public float fuseTimer;
        public float armor;
        public float bossChargeCd = 4f;
        public float hitFlash;
        public float orbitHitCd;
        public float reactionCd;
        public float bossTimer = 2f;
        public float seedPhase;
        public bool dead;
        public float burn, wet, hindered, shocked, dazzled, frozen, confused;
        public float burnDps;

        public float Status(string key)
        {
            switch (key)
            {
                case "burn": return burn;
                case "wet": return wet;
                case "hindered": return hindered;
                case "shocked": return shocked;
                case "dazzled": return dazzled;
                case "frozen": return frozen;
                case "confused": return confused;
                default: return 0f;
            }
        }

        public void SetStatus(string key, float value)
        {
            switch (key)
            {
                case "burn": burn = value; break;
                case "wet": wet = value; break;
                case "hindered": hindered = value; break;
                case "shocked": shocked = value; break;
                case "dazzled": dazzled = value; break;
                case "frozen": frozen = value; break;
                case "confused": confused = value; break;
            }
        }
    }

    public sealed class Projectile
    {
        public int id; public float x, y, vx, vy, damage, life, radius; public int pierce;
        public int bounce;
        public bool mortar;
        public float explodeRadius;
        public bool boomerang;
        public float maxLife;
        public ElementId element; public HashSet<int> hitIds = new HashSet<int>();
    }

    public sealed class PendingSpawn
    {
        public string type;
        public float x, y, mul = 1f;
        public bool atPos;
    }

    public sealed class ChainFx
    {
        public List<Vector2Like> points = new List<Vector2Like>();
        public float life;
        public ElementId element;
    }

    public sealed class ExplosionFx
    {
        public float x, y, radius, life, maxLife;
        public ElementId element;
    }

    public sealed class Bullet
    {
        public bool poison;
        public int id; public float x, y, vx, vy, damage, radius, life;
    }

    public sealed class Gem { public int id; public float x, y; public int value; public float radius = 10f; public float life = 90f; }
    public sealed class ManaBall { public int id; public float x, y; public float value; public float radius = 14f; public float life = 60f; }
    public sealed class Drop { public int id; public string kind; public float x, y; public float radius; public float life; public bool bossChest; }
    public sealed class Mine { public int id; public float x, y, damage, radius, trigger, life; public ElementId element; public bool evolved; }
    public sealed class Zone { public int id; public string kind; public float x, y, radius, life, tick; public ElementId element; }
    public sealed class Hazard { public int id; public float x, y, radius, timer, damage; public bool done; }
    public sealed class DamageText { public int id; public float x, y; public string value; public string color; public float life; }

    public sealed class Card
    {
        public string kind; // weaponNew, weaponUp, passive, evolution, fusion, heal, blessing
        public string weapon;
        public string passive;
        public string aId, bId;
        public ElementId fusionElement;
        public string blessingId;
        public string modifier;
        public float weight;
    }

    public struct InputFrame
    {
        public float moveX, moveY;
        public bool dash;
        public bool ultimate;
        public static InputFrame None => new InputFrame();
    }

    public sealed class PlayerStats
    {
        public float maxHp, speed, magnet, damageMul, cooldownMul, armor, regen, areaMul, durationMul, critChance, luck, lifesteal, xpMul, critDamage, coinMul;
        public int projectileAdd;
    }

    public sealed class SimResult
    {
        public bool won, lost;
        public int timeSurvived, kills, level, coins, researchPoints, classPoints;
        public int seed;
        public string character, area, trial;
        public List<string> journal = new List<string>();
        public List<string> bookSeen = new List<string>();
    }

    public sealed class GameSim
    {
        public const int CapEnemies = 300;
        public const int CapProjectiles = 150;
        public const int CapEnemyBullets = 100;
        public const int CapMines = 24;

        public GameDatabase Db { get; }
        public Rng Rng { get; }
        public int Seed { get; }
        public CharacterData Character { get; }
        public AreaData Area { get; }
        public TrialData Trial { get; }

        public SimState State = SimState.Running;
        public float Time;
        public int Kills;
        public int RunCoins;
        public float Mana;
        public int Level = 1;
        public int Xp;
        public int XpNext;
        public bool Won, Lost, Infinite;
        public bool BossSpawned, BossDefeated, FinalWaveSpawned;
        public bool phoenixUsed;
        public int ChestKillsMark;
        public float BuffSpeed, BuffDamage, BuffRegen;
        public int RerollLeft = 1;
        public int SkipLeft = 1;
        public bool SecondWindUsed;
        public int ManaBallsTotal;
        public List<string> Log = new List<string>();
        public string DeathCause, LastDamageBy;

        public float PlayerX, PlayerY, PlayerHp;
        public float FaceAngle;
        public float DashDirX, DashDirY;
        public float dashTimer, dashCd, invuln, hitInvulnTimer;
        public float MoveXNow, MoveYNow;

        public List<OwnedWeapon> Weapons = new List<OwnedWeapon>();
        public Dictionary<string, int> Passives = new Dictionary<string, int>();
        public List<RelicInstance> Relics = new List<RelicInstance>();
        public Dictionary<string, float> MetaMods = new Dictionary<string, float>();

        public List<Enemy> Enemies = new List<Enemy>();
        public readonly List<PendingSpawn> pendingSpawns = new List<PendingSpawn>();
        public readonly List<ChainFx> ChainFxList = new List<ChainFx>();
        public readonly List<ExplosionFx> ExplosionFxList = new List<ExplosionFx>();
        public List<Projectile> Projectiles = new List<Projectile>();
        public List<Bullet> EnemyBullets = new List<Bullet>();
        public List<Gem> Gems = new List<Gem>();
        public List<ManaBall> ManaBalls = new List<ManaBall>();
        public List<Drop> Drops = new List<Drop>();
        public List<Mine> Mines = new List<Mine>();
        public List<Zone> Zones = new List<Zone>();
        public List<Hazard> Hazards = new List<Hazard>();
        public List<DamageText> Texts = new List<DamageText>();

        public List<Card> PendingChoices = new List<Card>();
        public List<Card> PendingKurnia = new List<Card>();
        public HashSet<string> Bookmarks = new HashSet<string>();
        public int ClassPathTier;
        public float FogTimer, MeteorTimer;
        public bool DawnUsed;
        private float meteorSpawnTimer;
        private Dictionary<long, List<Enemy>> grid;
        private float dashCdMulEffective = 1f;
        public List<RelicInstance> PendingRelics = new List<RelicInstance>();
        public HashSet<string> BookSeen = new HashSet<string> { "lightArrow" };
        public HashSet<string> Journal = new HashSet<string>();

        private int idSeq = 1;
        private float spawnTimer;
        private float xpSpawnTimer = 20f;
        private float manaSpawnTimer = 30f;
        private float statusTick;
        private bool merchantSpawned, blessingSpawned, fogSpawned, meteorRainSpawned;
        public readonly HashSet<string> elitesSpawned = new HashSet<string>();
        private static readonly string[] EliteTypes = { "eliteCharger", "eliteSummoner", "eliteTank", "eliteBatQueen" };
        private static readonly float[] EliteTimes = { 120f, 240f, 360f, 480f };
        public bool DashAllowed = true;

        public GameSim(GameDatabase db, string characterId, string areaId, string trialId, int seed, HashSet<string> bookmarks = null, int classPathTier = 0)
        {
            Db = db;
            Rng = new Rng(seed);
            Seed = seed;
            Character = db.Character(characterId) ?? db.Character("lira");
            Area = db.Area(areaId) ?? db.Area("hutanSenja");
            Trial = db.Trial(trialId);
            if (bookmarks != null) Bookmarks = bookmarks;
            ClassPathTier = classPathTier;
            dashCdMulEffective = Character.dashCdMul * (characterId == "sefa" ? (float)Math.Pow(0.9, classPathTier) : 1f);
            XpNext = StatRules.XpForLevel(1);
            float hpMul = Trial.playerHpMul > 0 ? Trial.playerHpMul : 1f;
            PlayerHp = (110f + Character.maxHpMod) * hpMul;
            Weapons.Add(new OwnedWeapon { id = Character.weaponId, level = 1, timer = 0.2f });
            foreach (var key in new[] { "maxHp", "damageMul", "magnetMul", "luck", "speedMul", "armor", "regen", "durationMul" })
                MetaMods[key] = 0f;
        }

        public void ApplyResearchEffects(Dictionary<string, float> effects)
        {
            if (effects == null) return;
            foreach (var kv in effects)
            {
                if (MetaMods.ContainsKey(kv.Key)) MetaMods[kv.Key] += kv.Value;
            }
            var st = PlayerStats();
            PlayerHp = Math.Min(PlayerHp + (MetaMods["maxHp"] > 0 ? MetaMods["maxHp"] : 0f), st.maxHp);
            if (PlayerHp < st.maxHp * 0.5f) PlayerHp = st.maxHp;
        }

        public float Minute => Time / 60f;

        public PlayerStats PlayerStats()
        {
            float maxHpAdd = MetaMods["maxHp"], speedMul = 1f + MetaMods["speedMul"], magnetMul = 1f + MetaMods["magnetMul"];
            float damageMul = 1f + MetaMods["damageMul"], cooldownAdd = 0f;
            float armor = Character.armor + MetaMods["armor"], regen = MetaMods["regen"];
            float passiveCrit = 0f, passiveLifesteal = 0f, passiveXpMul = 0f, passiveCritDmg = 0f, passiveCoin = 0f;
            float areaMul = 1f, durationMul = 1f + MetaMods["durationMul"];
            int projectileAdd = 0;
            foreach (var kv in Passives)
            {
                var p = FindPassive(kv.Key);
                if (p == null) continue;
                int lv = kv.Value;
                maxHpAdd += p.maxHp * lv;
                speedMul += p.speedMul * lv;
                magnetMul += p.magnetMul * lv;
                damageMul += p.damageMul * lv;
                cooldownAdd += p.cooldownAdd * lv;
                armor += p.armor * lv;
                regen += p.regen * lv;
                areaMul += p.areaMul * lv;
                durationMul += p.durationMul * lv;
                projectileAdd += p.projectileAdd * lv;
                passiveCrit += p.critChance * lv;
                passiveLifesteal += p.lifesteal * lv;
                passiveXpMul += p.xpMul * lv;
                passiveCritDmg += p.critDamage * lv;
                passiveCoin += p.coinMul * lv;
            }
            if (Character.passiveAreaPer5Levels != 0f)
                areaMul += Character.passiveAreaPer5Levels * (Level / 5);
            if (ClassPathTier > 0)
            {
                if (Character.id == "lira") areaMul += 0.1f * ClassPathTier;
                if (Character.id == "brann") armor += ClassPathTier;
                if (Character.id == "sefa") speedMul += 0.03f * ClassPathTier;
            }
            if (HasRelic("armorPlating")) armor += RelicMul("armorPlating");
            if (HasRelic("glassCannon")) damageMul *= 1f + 0.25f * RelicMul("glassCannon");
            if (HasRelic("soulLantern")) regen += 0.3f * RelicMul("soulLantern");
            float hpMul = Trial.playerHpMul > 0 ? Trial.playerHpMul : 1f;
            if (HasRelic("glassCannon")) hpMul *= Math.Max(0.4f, 1f - 0.1f * RelicMul("glassCannon"));
            return new PlayerStats
            {
                maxHp = (110f + Character.maxHpMod + maxHpAdd) * hpMul,
                speed = BalanceFactory.PlayerBaseSpeed * Character.speedMul * speedMul * (BuffSpeed > 0 ? 1.25f : 1f),
                magnet = 72f * magnetMul,
                damageMul = damageMul * (BuffDamage > 0 ? 1.3f : 1f),
                cooldownMul = StatRules.Resolve("cooldownMul", 1f, cooldownAdd, 1f),
                armor = StatRules.Resolve("armor", armor, 0f, 1f),
                regen = regen + (BuffRegen > 0 ? 1.5f : 0f),
                areaMul = StatRules.Resolve("areaMul", areaMul, 0f, 1f),
                durationMul = durationMul,
                projectileAdd = projectileAdd,
                critChance = StatRules.Resolve("critChance", 0.05f + MetaMods["luck"] + passiveCrit, 0f, 1f),
                luck = 1f + MetaMods["luck"],
                lifesteal = StatRules.Resolve("lifesteal", passiveLifesteal, 0f, 1f),
                xpMul = 1f + passiveXpMul,
                critDamage = 1.8f + passiveCritDmg,
                coinMul = 1f + passiveCoin,
            };
        }

        private PassiveData FindPassive(string id)
        {
            if (Db.passives == null) return null;
            foreach (var p in Db.passives) if (p.id == id) return p;
            return null;
        }

        private int NextId() => idSeq++;

        private void AddText(float x, float y, float value, string color = "#ffffff")
        {
            Texts.Add(new DamageText { id = NextId(), x = x, y = y, value = Math.Round(value).ToString(), color = color, life = 0.7f });
            while (Texts.Count > 30) Texts.RemoveAt(0);
        }

        private (float, float) SpawnPos()
        {
            float a = (float)(Rng.Next() * Math.PI * 2f);
            float d = Rng.Range(620f, 780f);
            return (PlayerX + (float)Math.Cos(a) * d, PlayerY + (float)Math.Sin(a) * d);
        }

        public Enemy SpawnEnemy(string typeId, float? atX = null, float? atY = null, float mul = 1f)
        {
            var baseData = Db.Enemy(typeId);
            if (baseData == null) return null;
            float areaMul = Area.scalingMul * (Trial.enemyHpMul > 0 ? Trial.enemyHpMul : 1f) * mul;
            BalanceFactory.ScaleEnemy(baseData, Minute, areaMul, out float hp, out float damage);
            var pos = (atX.HasValue && atY.HasValue) ? (atX.Value, atY.Value) : SpawnPos();
            var e = new Enemy
            {
                id = NextId(), type = typeId, hp = hp, maxHp = hp,
                speed = baseData.speed * (Trial.enemySpeedMul > 0 ? Trial.enemySpeedMul : 1f),
                damage = damage, xp = baseData.xp, radius = baseData.radius,
                behavior = baseData.behavior, elite = baseData.elite, armor = baseData.armor,
                x = pos.Item1, y = pos.Item2,
                range = baseData.range, shootCd = baseData.shootCd,
                shootTimer = Rng.Range(1f, 2.5f),
                summonEvery = typeId == "eliteSummoner" ? 6f : typeId == "necromancer" ? 7f : 0f, summonTimer = 5f,
                seedPhase = Rng.Next() * 10f,
            };
            if (Enemies.Count >= CapEnemies)
            {
                Enemy far = null; float farDist = -1f;
                foreach (var other in Enemies)
                {
                    float d = (other.x - PlayerX) * (other.x - PlayerX) + (other.y - PlayerY) * (other.y - PlayerY);
                    if (d > farDist) { farDist = d; far = other; }
                }
                if (far != null) { far.x = pos.Item1; far.y = pos.Item2; far.type = typeId; far.hp = hp; far.maxHp = hp; return far; }
                return e;
            }
            Enemies.Add(e);
            return e;
        }

        public static int BossPhaseOf(float hpRatio)
        {
            if (hpRatio > 0.6f) return 1;
            if (hpRatio > 0.3f) return 2;
            return 3;
        }

        public bool HasRelic(string id)
        {
            foreach (var r in Relics) if (r.id == id) return true;
            return false;
        }

        private float RelicMul(string id)
        {
            foreach (var r in Relics) if (r.id == id) return BalanceFactory.RelicGradeMul[Math.Min(3, r.grade)];
            return 1f;
        }

        public void Update(float dtIn, InputFrame input)
        {
            if (State != SimState.Running) return;
            float dt = Math.Min(dtIn, 0.05f);
            Time += dt;
            var stats = PlayerStats();

            for (int i = 0; i < EliteTypes.Length; i++)
            {
                if (Time >= EliteTimes[i] && !elitesSpawned.Contains(EliteTypes[i]))
                {
                    elitesSpawned.Add(EliteTypes[i]);
                    SpawnEnemy(EliteTypes[i]);
                    Journal.Add("elite_" + EliteTypes[i]);
                    Log.Add("elite:" + EliteTypes[i]);
                }
            }
            if (Time >= BalanceFactory.FogAt && !fogSpawned)
            {
                fogSpawned = true;
                FogTimer = 45f;
                Log.Add("fog:start");
            }
            if (Time >= BalanceFactory.MeteorAt && !meteorRainSpawned)
            {
                meteorRainSpawned = true;
                MeteorTimer = 20f;
                Log.Add("meteorRain:start");
            }
            FogTimer = Math.Max(0f, FogTimer - dt);
            MeteorTimer = Math.Max(0f, MeteorTimer - dt);
            if (MeteorTimer > 0f)
            {
                meteorSpawnTimer -= dt;
                if (meteorSpawnTimer <= 0f)
                {
                    meteorSpawnTimer = 0.8f;
                    Hazards.Add(new Hazard { id = NextId(), x = PlayerX + Rng.Range(-320f, 320f), y = PlayerY + Rng.Range(-320f, 320f), radius = 70f, timer = 0.9f, damage = BalanceFactory.MeteorDamageBase + Minute * BalanceFactory.MeteorDamagePerMinute });
                }
            }
            if (Time >= BalanceFactory.DawnAt && !DawnUsed && HasRelic("runeOfDawn"))
            {
                DawnUsed = true;
                var stNow = PlayerStats();
                PlayerHp = Math.Min(stNow.maxHp, PlayerHp + stNow.maxHp * 0.3f);
                invuln = Math.Max(invuln, 2f);
                Log.Add("runeDawn");
            }
            if (Time >= BalanceFactory.MerchantAt && !merchantSpawned)
            {
                merchantSpawned = true;
                Drops.Add(new Drop { id = NextId(), kind = "merchant", x = PlayerX + 260f, y = PlayerY - 120f, radius = 26f, life = 9999f });
                Log.Add("merchant:spawn");
            }
            if (Time >= BalanceFactory.BlessingAt && !blessingSpawned && !Infinite)
            {
                blessingSpawned = true;
                PendingChoices = new List<Card>
                {
                    new Card { kind = "blessing", blessingId = "blessSpeed" },
                    new Card { kind = "blessing", blessingId = "blessDamage" },
                    new Card { kind = "blessing", blessingId = "blessRegen" },
                };
                State = SimState.Blessing;
                return;
            }
            if (Time >= Area.nightLength && !BossSpawned && !Infinite)
            {
                BossSpawned = true;
                SpawnEnemy("boss", PlayerX + 420f, PlayerY - 260f);
                Log.Add("boss:spawn");
            }

            var band = Db.BandFor(Area, Math.Min(Time, Area.nightLength - 1f));
            spawnTimer -= dt;
            if (band != null && spawnTimer <= 0f && Enemies.Count < CapEnemies)
            {
                bool warmup = Time < 30f;
                float rate = band.rate * (warmup ? 0.6f : 1f) * (Trial.spawnMul > 0 ? Trial.spawnMul : 1f) * (FogTimer > 0f ? 0.85f : 1f);
                spawnTimer = 1f / Math.Max(0.1f, rate);
                string pick = Rng.Pick(band.pool);
                if (warmup && pick != "shadow" && pick != "bat") pick = Rng.Chance(0.7f) ? "shadow" : "bat";
                SpawnEnemy(pick);
            }

            // Ambient xp drops so leveling does not depend only on kills
            xpSpawnTimer -= dt;
            if (xpSpawnTimer <= 0f)
            {
                xpSpawnTimer = Rng.Range(14f, 22f);
                float ang = Rng.Range(0f, 6.2831853f);
                float dist = Rng.Range(180f, 360f);
                Gems.Add(new Gem { id = NextId(), x = PlayerX + (float)Math.Cos(ang) * dist, y = PlayerY + (float)Math.Sin(ang) * dist, value = 5, life = 120f });
            }

            // Ambient mana drops so mana does not depend only on kills
            manaSpawnTimer -= dt;
            if (manaSpawnTimer <= 0f)
            {
                manaSpawnTimer = Rng.Range(24f, 40f);
                float mang = Rng.Range(0f, 6.2831853f);
                float mdist = Rng.Range(160f, 340f);
                ManaBalls.Add(new ManaBall { id = NextId(), x = PlayerX + (float)Math.Cos(mang) * mdist, y = PlayerY + (float)Math.Sin(mang) * mdist, value = 5f, radius = 14f, life = 120f });
            }

            float mx = input.moveX, my = input.moveY;
            float len = (float)Math.Sqrt(mx * mx + my * my);
            if (len > 1f) { mx /= len; my /= len; }
            MoveXNow = mx; MoveYNow = my;
            dashCd = Math.Max(0f, dashCd - dt);
            invuln = Math.Max(0f, invuln - dt);
            hitInvulnTimer = Math.Max(0f, hitInvulnTimer - dt);
            if (input.dash && dashCd <= 0f && DashAllowed)
            {
                dashTimer = BalanceFactory.DashDuration;
                if (len > 0.1f) { DashDirX = mx / len; DashDirY = my / len; }
                else { DashDirX = (float)Math.Cos(FaceAngle); DashDirY = (float)Math.Sin(FaceAngle); }
                if (HasRelic("runeOfTides")) Mana = Math.Min(100f, Mana + 4f * RelicMul("runeOfTides"));
                dashCd = BalanceFactory.DashCooldown * dashCdMulEffective * (HasRelic("dashEcho") ? 1f / (1f + 0.08f * RelicMul("dashEcho")) : 1f);
                invuln = Math.Max(invuln, 0.2f);
                if (HasRelic("dashTrail"))
                    Zones.Add(new Zone { id = NextId(), kind = "dashTrail", x = PlayerX, y = PlayerY, radius = 54f, life = 2.5f });
                Log.Add("dash");
            }
            dashTimer = Math.Max(0f, dashTimer - dt);
            float speed = stats.speed * (dashTimer > 0f ? 3f : 1f);
            if (dashTimer > 0f && (DashDirX != 0f || DashDirY != 0f))
            {
                PlayerX += DashDirX * speed * dt;
                PlayerY += DashDirY * speed * dt;
            }
            else
            {
                PlayerX += mx * speed * dt;
                PlayerY += my * speed * dt;
            }
            if (len > 0.1f) FaceAngle = (float)Math.Atan2(my, mx);
            if (stats.regen > 0f) PlayerHp = Math.Min(stats.maxHp, PlayerHp + stats.regen * dt);
            BuffSpeed = Math.Max(0f, BuffSpeed - dt);
            BuffDamage = Math.Max(0f, BuffDamage - dt);
            BuffRegen = Math.Max(0f, BuffRegen - dt);
            if (input.ultimate && Mana >= 100f) ReleaseUltimate();

            RebuildGrid();
            UpdateWeapons(dt, stats);
            UpdateEnemies(dt, stats);
            SeparateEnemies();
            UpdateProjectiles(dt);
            UpdatePickups(dt, stats);
            UpdateZones(dt, stats);
            statusTick += dt;
            if (statusTick >= 0.1f) { ApplyStatusTicks(0.1f); statusTick = 0f; }
            foreach (var t in Texts) t.life -= dt;
            Texts.RemoveAll(t => t.life <= 0f);
            ProcessPendingSpawns();

            if (PlayerHp <= 0f && !Lost)
            {
                if (HasRelic("phoenixFeather") && !phoenixUsed)
                {
                    phoenixUsed = true;
                    PlayerHp = stats.maxHp * 0.5f;
                    invuln = 2f;
                    Log.Add("phoenix");
                }
                else
                {
                    Lost = true;
                    DeathCause = string.IsNullOrEmpty(LastDamageBy) ? "unknown" : LastDamageBy;
                    State = SimState.Lost;
                    Log.Add("lost");
                }
            }
        }

        public void RebuildGrid()
        {
            grid = new Dictionary<long, List<Enemy>>();
            foreach (var e in Enemies)
            {
                if (e.dead) continue;
                long key = GridKey(e.x, e.y);
                if (!grid.TryGetValue(key, out var bucket)) { bucket = new List<Enemy>(); grid[key] = bucket; }
                bucket.Add(e);
            }
        }

        private static long GridKey(float x, float y)
        {
            long cx = (long)Math.Floor(x / 100f);
            long cy = (long)Math.Floor(y / 100f);
            return (cx << 32) ^ (cy & 0xffffffffL);
        }

        private IEnumerable<Enemy> GridCellsIn(float x, float y, float radius)
        {
            long x0 = (long)Math.Floor((x - radius) / 100f), x1 = (long)Math.Floor((x + radius) / 100f);
            long y0 = (long)Math.Floor((y - radius) / 100f), y1 = (long)Math.Floor((y + radius) / 100f);
            for (long cx = x0; cx <= x1; cx++)
            {
                for (long cy = y0; cy <= y1; cy++)
                {
                    long key = (cx << 32) ^ (cy & 0xffffffffL);
                    if (grid != null && grid.TryGetValue(key, out var bucket))
                        foreach (var e in bucket) yield return e;
                }
            }
        }

        public Enemy NearestEnemy(float x, float y, float maxDist = float.MaxValue)
        {
            if (grid != null && maxDist < float.MaxValue)
            {
                Enemy gridBest = null;
                float gridBestDist = maxDist * maxDist;
                foreach (var e in GridCellsIn(x, y, maxDist))
                {
                    if (e.dead) continue;
                    float d = (e.x - x) * (e.x - x) + (e.y - y) * (e.y - y);
                    if (d < gridBestDist) { gridBestDist = d; gridBest = e; }
                }
                return gridBest;
            }
            Enemy best = null;
            float bestDist = maxDist * maxDist;
            foreach (var e in Enemies)
            {
                if (e.dead) continue;
                float d = (e.x - x) * (e.x - x) + (e.y - y) * (e.y - y);
                if (d < bestDist) { bestDist = d; best = e; }
            }
            return best;
        }

        public List<Enemy> EnemiesWithin(float x, float y, float radius)
        {
            var outList = new List<Enemy>();
            float r2 = radius * radius;
            var source = grid != null ? GridCellsIn(x, y, radius) : (IEnumerable<Enemy>)Enemies;
            foreach (var e in source)
            {
                if (e.dead) continue;
                if ((e.x - x) * (e.x - x) + (e.y - y) * (e.y - y) <= r2) outList.Add(e);
            }
            return outList;
        }

        private BalanceFactory.LevelStats WeaponStatsOf(OwnedWeapon owned, PlayerStats stats)
        {
            var wdata = Db.Weapon(owned.id);
            var baseStats = BalanceFactory.WeaponAtLevel(wdata, owned.level);
            int Mod(string key) => owned.mods.TryGetValue(key, out int v) ? v : 0;
            float damage = baseStats.damage * stats.damageMul * (1f + 0.15f * Mod("damage"));
            int count = baseStats.count + Mod("extra");
            float cooldown = baseStats.cooldown * stats.cooldownMul * Math.Max(0.4f, 1f - 0.1f * Mod("rapid"));
            float area = baseStats.area * stats.areaMul * (1f + 0.12f * Mod("area"));
            float radius = baseStats.radius * stats.areaMul * (1f + 0.12f * Mod("area"));
            int pierce = baseStats.pierce == 99 ? 99 : baseStats.pierce + Mod("pierce");
            if (wdata.form == WeaponForm.Projectile)
                count = (int)StatRules.Resolve("projectileCount", count + stats.projectileAdd, 0f, 1f);
            if (owned.evolved)
            {
                ApplyEvolution(owned.id, ref damage, ref cooldown, ref area, ref radius, ref count);
            }
            baseStats.damage = damage;
            baseStats.cooldown = cooldown;
            baseStats.count = count;
            baseStats.area = area;
            baseStats.radius = radius;
            baseStats.pierce = pierce;
            baseStats.bounce = Mod("bounce");
            baseStats.element = owned.fusedElement ?? wdata.element;
            if (wdata.form == WeaponForm.Chain)
                baseStats.jumps = (int)StatRules.Resolve("chainJumps", baseStats.jumps, 0f, 1f);
            return baseStats;
        }

        private void ApplyEvolution(string weaponId, ref float damage, ref float cooldown, ref float area, ref float radius, ref int count)
        {
            switch (weaponId)
            {
                case "lightArrow": damage *= 2.0f; count += 2; break;
                case "flameBolt": damage *= 2.0f; count += 2; break;
                case "earthOrbit": damage *= 1.8f; area *= 1.5f; radius *= 1.5f; break;
                case "chainLightning": damage *= 1.7f; cooldown *= 0.6f; break;
                case "dewAura": damage *= 2.2f; break;
                case "runeMine": damage *= 1.8f; break;
                case "zephyrBlade": damage *= 1.9f; count += 1; break;
                case "tidalBolt": damage *= 2.0f; count += 1; break;
                case "stormOrbit": damage *= 1.9f; area *= 1.4f; radius *= 1.4f; break;
                case "stoneChain": damage *= 1.8f; cooldown *= 0.7f; break;
                case "galeAura": damage *= 2.1f; area *= 1.5f; radius *= 1.5f; break;
                case "dawnChain": damage *= 1.8f; cooldown *= 0.65f; break;
                case "emberMine": damage *= 1.9f; break;
                case "cometMortar": damage *= 1.9f; area *= 1.3f; radius *= 1.3f; break;
                case "galeBoomer": damage *= 1.9f; count += 1; break;
                case "frostFan": damage *= 1.9f; count += 1; break;
            }
        }

        private void UpdateWeapons(float dt, PlayerStats stats)
        {
            foreach (var owned in Weapons)
            {
                var w = WeaponStatsOf(owned, stats);
                var wdata = w.data;
                owned.timer -= dt;
                if (wdata.form == WeaponForm.Projectile)
                {
                    if (owned.timer <= 0f)
                    {
                        owned.timer = w.cooldown;
                        var target = NearestEnemy(PlayerX, PlayerY, 900f);
                        if (target != null && Projectiles.Count < CapProjectiles)
                        {
                            float baseAngle = (float)Math.Atan2(target.y - PlayerY, target.x - PlayerX);
                            for (int i = 0; i < w.count; i++)
                            {
                                float spread = (i - (w.count - 1) / 2f) * 0.14f;
                                float a = baseAngle + spread;
                                Projectiles.Add(new Projectile
                                {
                                    id = NextId(), x = PlayerX, y = PlayerY,
                                    vx = (float)Math.Cos(a) * wdata.speed,
                                    vy = (float)Math.Sin(a) * wdata.speed,
                                    damage = w.damage, pierce = w.pierce, element = w.element, bounce = w.bounce,
                                    life = wdata.life * stats.durationMul, radius = 7f * w.area,
                                });
                            }
                        }
                    }
                }
                else if (wdata.form == WeaponForm.Orbit)
                {
                    owned.orbitAngle += wdata.orbitSpeed * dt * stats.durationMul;
                    owned.orbPoints.Clear();
                    for (int i = 0; i < w.count; i++)
                    {
                        float a = (float)(owned.orbitAngle + i * Math.PI * 2f / w.count);
                        float ox = PlayerX + (float)Math.Cos(a) * wdata.orbitRadius * stats.areaMul;
                        float oy = PlayerY + (float)Math.Sin(a) * wdata.orbitRadius * stats.areaMul;
                        owned.orbPoints.Add(new Vector2Like(ox, oy));
                        foreach (var e in EnemiesWithin(ox, oy, 26f * w.area))
                        {
                            if (e.orbitHitCd > 0f) continue;
                            e.orbitHitCd = 0.45f;
                            DamageEnemy(e, w.damage, w.element, stats);
                        }
                    }
                }
                else if (wdata.form == WeaponForm.Chain)
                {
                    if (owned.timer <= 0f)
                    {
                        owned.timer = w.cooldown;
                        var current = NearestEnemy(PlayerX, PlayerY, wdata.range * stats.areaMul);
                        var hit = new HashSet<int>();
                        var chainPoints = new List<Vector2Like> { new Vector2Like(PlayerX, PlayerY) };
                        float dmg = w.damage;
                        while (current != null && hit.Count <= w.jumps)
                        {
                            hit.Add(current.id);
                            DamageEnemy(current, dmg, w.element, stats);
                            chainPoints.Add(new Vector2Like(current.x, current.y));
                            dmg *= 0.75f;
                            var from = current;
                            Enemy next = null; float best = 240f * 240f;
                            foreach (var e in Enemies)
                            {
                                if (e.dead || hit.Contains(e.id)) continue;
                                float d = (e.x - from.x) * (e.x - from.x) + (e.y - from.y) * (e.y - from.y);
                                if (d < best) { best = d; next = e; }
                            }
                            current = next;
                        }
                        if (chainPoints.Count > 1) ChainFxList.Add(new ChainFx { points = chainPoints, life = 0.18f, element = w.element });
                    }
                }
                else if (wdata.form == WeaponForm.Aura)
                {
                    if (owned.timer <= 0f)
                    {
                        owned.timer = w.cooldown;
                        float radius = wdata.radius * stats.areaMul;
                        foreach (var e in EnemiesWithin(PlayerX, PlayerY, radius))
                            DamageEnemy(e, w.damage, w.element, stats);
                        if (owned.evolved && owned.id == "dewAura")
                            PlayerHp = Math.Min(stats.maxHp, PlayerHp + w.damage * 0.03f);
                        Zones.Add(new Zone { id = NextId(), kind = "aura", x = PlayerX, y = PlayerY, radius = radius, life = w.cooldown, element = w.element });
                    }
                }
                else if (wdata.form == WeaponForm.Mine)
                {
                    if (owned.timer <= 0f)
                    {
                        owned.timer = w.cooldown;
                        Mines.Add(new Mine
                        {
                            id = NextId(), x = PlayerX, y = PlayerY, damage = w.damage, element = w.element,
                            radius = wdata.radius * stats.areaMul, trigger = wdata.triggerRadius * stats.areaMul,
                            life = wdata.life * stats.durationMul, evolved = owned.evolved,
                        });
                        if (Mines.Count > CapMines) Mines.RemoveAt(0);
                    }
                }
                else if (wdata.form == WeaponForm.Mortar)
                {
                    if (owned.timer <= 0f)
                    {
                        owned.timer = w.cooldown;
                        var target = NearestEnemy(PlayerX, PlayerY, 900f);
                        if (target != null && Projectiles.Count < CapProjectiles)
                        {
                            float dist = (float)Math.Sqrt((target.x - PlayerX) * (target.x - PlayerX) + (target.y - PlayerY) * (target.y - PlayerY));
                            if (dist < 1f) dist = 1f;
                            float baseAngle = (float)Math.Atan2(target.y - PlayerY, target.x - PlayerX);
                            for (int i = 0; i < w.count; i++)
                            {
                                float a = baseAngle + (i - (w.count - 1) / 2f) * 0.12f;
                                float travel = Math.Min(Math.Max(dist / wdata.speed, 0.3f), wdata.life * stats.durationMul);
                                Projectiles.Add(new Projectile
                                {
                                    id = NextId(), x = PlayerX, y = PlayerY,
                                    vx = (float)Math.Cos(a) * wdata.speed,
                                    vy = (float)Math.Sin(a) * wdata.speed,
                                    damage = w.damage, pierce = 0, element = w.element,
                                    life = travel, radius = 10f, mortar = true,
                                    explodeRadius = w.radius,
                                });
                            }
                        }
                    }
                }
                else if (wdata.form == WeaponForm.Boomerang)
                {
                    if (owned.timer <= 0f)
                    {
                        owned.timer = w.cooldown;
                        var target = NearestEnemy(PlayerX, PlayerY, 900f);
                        if (target != null && Projectiles.Count < CapProjectiles)
                        {
                            float baseAngle = (float)Math.Atan2(target.y - PlayerY, target.x - PlayerX);
                            for (int i = 0; i < w.count; i++)
                            {
                                float a = baseAngle + (i - (w.count - 1) / 2f) * 0.16f;
                                float life = wdata.life * stats.durationMul;
                                Projectiles.Add(new Projectile
                                {
                                    id = NextId(), x = PlayerX, y = PlayerY,
                                    vx = (float)Math.Cos(a) * wdata.speed,
                                    vy = (float)Math.Sin(a) * wdata.speed,
                                    damage = w.damage, pierce = 99, element = w.element,
                                    life = life, maxLife = life, radius = 9f * w.area, boomerang = true,
                                });
                            }
                        }
                    }
                }
            }

            // Mine triggers
            var toExplode = new List<Mine>();
            foreach (var mine in Mines)
            {
                mine.life -= dt;
                if (EnemiesWithin(mine.x, mine.y, mine.trigger).Count > 0 || mine.life <= 0f) toExplode.Add(mine);
            }
            foreach (var mine in toExplode)
            {
                if (!Mines.Contains(mine)) continue;
                Mines.Remove(mine);
                if (mine.life <= 0f) continue;
                ExplosionFxList.Add(new ExplosionFx { x = mine.x, y = mine.y, radius = mine.radius, life = 0.3f, maxLife = 0.3f, element = mine.element });
                Log.Add("explode");
                foreach (var e in EnemiesWithin(mine.x, mine.y, mine.radius))
                    DamageEnemy(e, mine.damage, mine.element, stats);
                if (mine.evolved)
                {
                    var chain = Mines.FindAll(m => Math.Abs(m.x - mine.x) + Math.Abs(m.y - mine.y) < 400f);
                    foreach (var other in chain)
                    {
                        Mines.Remove(other);
                        foreach (var e in EnemiesWithin(other.x, other.y, other.radius))
                            DamageEnemy(e, other.damage, other.element, stats);
                    }
                }
            }
        }

        private void UpdateEnemies(float dt, PlayerStats stats)
        {
            foreach (var e in Enemies)
            {
                if (e.dead) continue;
                e.hitFlash = Math.Max(0f, e.hitFlash - dt * 6f);
                e.orbitHitCd = Math.Max(0f, e.orbitHitCd - dt);
                e.reactionCd = Math.Max(0f, e.reactionCd - dt);
                bool locked = e.shocked > 0f || e.frozen > 0f || e.confused > 0f;
                float dx = PlayerX - e.x, dy = PlayerY - e.y;
                float dist = (float)Math.Sqrt(dx * dx + dy * dy);
                if (dist < 0.001f) dist = 0.001f;
                float ux = dx / dist, uy = dy / dist;
                float speedMul = 1f;
                if (e.hindered > 0f) speedMul *= 0.65f;
                if (e.dazzled > 0f) speedMul *= 0.8f;
                if (e.wet > 0f) speedMul *= 0.9f;

                if (!locked)
                {
                    if (e.behavior == EnemyBehavior.Weave)
                {
                    float weavePerp = (float)Math.Sin(Time * 5f + e.seedPhase) * 1.5f;
                    float weaveSurge = 1f + (float)Math.Sin(Time * 2.2f + e.seedPhase) * 0.25f;
                    e.x += (ux - uy * weavePerp) * e.speed * weaveSurge * speedMul * dt;
                    e.y += (uy + ux * weavePerp) * e.speed * weaveSurge * speedMul * dt;
                }
                else if (e.behavior == EnemyBehavior.Zigzag)
                    {
                        float perp = (float)Math.Sin(Time * 3f + e.seedPhase) * 0.8f;
                        e.x += (ux - uy * perp) * e.speed * speedMul * dt;
                        e.y += (uy + ux * perp) * e.speed * speedMul * dt;
                    }
                    else if (e.behavior == EnemyBehavior.Ranged)
                    {
                        float want = e.range > 0f ? e.range : 300f;
                        if (dist > want + 30f) { e.x += ux * e.speed * speedMul * dt; e.y += uy * e.speed * speedMul * dt; }
                        else if (dist < want - 60f) { e.x -= ux * e.speed * 0.7f * dt; e.y -= uy * e.speed * 0.7f * dt; }
                        e.shootTimer -= dt;
                        if (e.shootTimer <= 0f && dist < 560f && EnemyBullets.Count < CapEnemyBullets)
                        {
                            e.shootTimer = (e.shootCd > 0f ? e.shootCd : 3f) * (e.dazzled > 0f ? 1.6f : 1f) * (FogTimer > 0f ? 0.8f : 1f);
                            EnemyBullets.Add(new Bullet { id = NextId(), x = e.x, y = e.y, vx = ux * 190f, vy = uy * 190f, damage = e.damage, radius = 8f, life = 4f, poison = e.type == "spitter" });
                        }
                        if (e.summonEvery > 0f)
                        {
                            e.summonTimer -= dt;
                            if (e.summonTimer <= 0f && Enemies.Count < CapEnemies)
                            {
                                e.summonTimer = e.summonEvery;
                                QueueSpawn("shadow", e.x + Rng.Range(-70f, 70f), e.y + Rng.Range(-70f, 70f));
                            }
                        }
                    }
                    else if (e.behavior == EnemyBehavior.Charger)
                    {
                        e.chargeTimer -= dt;
                        if (e.chargeState == "chase")
                        {
                            e.x += ux * e.speed * speedMul * dt; e.y += uy * e.speed * speedMul * dt;
                            if (dist < 320f && e.chargeTimer <= 0f) { e.chargeState = "windup"; e.chargeTimer = 0.7f; }
                        }
                        else if (e.chargeState == "windup")
                        {
                            e.chargeDirX = ux; e.chargeDirY = uy;
                            if (e.chargeTimer <= 0f) { e.chargeState = "charging"; e.chargeTimer = 0.65f; }
                        }
                        else if (e.chargeState == "charging")
                        {
                            e.x += e.chargeDirX * e.speed * 3.4f * dt;
                            e.y += e.chargeDirY * e.speed * 3.4f * dt;
                            if (e.chargeTimer <= 0f) { e.chargeState = "rest"; e.chargeTimer = 2.2f; }
                        }
                        else if (e.chargeTimer <= 0f) e.chargeState = "chase";
                    }
                    else if (e.behavior == EnemyBehavior.Boss)
                    {
                        int phase = BossPhaseOf(e.maxHp > 0f ? e.hp / e.maxHp : 1f);
                        if (phase >= 2)
                        {
                            e.bossChargeCd -= dt;
                            e.chargeTimer -= dt;
                            if (e.chargeState == "chase")
                            {
                                e.x += ux * e.speed * speedMul * dt;
                                e.y += uy * e.speed * speedMul * dt;
                                if (e.bossChargeCd <= 0f && dist < 520f) { e.chargeState = "windup"; e.chargeTimer = 0.8f; }
                            }
                            else if (e.chargeState == "windup")
                            {
                                e.chargeDirX = ux; e.chargeDirY = uy;
                                if (e.chargeTimer <= 0f) { e.chargeState = "charging"; e.chargeTimer = 0.55f; }
                            }
                            else if (e.chargeState == "charging")
                            {
                                e.x += e.chargeDirX * e.speed * 5f * dt;
                                e.y += e.chargeDirY * e.speed * 5f * dt;
                                if (e.chargeTimer <= 0f) { e.chargeState = "rest"; e.chargeTimer = 1.2f; e.bossChargeCd = 5f; }
                            }
                            else if (e.chargeTimer <= 0f) e.chargeState = "chase";
                        }
                        else
                        {
                            float bossSpeed = e.speed * speedMul;
                            e.x += ux * bossSpeed * dt; e.y += uy * bossSpeed * dt;
                        }
                        e.bossTimer -= dt;
                        if (e.bossTimer <= 0f)
                        {
                            e.bossTimer = phase == 3 ? 2.2f : 3.2f;
                            int n = phase == 1 ? 10 : 14;
                            for (int i = 0; i < n && EnemyBullets.Count < CapEnemyBullets; i++)
                            {
                                float a = (float)(i * Math.PI * 2f / n + Time);
                                EnemyBullets.Add(new Bullet { id = NextId(), x = e.x, y = e.y, vx = (float)Math.Cos(a) * 150f, vy = (float)Math.Sin(a) * 150f, damage = e.damage * 0.6f, radius = 9f, life = 5f });
                            }
                            if (phase >= 2)
                            {
                                for (int i = 0; i < 3; i++)
                                    Hazards.Add(new Hazard { id = NextId(), x = PlayerX + Rng.Range(-220f, 220f), y = PlayerY + Rng.Range(-220f, 220f), radius = 70f, timer = 0.9f, damage = e.damage });
                            }
                            if (phase == 1 && Enemies.Count < CapEnemies - 10)
                            {
                                SpawnEnemy("shadow", e.x + 90f, e.y);
                                SpawnEnemy("shadow", e.x - 90f, e.y);
                            }
                        }
                    }
                    else if (e.type == "bomber")
                    {
                        if (dist < 85f)
                        {
                            e.fuseTimer += dt;
                            e.x += ux * e.speed * 0.15f * dt;
                            e.y += uy * e.speed * 0.15f * dt;
                            if (e.fuseTimer >= 0.7f && !e.dead)
                            {
                                float boomRadius = 130f;
                                if (invuln <= 0f && dist < boomRadius + 16f)
                                {
                                    float dmg = StatRules.DamageAfterArmor(e.damage, stats.armor);
                                    LastDamageBy = "enemy";
                                    PlayerHp -= dmg;
                                    AddText(PlayerX, PlayerY - 26f, dmg, "#ff7a7a");
                                }
                                foreach (var other in EnemiesWithin(e.x, e.y, boomRadius))
                                    if (other.id != e.id) DamageEnemy(other, 45f, ElementId.Fire, stats, true);
                                ExplosionFxList.Add(new ExplosionFx { x = e.x, y = e.y, radius = boomRadius, life = 0.3f, maxLife = 0.3f, element = ElementId.Fire });
                                Log.Add("bomber:explode");
                                KillEnemy(e, stats);
                            }
                        }
                        else
                        {
                            e.fuseTimer = Math.Max(0f, e.fuseTimer - dt * 2f);
                            e.x += ux * e.speed * speedMul * dt;
                            e.y += uy * e.speed * speedMul * dt;
                        }
                    }
                    else
                    {
                        e.x += ux * e.speed * speedMul * dt;
                        e.y += uy * e.speed * speedMul * dt;
                    }
                }

                if (!e.dead && dist < e.radius + 16f && invuln <= 0f && hitInvulnTimer <= 0f)
                {
                    float dmg = StatRules.DamageAfterArmor(e.damage, stats.armor);
                    LastDamageBy = "enemy";
                    PlayerHp -= dmg;
                    AddText(PlayerX, PlayerY - 26f, dmg, "#ff7a7a");
                    hitInvulnTimer = Character.hitInvuln > 0f ? Character.hitInvuln : 0.35f;
                    if (HasRelic("thornWard")) DamageEnemy(e, 20f * RelicMul("thornWard"), ElementId.Light, stats, true);
                    if (HasRelic("frostWard"))
                    {
                        float frostMul = RelicMul("frostWard");
                        foreach (var near in EnemiesWithin(PlayerX, PlayerY, 220f))
                            near.hindered = Math.Max(near.hindered, 1.5f * frostMul);
                    }
                    if (HasRelic("secondWind") && PlayerHp <= stats.maxHp * 0.25f && !SecondWindUsed)
                    {
                        SecondWindUsed = true;
                        PlayerHp = Math.Min(stats.maxHp, PlayerHp + stats.maxHp * 0.3f);
                        invuln = 1.2f;
                        Log.Add("secondWind");
                    }
                }
            }
            Enemies.RemoveAll(e => e.dead);

            foreach (var b in EnemyBullets)
            {
                b.x += b.vx * dt; b.y += b.vy * dt; b.life -= dt;
                if (invuln <= 0f && Math.Abs(b.x - PlayerX) + Math.Abs(b.y - PlayerY) < 9999f &&
                    (b.x - PlayerX) * (b.x - PlayerX) + (b.y - PlayerY) * (b.y - PlayerY) < (b.radius + 16f) * (b.radius + 16f))
                {
                    b.life = 0f;
                    LastDamageBy = "bullet";
                    PlayerHp -= StatRules.DamageAfterArmor(b.damage, stats.armor);
                    AddText(PlayerX, PlayerY - 26f, b.damage, "#ff7a7a");
                }
            }
            foreach (var b in EnemyBullets)
            {
                if (b.life <= 0f && b.poison)
                    Zones.Add(new Zone { id = NextId(), kind = "poison", x = b.x, y = b.y, radius = 46f, life = 3f });
            }
            EnemyBullets.RemoveAll(b => b.life <= 0f);

            foreach (var hz in Hazards)
            {
                hz.timer -= dt;
                if (hz.timer <= 0f && !hz.done)
                {
                    hz.done = true;
                    if (invuln <= 0f && (hz.x - PlayerX) * (hz.x - PlayerX) + (hz.y - PlayerY) * (hz.y - PlayerY) < hz.radius * hz.radius)
                    {
                        LastDamageBy = "meteor";
                        PlayerHp -= StatRules.DamageAfterArmor(hz.damage, stats.armor);
                    }
                    foreach (var e in EnemiesWithin(hz.x, hz.y, hz.radius))
                        if (e.type != "boss") DamageEnemy(e, hz.damage * 2f, ElementId.Fire, stats, true);
                }
            }
            Hazards.RemoveAll(hz => hz.timer <= -0.4f);
        }

        private void ApplyStatusTicks(float dt)
        {
            var stats = PlayerStats();
            foreach (var e in Enemies)
            {
                if (e.dead) continue;
                e.burn = Math.Max(0f, e.burn - dt);
                e.wet = Math.Max(0f, e.wet - dt);
                e.hindered = Math.Max(0f, e.hindered - dt);
                e.shocked = Math.Max(0f, e.shocked - dt);
                e.dazzled = Math.Max(0f, e.dazzled - dt);
                e.frozen = Math.Max(0f, e.frozen - dt);
                e.confused = Math.Max(0f, e.confused - dt);
                if (e.burn > 0f)
                {
                    e.hp -= e.burnDps * dt;
                    if (e.hp <= 0f) KillEnemy(e, stats);
                }
            }
            Enemies.RemoveAll(e => e.dead);
        }

        public float DamageEnemy(Enemy enemy, float amount, ElementId element, PlayerStats stats, bool fromReaction = false)
        {
            if (enemy == null || enemy.dead) return 0f;
            var st = stats ?? PlayerStats();
            float dmg = amount;
            bool crit = Rng.Chance(st.critChance);
            if (crit) dmg *= st.critDamage > 0f ? st.critDamage : 1.8f;
            // Fusion element override for fused weapons is presentation level; base element drives status.
            if (element == ElementId.Lightning && enemy.dazzled > 0f) dmg *= 1.5f;
            if (enemy.armor > 0f) dmg = Math.Max(1f, dmg - enemy.armor);
            enemy.hp -= dmg;
            enemy.hitFlash = 1f;
            AddText(enemy.x, enemy.y - enemy.radius - 6f, dmg, crit ? "#ffd84d" : "#ffffff");
            if (!fromReaction && enemy.reactionCd <= 0f) TryReaction(enemy, element, dmg, st);
            ApplyElementStatus(enemy, element);
            if (enemy.hp <= 0f) KillEnemy(enemy, st);
            return dmg;
        }

        private void ApplyElementStatus(Enemy enemy, ElementId element)
        {
            string status = ElementNames.StatusFor(element);
            if (status == null) return;
            var keys = new[] { "burn", "wet", "hindered", "shocked", "dazzled", "frozen", "confused" };
            int active = 0; string oldest = null; float oldestValue = float.MaxValue;
            foreach (var k in keys)
                if (enemy.Status(k) > 0f) { active++; if (enemy.Status(k) < oldestValue) { oldestValue = enemy.Status(k); oldest = k; } }
            if (active >= 3 && enemy.Status(status) <= 0f && oldest != null) enemy.SetStatus(oldest, 0f);
            float duration = DurationFor(status);
            enemy.SetStatus(status, Math.Max(enemy.Status(status), duration));
            if (status == "burn") enemy.burnDps = Math.Max(enemy.burnDps, 4f + Level * 0.6f);
            if (status == "knocked")
            {
                float a = (float)Math.Atan2(enemy.y - PlayerY, enemy.x - PlayerX);
                enemy.x += (float)Math.Cos(a) * 14f;
                enemy.y += (float)Math.Sin(a) * 14f;
            }
        }

        private float DurationFor(string status)
        {
            switch (status)
            {
                case "burn": return 3f;
                case "wet": return 4f;
                case "hindered": return 2f;
                case "knocked": return 0.2f;
                case "shocked": return 0.5f;
                case "dazzled": return 3f;
                case "frozen": return 1.6f;
                case "confused": return 1f;
                default: return 2f;
            }
        }

        private void TryReaction(Enemy enemy, ElementId element, float dmg, PlayerStats stats)
        {
            bool reacted = false;
            if (element == ElementId.Lightning && enemy.wet > 0f)
            {
                int chained = 0;
                foreach (var t in EnemiesWithin(enemy.x, enemy.y, 240f))
                {
                    if (t.dead || t.id == enemy.id || t.wet <= 0f || chained >= 3) continue;
                    DamageEnemy(t, dmg * 0.5f, ElementId.Storm, stats, true);
                    reacted = true;
                    chained++;
                }
            }
            else if (element == ElementId.Earth && enemy.frozen > 0f)
            {
                enemy.frozen = 0f;
                DamageEnemy(enemy, dmg * 2.2f, ElementId.Earth, stats, true);
                reacted = true;
            }
            else if (element == ElementId.Fire && enemy.wet > 0f)
            {
                enemy.confused = 1f;
                reacted = true;
            }
            else if (element == ElementId.Wind && enemy.burn > 0f)
            {
                int spread = 0;
                foreach (var t in EnemiesWithin(enemy.x, enemy.y, 200f))
                {
                    if (t.dead || t.id == enemy.id || spread >= 2) continue;
                    t.burn = 3f; t.burnDps = enemy.burnDps; spread++;
                }
                reacted = spread > 0;
            }
            else if (element == ElementId.Lightning && enemy.dazzled > 0f)
            {
                reacted = true; // bonus already applied
            }
            else if (element == ElementId.Light && enemy.hindered > 0f)
            {
                enemy.shocked = 0.5f;
                reacted = true;
            }
            if (reacted)
            {
                enemy.reactionCd = 0.5f;
                ExplosionFxList.Add(new ExplosionFx { x = enemy.x, y = enemy.y, radius = 46f, life = 0.3f, maxLife = 0.3f, element = element });
                Log.Add("reaction:" + element.ToString().ToLowerInvariant());
            }
        }

        private void QueueSpawn(string type, float x, float y, float mul = 1f)
        {
            pendingSpawns.Add(new PendingSpawn { type = type, x = x, y = y, mul = mul, atPos = true });
        }

        private void QueueSpawnAtRandom(string type, float mul = 1f)
        {
            pendingSpawns.Add(new PendingSpawn { type = type, mul = mul, atPos = false });
        }

        private void ProcessPendingSpawns()
        {
            if (pendingSpawns.Count == 0) return;
            var pending = new List<PendingSpawn>(pendingSpawns);
            pendingSpawns.Clear();
            foreach (var p in pending)
            {
                if (Enemies.Count >= CapEnemies) break;
                if (p.atPos) SpawnEnemy(p.type, p.x, p.y, p.mul);
                else SpawnEnemy(p.type, null, null, p.mul);
            }
        }

        private void KillEnemy(Enemy enemy, PlayerStats stats)
        {
            if (enemy.dead) return;
            enemy.dead = true;
            Kills++;
            if (enemy.xp > 0) DropGems(enemy.x, enemy.y, enemy.xp);
            float greedMul = HasRelic("greedSigil") ? RelicMul("greedSigil") : 0f;
            if (Rng.Chance(0.08f * (1f + 0.5f * greedMul) * (stats.coinMul > 0f ? stats.coinMul : 1f))) RunCoins += 1;
            if (HasRelic("manaHarvest") && Rng.Chance(0.1f * RelicMul("manaHarvest")))
                Mana = Math.Min(100f, Mana + 2f);
            if (HasRelic("soulSiphon") && PlayerHp > 0f)
                PlayerHp = Math.Min(PlayerStats().maxHp, PlayerHp + 1f * RelicMul("soulSiphon"));
            if (enemy.type == "splitter")
            {
                QueueSpawn("shadow", enemy.x - 24f, enemy.y, 0.6f);
                QueueSpawn("shadow", enemy.x + 24f, enemy.y, 0.6f);
            }
            if (Rng.Chance(0.02f)) Drops.Add(new Drop { id = NextId(), kind = "meat", x = enemy.x, y = enemy.y, radius = 18f, life = 30f });
            if (Rng.Chance(0.008f)) Drops.Add(new Drop { id = NextId(), kind = Rng.Chance(0.5f) ? "magnet" : "bomb", x = enemy.x, y = enemy.y, radius = 18f, life = 30f });

            if (HasRelic("killExplode") && Rng.Chance(0.08f))
            {
                float mul = RelicMul("killExplode");
                foreach (var e in EnemiesWithin(enemy.x, enemy.y, 90f))
                    if (!e.dead && e.id != enemy.id) DamageEnemy(e, 25f * mul, ElementId.Fire, PlayerStats(), true);
            }
            if (HasRelic("runeOfEmbers") && Kills % 25 == 0)
            {
                float mul = RelicMul("runeOfEmbers");
                foreach (var e in EnemiesWithin(PlayerX, PlayerY, 220f))
                    DamageEnemy(e, 40f * mul, ElementId.Fire, PlayerStats(), true);
                Log.Add("runeEmbers");
            }
            if (enemy.elite)
            {
                ExplosionFxList.Add(new ExplosionFx { x = enemy.x, y = enemy.y, radius = 90f, life = 0.35f, maxLife = 0.35f, element = ElementId.Fire });
                ManaBalls.Add(new ManaBall { id = NextId(), x = enemy.x, y = enemy.y, value = 25f, radius = 16f, life = 60f });
                Drops.Add(new Drop { id = NextId(), kind = "chest", x = enemy.x, y = enemy.y, radius = 26f, life = 9999f });
                Journal.Add("elite_" + enemy.type + "_kill");
                Log.Add("eliteDown");
            }
            if (enemy.type == "boss")
            {
                ExplosionFxList.Add(new ExplosionFx { x = enemy.x, y = enemy.y, radius = 170f, life = 0.5f, maxLife = 0.5f, element = ElementId.Fire });
                BossDefeated = true;
                Log.Add("bossDown");
                ManaBalls.Add(new ManaBall { id = NextId(), x = enemy.x, y = enemy.y, value = 50f, radius = 18f, life = 9999f });
                Drops.Add(new Drop { id = NextId(), kind = "chest", bossChest = true, x = enemy.x + 40f, y = enemy.y, radius = 28f, life = 9999f });
                Journal.Add("boss_kill");
                if (!Infinite && !FinalWaveSpawned)
                {
                    FinalWaveSpawned = true;
                    var pool = new List<string> { "shadow", "bat", "golem", "charger" };
                    for (int i = 0; i < Area.finalWaveCount; i++)
                        QueueSpawnAtRandom(Rng.Pick(pool), 1.2f);
                    Log.Add("finalWave:spawn");
                }
            }
            if (Kills % 100 == 0)
                ManaBalls.Add(new ManaBall { id = NextId(), x = enemy.x, y = enemy.y, value = 5f, radius = 14f, life = 45f });
            if (Kills - ChestKillsMark >= Area.chestKillEvery)
            {
                ChestKillsMark = Kills;
                Drops.Add(new Drop { id = NextId(), kind = "treasure", x = enemy.x + Rng.Range(-60f, 60f), y = enemy.y + Rng.Range(-60f, 60f), radius = 24f, life = 9999f });
                Log.Add("treasure:spawn");
            }
            // Win check happens in UpdatePickups end of frame through CheckWin; enemy sweep may be mid-iteration here.
        }

        public void CheckWin()
        {
            if (BossDefeated && FinalWaveSpawned && !Infinite && !Won)
            {
                bool anyAlive = false;
                foreach (var e in Enemies) if (!e.dead) { anyAlive = true; break; }
                if (!anyAlive)
                {
                    Won = true;
                    State = SimState.Won;
                    Log.Add("won");
                }
            }
        }

        private void DropGems(float x, float y, int total)
        {
            int rest = total;
            foreach (int size in new[] { 25, 5, 1 })
            {
                while (rest >= size)
                {
                    Gems.Add(new Gem { id = NextId(), x = x + Rng.Range(-14f, 14f), y = y + Rng.Range(-14f, 14f), value = size, life = 90f });
                    rest -= size;
                }
            }
        }

        public void SeparateEnemies()
        {
            if (grid == null) return;
            foreach (var bucket in grid.Values)
            {
                for (int i = 0; i < bucket.Count; i++)
                {
                    for (int j = i + 1; j < bucket.Count; j++)
                    {
                        var a = bucket[i];
                        var b = bucket[j];
                        if (a.dead || b.dead || a.behavior == EnemyBehavior.Weave || b.behavior == EnemyBehavior.Weave) continue;
                        float dx = b.x - a.x;
                        float dy = b.y - a.y;
                        float minDist = a.radius + b.radius;
                        float d2 = dx * dx + dy * dy;
                        if (d2 > 0.01f && d2 < minDist * minDist)
                        {
                            float d = (float)Math.Sqrt(d2);
                            float push = (minDist - d) * 0.25f;
                            float ux = dx / d;
                            float uy = dy / d;
                            a.x -= ux * push;
                            a.y -= uy * push;
                            b.x += ux * push;
                            b.y += uy * push;
                        }
                    }
                }
            }
        }

        private void UpdateProjectiles(float dt)
        {
            for (int i = ChainFxList.Count - 1; i >= 0; i--) { ChainFxList[i].life -= dt; if (ChainFxList[i].life <= 0f) ChainFxList.RemoveAt(i); }
            for (int i = ExplosionFxList.Count - 1; i >= 0; i--) { ExplosionFxList[i].life -= dt; if (ExplosionFxList[i].life <= 0f) ExplosionFxList.RemoveAt(i); }
            var stats = PlayerStats();
            foreach (var pr in Projectiles)
            {
                pr.x += pr.vx * dt; pr.y += pr.vy * dt; pr.life -= dt;
                if (pr.boomerang && pr.life <= (pr.maxLife > 0f ? pr.maxLife : pr.life) * 0.5f)
                {
                    float dxB = PlayerX - pr.x;
                    float dyB = PlayerY - pr.y;
                    float dB = (float)Math.Sqrt(dxB * dxB + dyB * dyB);
                    if (dB < 0.01f) dB = 0.01f;
                    float spdB = (float)Math.Sqrt(pr.vx * pr.vx + pr.vy * pr.vy);
                    if (spdB < 1f) spdB = 520f;
                    pr.vx = dxB / dB * spdB;
                    pr.vy = dyB / dB * spdB;
                    if (dB < 26f) pr.life = 0f;
                }
                if (pr.mortar)
                {
                    if (pr.life <= 0f)
                    {
                        float er = pr.explodeRadius > 0f ? pr.explodeRadius : 80f;
                        foreach (var e in EnemiesWithin(pr.x, pr.y, er))
                            DamageEnemy(e, pr.damage, pr.element, stats);
                        AddText(pr.x, pr.y - 20f, pr.damage, "#ffb35e");
                        ExplosionFxList.Add(new ExplosionFx { x = pr.x, y = pr.y, radius = er, life = 0.3f, maxLife = 0.3f, element = pr.element });
                        Log.Add("explode");
                    }
                    continue;
                }
                foreach (var e in Enemies)
                {
                    if (e.dead || pr.hitIds.Contains(e.id)) continue;
                    float dx = e.x - pr.x, dy = e.y - pr.y;
                    if (dx * dx + dy * dy < (e.radius + pr.radius) * (e.radius + pr.radius))
                    {
                        pr.hitIds.Add(e.id);
                        DamageEnemy(e, pr.damage, pr.element, stats);
                        if (pr.hitIds.Count > pr.pierce)
                        {
                            bool bounced = false;
                            if (pr.bounce > 0)
                            {
                                Enemy target = null;
                                float best = 320f * 320f;
                                foreach (var cand in Enemies)
                                {
                                    if (cand.dead || pr.hitIds.Contains(cand.id)) continue;
                                    float dd = (cand.x - pr.x) * (cand.x - pr.x) + (cand.y - pr.y) * (cand.y - pr.y);
                                    if (dd < best) { best = dd; target = cand; }
                                }
                                if (target != null)
                                {
                                    float ang = (float)Math.Atan2(target.y - pr.y, target.x - pr.x);
                                    float spd = (float)Math.Sqrt(pr.vx * pr.vx + pr.vy * pr.vy);
                                    pr.vx = (float)Math.Cos(ang) * spd;
                                    pr.vy = (float)Math.Sin(ang) * spd;
                                    pr.bounce -= 1;
                                    pr.pierce = pr.hitIds.Count;
                                    pr.life = Math.Max(pr.life, 0.6f);
                                    bounced = true;
                                }
                            }
                            if (!bounced) pr.life = 0f;
                        }
                        break;
                    }
                }
            }
            Projectiles.RemoveAll(pr => pr.life <= 0f);
            while (Projectiles.Count > CapProjectiles) Projectiles.RemoveAt(0);
            Enemies.RemoveAll(e => e.dead);
        }

        private void UpdateZones(float dt, PlayerStats stats)
        {
            foreach (var z in Zones)
            {
                z.life -= dt;
                z.tick -= dt;
                if (z.kind == "poison" && z.tick <= 0f)
                {
                    z.tick = 0.5f;
                    if (invuln <= 0f)
                    {
                        float dx = PlayerX - z.x;
                        float dy = PlayerY - z.y;
                        if (dx * dx + dy * dy < (z.radius + 16f) * (z.radius + 16f))
                        {
                            float dmgTick = StatRules.DamageAfterArmor(6f, stats.armor);
                            LastDamageBy = "poison";
                            PlayerHp -= dmgTick;
                            AddText(PlayerX, PlayerY - 26f, dmgTick, "#9fe388");
                        }
                    }
                }
                if (z.kind == "dashTrail" && z.tick <= 0f)
                {
                    z.tick = 0.5f;
                    foreach (var e in EnemiesWithin(z.x, z.y, z.radius))
                        DamageEnemy(e, 18f, ElementId.Fire, stats, true);
                }
            }
            Zones.RemoveAll(z => z.life <= 0f);
        }

        private void UpdatePickups(float dt, PlayerStats stats)
        {
            foreach (var g in Gems)
            {
                g.life -= dt;
                float dx = PlayerX - g.x, dy = PlayerY - g.y;
                float dist = (float)Math.Sqrt(dx * dx + dy * dy);
                if (dist < stats.magnet && dist > 0.001f)
                {
                    float pull = 420f * dt;
                    g.x += dx / dist * pull;
                    g.y += dy / dist * pull;
                }
                if (dist < 16f + g.radius + 6f)
                {
                    g.life = 0f;
                    GainXp(g.value);
                    if (State != SimState.Running) return;
                }
            }
            Gems.RemoveAll(g => g.life <= 0f);
            MergeGems();

            foreach (var m in ManaBalls)
            {
                m.life -= dt;
                if (Math.Abs(m.x - PlayerX) + Math.Abs(m.y - PlayerY) < 9999f &&
                    (m.x - PlayerX) * (m.x - PlayerX) + (m.y - PlayerY) * (m.y - PlayerY) < (16f + m.radius + 10f) * (16f + m.radius + 10f))
                {
                    m.life = 0f;
                    Mana = Math.Min(100f, Mana + m.value);
                    ManaBallsTotal += (int)m.value;
                }
            }
            ManaBalls.RemoveAll(m => m.life <= 0f);

            foreach (var d in new List<Drop>(Drops))
            {
                if (d.kind == "merchant") continue;
                float dist = (float)Math.Sqrt((d.x - PlayerX) * (d.x - PlayerX) + (d.y - PlayerY) * (d.y - PlayerY));
                if (dist > 16f + d.radius) continue;
                if (d.kind == "meat") { d.life = 0f; PlayerHp = Math.Min(stats.maxHp, PlayerHp + 25f); }
                else if (d.kind == "magnet") { d.life = 0f; foreach (var g in Gems) { g.x = PlayerX + Rng.Range(-30f, 30f); g.y = PlayerY + Rng.Range(-30f, 30f); } }
                else if (d.kind == "bomb")
                {
                    d.life = 0f;
                    foreach (var e in new List<Enemy>(Enemies)) DamageEnemy(e, 150f, ElementId.Light, stats, true);
                }
                else if (d.kind == "chest" || d.kind == "treasure")
                {
                    d.life = 0f;
                    Drops.RemoveAll(x => x.life <= 0f);
                    OpenRelicSheet(d);
                    return;
                }
            }
            Drops.RemoveAll(d => d.life <= 0f);
            CheckWin();
        }

        private void MergeGems()
        {
            if (Gems.Count < 40) return;
            Gems.Sort((a, b) => a.value.CompareTo(b.value));
            var kept = new List<Gem>();
            int pool = 0;
            foreach (var g in Gems)
            {
                if (g.value < 25 && pool < 25) { pool += g.value; continue; }
                kept.Add(g);
            }
            if (pool > 0)
            {
                kept.Add(new Gem { id = NextId(), x = PlayerX + 30f, y = PlayerY, value = Math.Min(25, pool), radius = 12f, life = 90f });
                int rest = pool - 25;
                if (rest > 0) kept.Add(new Gem { id = NextId(), x = PlayerX + 50f, y = PlayerY, value = rest, life = 90f });
            }
            Gems = kept;
        }

        public void GainXp(int amount)
        {
            if (HasRelic("xpSurge")) amount = (int)Math.Round(amount * (1f + 0.1f * RelicMul("xpSurge")));
            float xpMulNow = PlayerStats().xpMul;
            amount = (int)Math.Round(amount * (xpMulNow > 0f ? xpMulNow : 1f));
            Xp += amount;
            if (Xp >= XpNext)
            {
                Xp -= XpNext;
                Level++;
                XpNext = StatRules.XpForLevel(Level);
                PendingChoices = BuildChoices();
                State = SimState.LevelUp;
                ExplosionFxList.Add(new ExplosionFx { x = PlayerX, y = PlayerY, radius = 90f, life = 0.4f, maxLife = 0.4f, element = ElementId.Light });
                Log.Add("levelup");
            }
        }

        public (OwnedWeapon, OwnedWeapon, ElementId)? FusionCandidate()
        {
            var fusions = BalanceFactory.Fusions();
            for (int i = 0; i < Weapons.Count; i++)
            for (int j = i + 1; j < Weapons.Count; j++)
            {
                var a = Weapons[i]; var b = Weapons[j];
                if (a.level < 3 || b.level < 3) continue;
                var wa = Db.Weapon(a.id); var wb = Db.Weapon(b.id);
                if (wa == null || wb == null) continue;
                string key = ElementNames.FusionKey(wa.element, wb.element);
                if (fusions.TryGetValue(key, out var fused)) return (a, b, fused);
            }
            return null;
        }

        public OwnedWeapon EvolutionCandidate()
        {
            foreach (var w in Weapons)
            {
                if (w.evolved || w.level < 8) continue;
                var wd = Db.Weapon(w.id);
                if (wd == null) continue;
                int pairedLv = Passives.TryGetValue(wd.pairedPassive, out int lv) ? lv : 0;
                if (pairedLv >= 2) return w;
            }
            return null;
        }

        public List<Card> BuildChoices()
        {
            var pool = new List<Card>();
            var ownedElements = new HashSet<ElementId>();
            foreach (var w in Weapons) { var wd = Db.Weapon(w.id); if (wd != null) ownedElements.Add(wd.element); }
            float Affinity(ElementId el) => ownedElements.Contains(el) ? 1.6f : 1f;

            var evo = EvolutionCandidate();
            if (evo != null) pool.Add(new Card { kind = "evolution", weapon = evo.id, weight = 3f });
            var fus = FusionCandidate();
            if (fus.HasValue)
            {
                string pairKey = string.CompareOrdinal(fus.Value.Item1.id, fus.Value.Item2.id) <= 0
                    ? fus.Value.Item1.id + "|" + fus.Value.Item2.id
                    : fus.Value.Item2.id + "|" + fus.Value.Item1.id;
                pool.Add(new Card { kind = "fusion", aId = fus.Value.Item1.id, bId = fus.Value.Item2.id, fusionElement = fus.Value.Item3, weight = Bookmarks.Contains(pairKey) ? 4.2f : 2.6f });
            }
            if (Weapons.Count < 5 && Db.weapons != null)
            {
                foreach (var wd in Db.weapons)
                    if (!Weapons.Exists(w => w.id == wd.id))
                        pool.Add(new Card { kind = "weaponNew", weapon = wd.id, weight = 1.4f * Affinity(wd.element) });
            }
            foreach (var w in Weapons)
                if (w.level < 8 && !w.evolved)
                    pool.Add(new Card { kind = "weaponUp", weapon = w.id, weight = 2f * Affinity(Db.Weapon(w.id).element) });
            int passiveKinds = Passives.Count;
            if (Db.passives != null)
            {
                foreach (var pd in Db.passives)
                {
                    int lv = Passives.TryGetValue(pd.id, out int v) ? v : 0;
                    if (lv < 5 && (lv > 0 || passiveKinds < 5))
                        pool.Add(new Card { kind = "passive", passive = pd.id, weight = 1.2f });
                }
            }
            foreach (var ownedWeapon in Weapons)
            {
                foreach (string modId in new[] { "pierce", "extra", "damage", "area", "rapid", "bounce" })
                {
                    int cur = ownedWeapon.mods.TryGetValue(modId, out int v) ? v : 0;
                    int cap = modId == "pierce" ? 2 : 3;
                    if (cur < cap) pool.Add(new Card { kind = "modifier", weapon = ownedWeapon.id, modifier = modId, weight = 0.85f });
                }
            }
            pool.Add(new Card { kind = "heal", weight = 0.5f });

            var chosen = new List<Card>();
            var used = new HashSet<string>();
            int guard = 0;
            while (chosen.Count < 3 && pool.Count > 0 && guard++ < 200)
            {
                float total = 0f;
                foreach (var c in pool) total += c.weight;
                float roll = Rng.Next() * total;
                int pickIndex = 0;
                for (int i = 0; i < pool.Count; i++)
                {
                    roll -= pool[i].weight;
                    if (roll <= 0f) { pickIndex = i; break; }
                }
                var card = pool[pickIndex];
                pool.RemoveAt(pickIndex);
                string key = card.kind + ":" + (card.weapon ?? card.passive ?? card.aId ?? "");
                if (used.Contains(key)) continue;
                used.Add(key);
                chosen.Add(card);
            }
            return chosen;
        }

        public void ApplyChoice(Card card)
        {
            if (card == null) return;
            if (card.kind == "weaponNew")
            {
                Weapons.Add(new OwnedWeapon { id = card.weapon, level = 1, timer = 0.3f });
                BookSeen.Add(card.weapon);
            }
            else if (card.kind == "weaponUp")
            {
                var w = Weapons.Find(x => x.id == card.weapon);
                if (w != null) w.level = Math.Min(8, w.level + 1);
            }
            else if (card.kind == "modifier")
            {
                var w = Weapons.Find(x => x.id == card.weapon);
                if (w != null)
                {
                    int cur = w.mods.TryGetValue(card.modifier, out int mv) ? mv : 0;
                    w.mods[card.modifier] = cur + 1;
                }
            }
            else if (card.kind == "kurniaCharge")
            {
                Mana = 100f;
                var st2 = PlayerStats();
                PlayerHp = Math.Min(st2.maxHp, PlayerHp + st2.maxHp * 0.2f);
            }
            else if (card.kind == "passive")
            {
                int lv = Passives.TryGetValue(card.passive, out int v) ? v : 0;
                Passives[card.passive] = Math.Min(5, lv + 1);
            }
            else if (card.kind == "heal")
            {
                var st = PlayerStats();
                PlayerHp = Math.Min(st.maxHp, PlayerHp + st.maxHp * 0.4f);
            }
            else if (card.kind == "evolution")
            {
                var w = Weapons.Find(x => x.id == card.weapon);
                if (w != null) w.evolved = true;
                Log.Add("evolution:" + card.weapon);
            }
            else if (card.kind == "fusion")
            {
                string keep = (card.aId == "lightArrow" || card.aId == "flameBolt") ? card.aId : card.bId;
                var keepWeapon = Weapons.Find(w => w.id == keep) ?? Weapons.Find(w => w.id == card.aId);
                Weapons.RemoveAll(w => w.id == card.aId || w.id == card.bId);
                if (keepWeapon != null)
                {
                    keepWeapon.level = 6;
                    keepWeapon.evolved = true;
                    keepWeapon.fusedElement = card.fusionElement;
                    Weapons.Add(keepWeapon);
                }
                Log.Add("fusion:" + card.fusionElement.ToString().ToLowerInvariant());
            }
            else if (card.kind == "blessing")
            {
                if (card.blessingId == "blessSpeed") BuffSpeed = 60f;
                else if (card.blessingId == "blessDamage") BuffDamage = 60f;
                else if (card.blessingId == "blessRegen") BuffRegen = 60f;
            }
            if (State == SimState.LevelUp || State == SimState.Blessing || State == SimState.Kurnia) State = SimState.Running;
        }

        public bool RerollChoices()
        {
            if (RerollLeft <= 0) return false;
            RerollLeft--;
            PendingChoices = BuildChoices();
            return true;
        }

        public bool SkipChoices()
        {
            if (SkipLeft <= 0) return false;
            SkipLeft--;
            RunCoins += 10;
            State = SimState.Running;
            return true;
        }

        public bool ReleaseUltimate()
        {
            if (Mana < 100f) return false;
            Mana = 0f;
            var stats = PlayerStats();
            float dmg = 180f + Level * 14f;
            var element = Character.weaponId == "chainLightning" ? ElementId.Lightning : ElementId.Light;
            foreach (var e in new List<Enemy>(Enemies)) DamageEnemy(e, dmg, element, stats, true);
            if (Character.id == "lira")
            {
                PlayerHp = Math.Min(stats.maxHp, PlayerHp + stats.maxHp * 0.25f);
            }
            else if (Character.id == "brann")
            {
                PlayerHp = Math.Min(stats.maxHp, PlayerHp + stats.maxHp * 0.1f);
                invuln = Math.Max(invuln, 3f);
            }
            else if (Character.id == "sefa")
            {
                Mana = 30f;
            }
            Log.Add("ultimate");
            return true;
        }

        public RelicInstance RollRelic(float gradeBonus = 0f)
        {
            RelicData chosen = null;
            var pool = new List<RelicData>();
            if (Db.relics != null)
                foreach (var r in Db.relics) if (!HasRelic(r.id)) pool.Add(r);
            if (pool.Count == 0) return null;
            chosen = Rng.Pick(pool);
            int grade = 0;
            float roll = Rng.Next();
            int total = 0;
            foreach (int w in chosen.gradeWeights) total += w;
            roll *= total;
            for (int i = 0; i < chosen.gradeWeights.Length; i++)
            {
                roll -= chosen.gradeWeights[i];
                if (roll <= 0f) { grade = i; break; }
            }
            if (gradeBonus > 0f && Rng.Chance(gradeBonus)) grade = Math.Min(3, grade + 1);
            return new RelicInstance { id = chosen.id, grade = grade };
        }

        public List<Card> BuildKurniaChoices()
        {
            var cards = new List<Card>();
            var fus = FusionCandidate();
            if (fus.HasValue) cards.Add(new Card { kind = "fusion", aId = fus.Value.Item1.id, bId = fus.Value.Item2.id, fusionElement = fus.Value.Item3 });
            var notOwned = new List<string>();
            if (Db.weapons != null)
                foreach (var wd in Db.weapons)
                    if (!Weapons.Exists(w => w.id == wd.id)) notOwned.Add(wd.id);
            if (notOwned.Count > 0) cards.Add(new Card { kind = "weaponNew", weapon = Rng.Pick(notOwned) });
            var upgradable = Weapons.FindAll(w => w.level < 8);
            if (upgradable.Count > 0) cards.Add(new Card { kind = "weaponUp", weapon = Rng.Pick(upgradable).id });
            cards.Add(new Card { kind = "kurniaCharge" });
            cards.Sort((a, b) => Rng.Next().CompareTo(Rng.Next()));
            if (cards.Count > 3) cards.RemoveRange(3, cards.Count - 3);
            return cards;
        }

        public void OpenKurnia()
        {
            PendingKurnia = BuildKurniaChoices();
            State = SimState.Kurnia;
            Log.Add("kurnia");
        }

        public void OpenRelicSheet(Drop drop = null)
        {
            bool isBossChest = drop != null && drop.bossChest;
            float kurniaChance = isBossChest ? 0.5f : drop != null && drop.kind == "chest" ? 0.2f : 0f;
            if (Rng.Chance(kurniaChance))
            {
                OpenKurnia();
                return;
            }
            float bonus = HasRelic("eliteSense") ? 0.35f : 0f;
            PendingRelics.Clear();
            for (int i = 0; i < 3; i++)
            {
                var r = RollRelic(bonus);
                if (r != null) PendingRelics.Add(r);
            }
            if (PendingRelics.Count == 0) { RunCoins += 30; State = SimState.Running; return; }
            State = SimState.Chest;
        }

        public bool ChooseRelic(int index)
        {
            if (index < 0 || index >= PendingRelics.Count) return false;
            var relic = PendingRelics[index];
            if (Relics.Count >= 2) RunCoins += 50;
            else Relics.Add(relic);
            PendingRelics.Clear();
            State = SimState.Running;
            return true;
        }

        public bool RerollRelics()
        {
            if (RunCoins < 20) return false;
            RunCoins -= 20;
            PendingRelics.Clear();
            for (int i = 0; i < 3; i++)
            {
                var r = RollRelic();
                if (r != null) PendingRelics.Add(r);
            }
            return PendingRelics.Count > 0;
        }

        public bool BuyMerchant(string itemId)
        {
            int price = MerchantPrice(itemId);
            if (price < 0 || RunCoins < price) return false;
            RunCoins -= price;
            var stats = PlayerStats();
            if (itemId == "healFull") PlayerHp = stats.maxHp;
            else if (itemId == "magnetAll") foreach (var g in Gems) { g.x = PlayerX + Rng.Range(-30f, 30f); g.y = PlayerY + Rng.Range(-30f, 30f); }
            else if (itemId == "bombClear") foreach (var e in new List<Enemy>(Enemies)) DamageEnemy(e, 200f, ElementId.Light, stats, true);
            else if (itemId == "relicRandom")
            {
                var relic = RollRelic(0.3f);
                if (relic != null && Relics.Count < 2) Relics.Add(relic);
                else RunCoins += 60;
            }
            return true;
        }

        public static int MerchantPrice(string itemId)
        {
            switch (itemId)
            {
                case "healFull": return 40;
                case "magnetAll": return 35;
                case "bombClear": return 60;
                case "relicRandom": return 120;
                default: return -1;
            }
        }

        public bool ContinueInfinite()
        {
            if (!Won) return false;
            Infinite = true;
            Won = false;
            State = SimState.Running;
            return true;
        }

        public void Pause()
        {
            if (State == SimState.Running) State = SimState.Paused;
        }

        public void Resume()
        {
            if (State == SimState.Paused) State = SimState.Running;
        }

        public SimResult Results()
        {
            float trialMul = Trial.rewardMul > 0 ? Trial.rewardMul : 1f;
            int clearBonus = BossDefeated ? 50 : 0;
            int elites = elitesSpawned.Count;
            return new SimResult
            {
                won = Won,
                lost = Lost,
                timeSurvived = (int)Time,
                kills = Kills,
                level = Level,
                coins = (int)Math.Round((RunCoins + Kills / 5 + clearBonus) * trialMul * (HasRelic("greedSigil") ? 1f + 0.15f * RelicMul("greedSigil") : 1f)),
                researchPoints = (int)Math.Round((Level / 2 + elites + clearBonus / 5f) * trialMul),
                classPoints = BossDefeated ? 3 : (Time >= BalanceFactory.ClassPointAt ? 1 : 0),
                seed = Seed,
                character = Character.id,
                area = Area.id,
                trial = Trial.id,
                journal = new List<string>(Journal),
                bookSeen = new List<string>(BookSeen),
            };
        }
    }
}
