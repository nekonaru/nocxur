using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Nocxur.Core;
using Nocxur.Data;
using Nocxur.Save;
using Nocxur.Sim;
using Nocxur.UI;

namespace Nocxur.Presentation
{
    [Serializable]
    public class RestoreWeapon { public string id; public int level; public bool evolved; }

    [Serializable]
    public class RestoreRelic { public string id; public int grade; }

    [Serializable]
    public class RestoreSnapshot
    {
        public int version = 1;
        public string character, area, trial;
        public int seed;
        public float time;
        public int level, xp, kills, runCoins, mana;
        public float hp, x, y;
        public RestoreWeapon[] weapons;
        public string[] passiveIds;
        public int[] passiveLevels;
        public RestoreRelic[] relics;
        public string[] elitesSpawned;
        public bool bossSpawned;
        public bool bossDefeated;
        public bool finalWaveSpawned;
    }

    // Arena scene controller: owns the sim, syncs pooled sprite views to it,
    // drives HUD and card overlays, writes restore points, and applies results.
    public sealed class ArenaController : MonoBehaviour
    {
        private const float Scale = 50f;

        private GameDatabase db;
        private SaveData save;
        private GameSim sim;
        private SpriteFactory.SpriteSet sprites;
        private InputAdapter input = new InputAdapter();
        private SoundBank sound;
        private LineRenderer[] chainLines;
        private LineRenderer telegraphLine;
        private GameObject[] boomRings;
        private SpriteRenderer[] boomRingSrs;
        private Camera cam;
        private SpriteRenderer playerView;
        private GameObject groundQuad;
        private Material groundMat;
        private Transform viewRoot;
        private readonly Dictionary<int, GameObject> enemyViews = new Dictionary<int, GameObject>();
        private readonly Dictionary<int, GameObject> hpBarBgViews = new Dictionary<int, GameObject>();
        private readonly Dictionary<int, GameObject> hpBarFgViews = new Dictionary<int, GameObject>();
        private readonly Dictionary<int, SpriteRenderer> enemySrs = new Dictionary<int, SpriteRenderer>();
        private readonly Dictionary<int, SpriteRenderer> shadowSrs = new Dictionary<int, SpriteRenderer>();
        private readonly Dictionary<int, SpriteRenderer> projectileSrs = new Dictionary<int, SpriteRenderer>();
        private readonly Dictionary<int, SpriteRenderer> bulletSrs = new Dictionary<int, SpriteRenderer>();
        private readonly Dictionary<int, SpriteRenderer> gemSrs = new Dictionary<int, SpriteRenderer>();
        private readonly Dictionary<int, SpriteRenderer> manaSrs = new Dictionary<int, SpriteRenderer>();
        private readonly Dictionary<int, SpriteRenderer> dropSrs = new Dictionary<int, SpriteRenderer>();
        private readonly Dictionary<int, SpriteRenderer> mineSrs = new Dictionary<int, SpriteRenderer>();
        private readonly Dictionary<int, SpriteRenderer> hazardSrs = new Dictionary<int, SpriteRenderer>();
        private readonly Dictionary<int, SpriteRenderer> orbSrs = new Dictionary<int, SpriteRenderer>();
        private readonly Dictionary<int, GameObject> shadowViews = new Dictionary<int, GameObject>();
        private readonly Dictionary<int, GameObject> projectileViews = new Dictionary<int, GameObject>();
        private readonly Dictionary<int, GameObject> bulletViews = new Dictionary<int, GameObject>();
        private readonly Dictionary<int, GameObject> gemViews = new Dictionary<int, GameObject>();
        private readonly Dictionary<int, GameObject> manaViews = new Dictionary<int, GameObject>();
        private readonly Dictionary<int, GameObject> dropViews = new Dictionary<int, GameObject>();
        private readonly Dictionary<int, GameObject> mineViews = new Dictionary<int, GameObject>();
        private readonly Dictionary<int, GameObject> hazardViews = new Dictionary<int, GameObject>();
        private readonly Dictionary<int, GameObject> orbViews = new Dictionary<int, GameObject>();
        private readonly List<GameObject> pool = new List<GameObject>();
        private Sprite quadSprite;
        private Sprite circleSprite;

        private Text hpText, levelText, timerText, killText, coinText, manaText;
        private Image hpBar, xpBar, manaBar, bossBar;
        private GameObject bossBarRoot;
        private Text bossLabel;
        private Text bossBanner;
        private float bossBannerTime;
        private bool ultWasReady;
        private Transform weaponIconsRoot;
        private Text weaponText;
        private Button dashButton, ultButton, pauseButton;
        private GameObject cardsRoot;
        private GameObject pauseRoot;
        private GameObject resultRoot;
        private GameObject merchantRoot;
        private float accumulator;
        private int lastLogIndex;
        private float hitStopUntil;
        private float lastHp;
        private int snapshotMinute = -1;
        private bool resultApplied;
        private SimResult appliedBase;
        public GameSim SimForTests => sim;
        private bool merchantOpen;
        private Image fadeImage;
        private float fadeAlpha = 1f;
        private Image hurtVignette;
        private float hurtFlash;
        private float shakeMag;
        private int lastSeenTextId;
        private float lastHitSoundAt = -1f;
        private float lastBeatAt = -1f;
        private bool dashWasReady = true;
        private float lastHpView = 100f;
        private int lastCoinsView;
        private sealed class ParticleView { public GameObject go; public SpriteRenderer sr; public Vector2 vel; public float life; public float maxLife; public bool ring; public float baseScale; public float grav = 1f; public float alphaMul = 1f; }
        private readonly List<ParticleView> particles = new List<ParticleView>();
        private sealed class PrevEnemy { public float x; public float y; public string type; public bool elite; }
        private readonly Dictionary<int, PrevEnemy> prevEnemyPos = new Dictionary<int, PrevEnemy>();
        private readonly HashSet<int> scratchSeen = new HashSet<int>();
        private readonly List<int> scratchStale = new List<int>();
        private readonly HashSet<int> scratchCurrent = new HashSet<int>();
        private readonly List<int> scratchGone = new List<int>();
        private readonly HashSet<int> castSeen = new HashSet<int>();
        private readonly HashSet<int> scratchCast = new HashSet<int>();
        private readonly HashSet<object> fxSeen = new HashSet<object>();
        private float lastShootSoundAt = -10f;
        private float ambientAt;
        private float orbTrailAt;
        private float stepAt;
        private float ghostAt;
        private readonly Dictionary<int, Vector2> gemPrev = new Dictionary<int, Vector2>();
        private readonly List<GameObject> weaponOrbViews = new List<GameObject>();
        private readonly List<SpriteRenderer> weaponOrbSrs = new List<SpriteRenderer>();
        private readonly Dictionary<int, float> viewSeenAt = new Dictionary<int, float>();
        private readonly Dictionary<int, float> lastSparkAt = new Dictionary<int, float>();
        private int lastLevelView = 1;
        private SimState prevViewState = SimState.Running;
        private readonly List<Text> damageTexts = new List<Text>();
        private AudioSource musicSourceA;
        private AudioSource musicSourceB;
        private AudioClip musicClip;
        private object shownChoicesRef;
        private object shownRelicsRef;

        private static string T(string key) => Localization.T(key);
        private static Vector3 ToWorld(float x, float y) => new Vector3(x / Scale, y / Scale, 0f);

        private void Start()
        {
            db = Resources.Load<GameDatabase>("GameDatabase");
            if (db == null) db = BalanceFactory.CreateDatabase();
            save = SaveSystem.Load();
            Localization.CurrentLang = save.settings.lang;
            Application.targetFrameRate = save.settings.fpsCap > 0 ? save.settings.fpsCap : 60;
            QualitySettings.vSyncCount = 0;
            sprites = SpriteFactory.BuildAll();
            sound = new SoundBank(gameObject);
            sound.Volume = save.settings.sfxVol;
            chainLines = new LineRenderer[4];
            var teleGo = new GameObject("Telegraph");
            teleGo.transform.SetParent(transform, false);
            telegraphLine = teleGo.AddComponent<LineRenderer>();
            telegraphLine.positionCount = 0;
            telegraphLine.widthMultiplier = 0.06f;
            telegraphLine.material = new Material(Shader.Find("Sprites/Default"));
            telegraphLine.material.color = new Color(1f, 0.35f, 0.24f, 0.8f);
            telegraphLine.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            for (int ci = 0; ci < chainLines.Length; ci++)
            {
                var chainGo = new GameObject("ChainFx");
                chainGo.transform.SetParent(transform, false);
                var lr = chainGo.AddComponent<LineRenderer>();
                lr.positionCount = 0;
                lr.widthMultiplier = 0.05f;
                lr.material = new Material(Shader.Find("Sprites/Default"));
                lr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                chainLines[ci] = lr;
            }
            boomRings = new GameObject[8];
            boomRingSrs = new SpriteRenderer[8];
            for (int bi = 0; bi < boomRings.Length; bi++)
            {
                var boomGo = new GameObject("BoomFx");
                boomGo.transform.SetParent(transform, false);
                var bsr = boomGo.AddComponent<SpriteRenderer>();
                bsr.sprite = SpriteFactory.RingSprite();
                bsr.sortingOrder = 12;
                boomGo.SetActive(false);
                boomRings[bi] = boomGo;
                boomRingSrs[bi] = bsr;
            }
            sound.Enabled = save.settings.sound;
            input.StickSize = save.settings.joystickSize;
            input.DashAllowed = save.settings.dashEnabled;

            UnityEngine.InputSystem.EnhancedTouch.EnhancedTouchSupport.Enable();
            cam = Camera.main;
            if (cam == null)
            {
                var camGo = new GameObject("Main Camera") { tag = "MainCamera" };
                cam = camGo.AddComponent<Camera>();
                camGo.AddComponent<AudioListener>();
            }
            cam.orthographic = true;
            cam.orthographicSize = 5.4f;
            cam.backgroundColor = UiFactory.Midnight;

            viewRoot = new GameObject("Views").transform;
            quadSprite = SpriteFactory.Make(new[] { "WWWW", "WWWW", "WWWW", "WWWW" }, new Dictionary<char, string> { ['W'] = "#ffffff" });
            circleSprite = MakeCircleSprite();

            BuildGround();
            BuildVignette();
            BuildFog();
            BuildPlayer();
            BuildHud();
            UiFactory.ApplyTextScale(save.settings.textScale);

            RestoreSnapshot restore = null;
            if (SessionConfig.ResumeFromRestore && !string.IsNullOrEmpty(SessionConfig.RestoreJson))
            {
                try { restore = JsonUtility.FromJson<RestoreSnapshot>(SessionConfig.RestoreJson); } catch { restore = null; }
            }
            sim = NewSim(restore);
            BuildMusic();
            input.DashAllowed = save.settings.dashEnabled;
            lastHp = sim.PlayerHp;
        }

        private void InputAdapterExt() { }

        private GameSim NewSim(RestoreSnapshot restore)
        {
            string charId = restore != null ? restore.character : SessionConfig.CharacterId;
            string areaId = restore != null ? restore.area : SessionConfig.AreaId;
            string trialId = restore != null ? restore.trial : SessionConfig.TrialId;
            int seed = restore != null ? restore.seed : (int)(DateTime.Now.Ticks % 100000000);
            int pathTier = save.classPaths.TryGetValue(charId, out int pt) ? pt : 0;
            if (restore == null && SessionConfig.DailyNight) seed = BalanceFactory.DailySeed();
            var s = new GameSim(db, charId, areaId, trialId, seed == 0 ? 1 : seed, new HashSet<string>(save.bookmarksFusion), pathTier);
            s.ApplyResearchEffects(ResearchEffects());
            int path = save.classPaths.TryGetValue(charId, out int p) ? p : 0;
            if (path > 0)
            {
                var st = s.PlayerStats();
                s.PlayerHp = st.maxHp + path * 5;
            }
            if (restore != null)
            {
                s.Time = restore.time;
                s.Level = Math.Max(1, restore.level);
                s.Xp = restore.xp;
                s.XpNext = StatRules.XpForLevel(s.Level);
                s.Kills = restore.kills;
                s.RunCoins = restore.runCoins;
                s.Mana = restore.mana;
                s.PlayerX = restore.x;
                s.PlayerY = restore.y;
                s.PlayerHp = Math.Min(s.PlayerStats().maxHp, restore.hp > 0 ? restore.hp : s.PlayerHp);
                if (restore.weapons != null && restore.weapons.Length > 0)
                {
                    s.Weapons.Clear();
                    foreach (var wd in restore.weapons)
                        if (db.Weapon(wd.id) != null)
                            s.Weapons.Add(new OwnedWeapon { id = wd.id, level = wd.level, evolved = wd.evolved, timer = 0.3f });
                    if (s.Weapons.Count == 0) s.Weapons.Add(new OwnedWeapon { id = s.Character.weaponId, level = 1, timer = 0.3f });
                }
                s.Passives.Clear();
                if (restore.passiveIds != null && restore.passiveLevels != null)
                {
                    for (int i = 0; i < Math.Min(restore.passiveIds.Length, restore.passiveLevels.Length); i++)
                        s.Passives[restore.passiveIds[i]] = restore.passiveLevels[i];
                }
                s.Relics.Clear();
                if (restore.relics != null)
                    foreach (var r in restore.relics) s.Relics.Add(new RelicInstance { id = r.id, grade = r.grade });
                // Enemies are not saved: a boss that spawned but was not defeated must
                // be able to spawn again, or the restored run can never be won.
                s.BossDefeated = restore.bossDefeated;
                s.FinalWaveSpawned = restore.finalWaveSpawned;
                s.BossSpawned = restore.bossSpawned && restore.bossDefeated;
                if (restore.elitesSpawned != null)
                    foreach (string eliteId in restore.elitesSpawned) s.elitesSpawned.Add(eliteId);
            }
            if (restore == null && !save.tutorialDone) s.invuln = 10f;
            return s;
        }

        private Dictionary<string, float> ResearchEffects()
        {
            var effects = new Dictionary<string, float>();
            if (db.researchNodes == null) return effects;
            foreach (var node in db.researchNodes)
            {
                int tier = save.researchOwned.TryGetValue(node.id, out int tt) ? tt : 0;
                if (tier <= 0) continue;
                effects[node.stat] = (effects.TryGetValue(node.stat, out float cur) ? cur : 0f) + node.perTier * tier;
            }
            return effects;
        }

        private void BuildMusic()
        {
            if (!save.settings.sound || !save.settings.music) return;
            musicClip = MakePadClip();
            musicSourceA = gameObject.AddComponent<AudioSource>();
            musicSourceA.clip = musicClip;
            musicSourceA.loop = true;
            musicSourceA.volume = 0.10f * save.settings.musicVol;
            musicSourceA.Play();
            musicSourceB = gameObject.AddComponent<AudioSource>();
            musicSourceB.clip = musicClip;
            musicSourceB.loop = true;
            musicSourceB.volume = 0f;
            musicSourceB.pitch = 1.5f;
            musicSourceB.Play();
        }

        private AudioClip MakePadClip()
        {
            int rate = 22050;
            int seconds = 8;
            int samples = rate * seconds;
            var clip = AudioClip.Create("nocxur_pad", samples, 1, rate, false);
            var data = new float[samples];
            var chords = new[]
            {
                new[] { 220.0f, 261.6f, 329.6f },
                new[] { 174.6f, 220.0f, 261.6f },
                new[] { 196.0f, 261.6f, 329.6f },
                new[] { 196.0f, 246.9f, 293.7f },
            };
            for (int i = 0; i < samples; i++)
            {
                float t = i / (float)samples;
                int chordIndex = Mathf.Min(3, (int)(t * 4f));
                float localT = t * 4f - chordIndex;
                float env = Mathf.Sin(localT * Mathf.PI);
                float v = 0f;
                foreach (float f in chords[chordIndex]) v += Mathf.Sin(2f * Mathf.PI * f * (i / (float)rate));
                data[i] = (v / 3f) * env * 0.5f;
            }
            clip.SetData(data, 0);
            return clip;
        }

        private Sprite MakeRadialSprite(Color center)
        {
            int size = 64;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear };
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = (x - size / 2f) / (size / 2f);
                    float dy = (y - size / 2f) / (size / 2f);
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    float a = Mathf.Clamp01(1f - d);
                    tex.SetPixel(x, y, new Color(center.r, center.g, center.b, a * center.a));
                }
            }
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 16f);
        }

        private GameObject vignetteQuad;

        private void BuildVignette()
        {
            vignetteQuad = new GameObject("Vignette");
            var sr = vignetteQuad.AddComponent<SpriteRenderer>();
            var tex = new Texture2D(128, 128, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear };
            for (int y = 0; y < 128; y++)
            {
                for (int x = 0; x < 128; x++)
                {
                    float dx = (x - 64f) / 64f;
                    float dy = (y - 64f) / 64f;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    float a = Mathf.Clamp01((d - 0.55f) / 0.45f) * 0.55f;
                    tex.SetPixel(x, y, new Color(0.02f, 0.01f, 0.06f, a));
                }
            }
            tex.Apply();
            sr.sprite = Sprite.Create(tex, new Rect(0, 0, 128, 128), new Vector2(0.5f, 0.5f), 16f);
            sr.sortingOrder = 15;
            vignetteQuad.transform.localScale = new Vector3(26f, 13f, 1f);
        }

        private GameObject fogQuad;

        private void BuildFog()
        {
            fogQuad = new GameObject("Fog");
            var sr = fogQuad.AddComponent<SpriteRenderer>();
            var tex = new Texture2D(128, 128, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear };
            for (int y = 0; y < 128; y++)
            {
                for (int x = 0; x < 128; x++)
                {
                    float dx = (x - 64f) / 64f;
                    float dy = (y - 64f) / 64f;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    float a = Mathf.Clamp01(1f - d) * 0.3f;
                    tex.SetPixel(x, y, new Color(0.72f, 0.78f, 0.85f, a));
                }
            }
            tex.Apply();
            sr.sprite = Sprite.Create(tex, new Rect(0, 0, 128, 128), new Vector2(0.5f, 0.5f), 16f);
            sr.sortingOrder = 14;
            fogQuad.transform.localScale = new Vector3(30f, 15f, 1f);
            fogQuad.SetActive(false);
        }

        private void BuildGround()
        {
            // Large ground quad snapped to the tile grid so the pattern scrolls
            // forever. Prefers the CC0 floor tile for the selected area and
            // falls back to a generated two-tone texture.
            bool ruin = SessionConfig.AreaId == "reruntuhanKristal";
            // Procedural ground patch: per-pixel soil noise, speckles, grass
            // strokes, and pebbles. The CC0 floor tiles are mostly solid
            // colours, so compositing them reads as flat squares at play zoom.
            var tex = new Texture2D(256, 256, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Repeat };
            var rng = new Nocxur.Core.Rng(12345);
            Color baseColor = ruin ? new Color(0.23f, 0.2f, 0.29f) : SessionConfig.AreaId == "danauCermin" ? new Color(0.15f, 0.22f, 0.24f) : SessionConfig.AreaId == "kawahBara" ? new Color(0.16f, 0.10f, 0.10f) : new Color(0.27f, 0.19f, 0.13f);
            // Tileable value noise: a wrapped 32x32 lattice sampled bilinearly,
            // so the repeated texture has no visible seams at the edges.
            var lattice = new float[32, 32];
            for (int ly = 0; ly < 32; ly++)
                for (int lx = 0; lx < 32; lx++)
                    lattice[lx, ly] = rng.Next();
            float LatticeAt(int gx, int gy)
            {
                int x0 = ((gx % 32) + 32) % 32;
                int y0 = ((gy % 32) + 32) % 32;
                return lattice[x0, y0];
            }
            void Plot(int x, int y, Color c)
            {
                int wx = ((x % 256) + 256) % 256;
                int wy = ((y % 256) + 256) % 256;
                tex.SetPixel(wx, wy, c);
            }
            for (int y = 0; y < 256; y++)
            {
                for (int x = 0; x < 256; x++)
                {
                    float gx = x / 8f;
                    float gy = y / 8f;
                    int x0 = Mathf.FloorToInt(gx);
                    int y0 = Mathf.FloorToInt(gy);
                    float fx = gx - x0;
                    float fy = gy - y0;
                    float v00 = LatticeAt(x0, y0);
                    float v10 = LatticeAt(x0 + 1, y0);
                    float v01 = LatticeAt(x0, y0 + 1);
                    float v11 = LatticeAt(x0 + 1, y0 + 1);
                    float top = v00 + (v10 - v00) * fx;
                    float bottom = v01 + (v11 - v01) * fx;
                    float blotch = top + (bottom - top) * fy;
                    float fine = 0.98f + rng.Next() * 0.04f;
                    float shade = (0.88f + blotch * 0.24f) * fine;
                    tex.SetPixel(x, y, new Color(baseColor.r * shade, baseColor.g * shade, baseColor.b * shade, 1f));
                }
            }
            for (int i = 0; i < 1300; i++)
            {
                int x = rng.Range(0, 256);
                int y = rng.Range(0, 256);
                Color c = tex.GetPixel(x, y);
                float speck = rng.Next();
                Color target = speck < 0.5f ? Color.black : new Color(0.75f, 0.7f, 0.58f);
                Plot(x, y, Color.Lerp(c, target, 0.35f));
                if (rng.Chance(0.3f)) Plot(x + 1, y, Color.Lerp(c, target, 0.25f));
            }
            if (!ruin && SessionConfig.AreaId != "kawahBara")
            {
                for (int i = 0; i < 60; i++)
                {
                    int x = rng.Range(1, 254);
                    int y = rng.Range(1, 254);
                    Color grass = new Color(0.16f, 0.32f, 0.16f);
                    Plot(x, y, grass);
                    Plot(x, y + 1, grass);
                    Plot(x + 1, y, grass);
                }
            }
            for (int i = 0; i < 32; i++)
            {
                int x = rng.Range(1, 254);
                int y = rng.Range(1, 254);
                Color pebble = new Color(0.45f, 0.44f, 0.48f);
                Plot(x, y, pebble);
                Plot(x + 1, y, pebble);
            }
            tex.Apply();
            float repeat = 4f;
            groundQuad = new GameObject("Ground");
            var sr = groundQuad.AddComponent<SpriteRenderer>();
            var spr = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), 16f);
            sr.sprite = spr;
            var mat = new Material(Shader.Find("Sprites/Default")) { mainTexture = tex };
            mat.color = new Color(0.88f, 0.86f, 1f);
            mat.SetTextureScale("_MainTex", new Vector2(repeat, repeat));
            sr.material = mat;
            groundMat = mat;
            sr.sortingOrder = -10;
            // Sprite is 256px at 16 PPU (16 world units). Scale 2.5 makes the
            // quad 40 units wide. Repeat 4 puts one texture repeat over 10
            // units, so a texture pixel lands near 2 screen pixels and the
            // point-filtered grain stays crisp instead of minifying away.
            groundQuad.transform.localScale = new Vector3(2.5f, 2.5f, 1f);
        }

        private Color simGroundA()
        {
            var area = db.Area(SessionConfig.AreaId) ?? db.Area("hutanSenja");
            return area != null ? area.groundA : new Color(0.086f, 0.125f, 0.18f);
        }

        private Color simGroundB()
        {
            var area = db.Area(SessionConfig.AreaId) ?? db.Area("hutanSenja");
            return area != null ? area.groundB : new Color(0.063f, 0.094f, 0.141f);
        }

        private Sprite MakeCircleSprite()
        {
            string[] rows =
            {
                ".WWWW.",
                "WWWWWW",
                "WWWWWW",
                "WWWWWW",
                "WWWWWW",
                ".WWWW.",
            };
            return SpriteFactory.Make(rows, new Dictionary<char, string> { ['W'] = "#ffffff" });
        }

        private void BuildPlayer()
        {
            var go = new GameObject("Player");
            playerView = go.AddComponent<SpriteRenderer>();
            playerView.sprite = SpriteFactory.ForCharacter(sprites, SessionConfig.CharacterId);
            playerView.sortingOrder = 10;
            float ps = sprites.cc0Loaded ? 1.35f : 1.15f;
            go.transform.localScale = new Vector3(ps, ps, 1f);
            var lightGo = new GameObject("LanternGlow");
            lightGo.transform.SetParent(go.transform, false);
            var ls = lightGo.AddComponent<SpriteRenderer>();
            ls.sprite = MakeRadialSprite(new Color(1f, 0.84f, 0.33f, 0.3f));
            ls.color = Color.white;
            ls.sortingOrder = 9;
            lightGo.transform.localScale = new Vector3(2.8f, 2.8f, 1f);
            var shadowGo = new GameObject("BlobShadow");
            shadowGo.transform.SetParent(go.transform, false);
            var shadowSr = shadowGo.AddComponent<SpriteRenderer>();
            shadowSr.sprite = circleSprite;
            shadowSr.color = new Color(0f, 0f, 0f, 0.35f);
            shadowSr.sortingOrder = 1;
            shadowGo.transform.localScale = new Vector3(0.9f, 0.38f, 1f);
            shadowGo.transform.localPosition = new Vector3(0f, -0.48f, 0f);
        }

        private void BuildHud()
        {
            var canvas = UiFactory.MakeCanvas();
            var root = canvas.transform;

            var xpPanel = UiFactory.Panel(root, "XpBar", new Color(0f, 0f, 0f, 0.55f), new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -26f), new Vector2(0f, 0f));
            xpBar = MakeBar(xpPanel.transform, new Color(0.3f, 0.7f, 1f));
            levelText = UiFactory.MakeText(xpPanel.transform, "", 20, Color.white, TextAnchor.MiddleLeft);
            levelText.rectTransform.offsetMin = new Vector2(10f, 0f);
            levelText.rectTransform.offsetMax = new Vector2(-10f, 0f);

            var left = UiFactory.Panel(root, "HudLeft", Color.clear, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(12f, -150f), new Vector2(420f, -26f));
            var hpPanel = UiFactory.Panel(left.transform, "HpPanel", new Color(0f, 0f, 0f, 0.6f), new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -30f), new Vector2(0f, 0f));
            hpBar = MakeBar(hpPanel.transform, new Color(0.85f, 0.25f, 0.35f));
            hpText = UiFactory.MakeText(hpPanel.transform, "", 26, Color.white);
            var manaPanel = UiFactory.Panel(left.transform, "ManaPanel", new Color(0f, 0f, 0f, 0.6f), new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -52f), new Vector2(0f, -38f));
            manaBar = MakeBar(manaPanel.transform, UiFactory.Cyan);
            manaText = UiFactory.MakeText(left.transform, "", 20, UiFactory.Cyan, TextAnchor.MiddleLeft);
            manaText.rectTransform.anchorMin = new Vector2(0f, 1f);
            manaText.rectTransform.anchorMax = new Vector2(1f, 1f);
            manaText.rectTransform.offsetMin = new Vector2(0f, -82f);
            manaText.rectTransform.offsetMax = new Vector2(0f, -56f);
            var weaponsPanel = UiFactory.Panel(left.transform, "Weapons", Color.clear, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -160f), new Vector2(0f, -88f));
            weaponIconsRoot = weaponsPanel.transform;
            weaponText = UiFactory.MakeText(weaponsPanel.transform, "", 22, UiFactory.Cyan, TextAnchor.MiddleLeft);
            weaponText.rectTransform.anchorMin = new Vector2(0f, 0f);
            weaponText.rectTransform.anchorMax = new Vector2(1f, 0.42f);
            weaponText.rectTransform.offsetMin = Vector2.zero;
            weaponText.rectTransform.offsetMax = Vector2.zero;
            var bossPanel = UiFactory.Panel(root, "BossBar", new Color(0f, 0f, 0f, 0.6f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(-320f, -92f), new Vector2(320f, -40f));
            bossBar = MakeBar(bossPanel.transform, new Color(0.85f, 0.25f, 0.35f));
            foreach (float fx in new[] { 0.6f, 0.3f })
            {
                var tickGo = new GameObject("PhaseTick");
                tickGo.transform.SetParent(bossPanel.transform, false);
                var tickImg = tickGo.AddComponent<Image>();
                tickImg.color = new Color(1f, 1f, 1f, 0.85f);
                tickImg.raycastTarget = false;
                UiFactory.SetRect(tickImg.rectTransform, new Vector2(fx, 0f), new Vector2(fx, 1f), new Vector2(-1f, 0f), new Vector2(1f, 0f));
            }
            bossLabel = UiFactory.MakeText(bossPanel.transform, "BOSS", 20, UiFactory.Gold);
            bossLabel.rectTransform.anchorMin = new Vector2(0.5f, 1f);
            bossLabel.rectTransform.anchorMax = new Vector2(0.5f, 1f);
            bossLabel.rectTransform.pivot = new Vector2(0.5f, 1f);
            bossLabel.rectTransform.anchoredPosition = new Vector2(0f, 0f);
            bossLabel.rectTransform.sizeDelta = new Vector2(200f, 26f);
            bossBanner = UiFactory.MakeText(root, "", 44, UiFactory.Gold);
            bossBanner.rectTransform.anchorMin = new Vector2(0.5f, 1f);
            bossBanner.rectTransform.anchorMax = new Vector2(0.5f, 1f);
            bossBanner.rectTransform.pivot = new Vector2(0.5f, 1f);
            bossBanner.rectTransform.anchoredPosition = new Vector2(0f, -110f);
            bossBanner.rectTransform.sizeDelta = new Vector2(700f, 90f);
            bossBanner.gameObject.SetActive(false);
            bossPanel.SetActive(false);
            bossBarRoot = bossPanel;

            var right = UiFactory.Panel(root, "HudRight", Color.clear, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-340f, -170f), new Vector2(-12f, -34f));
            timerText = UiFactory.MakeText(right.transform, "10:00", 34, Color.white, TextAnchor.MiddleRight);
            timerText.rectTransform.anchorMin = new Vector2(0f, 1f);
            timerText.rectTransform.anchorMax = new Vector2(1f, 1f);
            timerText.rectTransform.offsetMin = new Vector2(0f, -40f);
            timerText.rectTransform.offsetMax = new Vector2(0f, 0f);
            killText = UiFactory.MakeText(right.transform, "", 24, Color.white, TextAnchor.MiddleRight);
            killText.rectTransform.anchorMin = new Vector2(0f, 1f);
            killText.rectTransform.anchorMax = new Vector2(1f, 1f);
            killText.rectTransform.offsetMin = new Vector2(0f, -76f);
            killText.rectTransform.offsetMax = new Vector2(0f, -42f);
            coinText = UiFactory.MakeText(right.transform, "", 24, UiFactory.Gold, TextAnchor.MiddleRight);
            coinText.rectTransform.anchorMin = new Vector2(0f, 1f);
            coinText.rectTransform.anchorMax = new Vector2(1f, 1f);
            coinText.rectTransform.offsetMin = new Vector2(0f, -112f);
            coinText.rectTransform.offsetMax = new Vector2(-134f, -78f);
            var coinIconGo = new GameObject("CoinIcon");
            coinIconGo.transform.SetParent(right.transform, false);
            var coinIconImg = coinIconGo.AddComponent<Image>();
            coinIconImg.sprite = SpriteFactory.MenuIcon(sprites, "coin");
            coinIconImg.raycastTarget = false;
            coinIconImg.rectTransform.anchorMin = new Vector2(1f, 1f);
            coinIconImg.rectTransform.anchorMax = new Vector2(1f, 1f);
            coinIconImg.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            coinIconImg.rectTransform.anchoredPosition = new Vector2(-150f, -95f);
            coinIconImg.rectTransform.sizeDelta = new Vector2(26f, 26f);
            var skullIconGo = new GameObject("SkullIcon");
            skullIconGo.transform.SetParent(right.transform, false);
            var skullIconImg = skullIconGo.AddComponent<Image>();
            skullIconImg.sprite = SpriteFactory.MenuIcon(sprites, "skull");
            skullIconImg.raycastTarget = false;
            skullIconImg.rectTransform.anchorMin = new Vector2(1f, 1f);
            skullIconImg.rectTransform.anchorMax = new Vector2(1f, 1f);
            skullIconImg.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            skullIconImg.rectTransform.anchoredPosition = new Vector2(-150f, -59f);
            skullIconImg.rectTransform.sizeDelta = new Vector2(26f, 26f);
            fpsText = UiFactory.MakeText(right.transform, "", 18, new Color(0.55f, 0.62f, 0.78f), TextAnchor.MiddleRight);
            fpsText.rectTransform.anchorMin = new Vector2(1f, 1f);
            fpsText.rectTransform.anchorMax = new Vector2(1f, 1f);
            fpsText.rectTransform.offsetMin = new Vector2(-200f, -136f);
            fpsText.rectTransform.offsetMax = new Vector2(-134f, -112f);
            pauseButton = UiFactory.MakeButton(topRightButtonHost(right.transform), T("pause"), TogglePause, 52f);
            pauseButton.GetComponent<LayoutElement>().preferredWidth = 110f;
            // MakeButton sizes come from layout groups. Outside one, the rect
            // defaults to zero width and the label wraps per character.
            var pauseRt = pauseButton.GetComponent<RectTransform>();
            pauseRt.anchorMin = Vector2.zero;
            pauseRt.anchorMax = Vector2.one;
            pauseRt.offsetMin = Vector2.zero;
            pauseRt.offsetMax = Vector2.zero;

            var touchRoot = UiFactory.Panel(root, "TouchBtns", Color.clear, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-190f, 90f), new Vector2(-16f, 260f));
            var touchLayout = touchRoot.AddComponent<VerticalLayoutGroup>();
            touchLayout.spacing = 14f;
            touchLayout.childAlignment = TextAnchor.LowerCenter;
            ultButton = UiFactory.MakeButton(touchRoot.transform, T("ultimate"), () => { if (sim != null && sim.Mana >= 100f) sim.ReleaseUltimate(); }, 92f);
            MakeRound(ultButton);
            dashButton = UiFactory.MakeButton(touchRoot.transform, T("dash"), () => { }, 92f);
            MakeRound(dashButton);
            dashButton.onClick.RemoveAllListeners();
            AddHoldButton(dashButton, down: () => input.TouchDashHeld = true, up: () => input.TouchDashHeld = false);
            if (save.settings.dashEnabled == false) touchRoot.SetActive(false);

            cardsRoot = MakeOverlay(root, "Cards");
            pauseRoot = MakeOverlay(root, "Pause");
            resultRoot = MakeOverlay(root, "Result");
            merchantRoot = MakeOverlay(root, "Merchant");
            hurtVignette = MakeRadialVignette(root, new Color(0.72f, 0.08f, 0.08f));
            var fadeGo = new GameObject("Fade");
            fadeGo.transform.SetParent(root, false);
            fadeImage = fadeGo.AddComponent<Image>();
            fadeImage.color = new Color(0f, 0f, 0f, 1f);
            fadeImage.raycastTarget = false;
            UiFactory.SetRect(fadeImage.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            for (int i = 0; i < 30; i++)
            {
                var dt = UiFactory.MakeText(root, "", 30, Color.white);
                dt.raycastTarget = false;
                var dtOutline = dt.gameObject.AddComponent<Outline>();
                dtOutline.effectColor = new Color(0f, 0f, 0f, 0.85f);
                dtOutline.effectDistance = new Vector2(2f, -2f);
                var drt = dt.GetComponent<RectTransform>();
                drt.anchorMin = new Vector2(0.5f, 0.5f);
                drt.anchorMax = new Vector2(0.5f, 0.5f);
                drt.sizeDelta = new Vector2(170f, 44f);
                dt.gameObject.SetActive(false);
                damageTexts.Add(dt);
            }
        }

        private Transform topRightButtonHost(Transform right)
        {
            var host = UiFactory.Panel(right, "PauseHost", Color.clear, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-124f, -60f), new Vector2(-4f, -4f));
            return host.transform;
        }

        private Image MakeBar(Transform parent, Color color)
        {
            var go = new GameObject("Bar");
            go.transform.SetParent(parent, false);
            var img = go.AddComponent<Image>();
            img.color = color;
            img.type = Image.Type.Filled;
            img.fillMethod = Image.FillMethod.Horizontal;
            img.fillOrigin = (int)Image.OriginHorizontal.Left;
            img.fillAmount = 1f;
            UiFactory.SetRect(img.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            return img;
        }

        private GameObject MakeOverlay(Transform parent, string name)
        {
            var go = UiFactory.Panel(parent, name, new Color(0.016f, 0.012f, 0.047f, 0.66f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            go.SetActive(false);
            return go;
        }

        private void MakeRound(Button btn)
        {
            var img = btn.GetComponent<Image>();
            img.sprite = MakeRadialSprite(new Color(1f, 1f, 1f, 1f));
            img.type = Image.Type.Simple;
            var layout = btn.GetComponent<LayoutElement>();
            if (layout != null)
            {
                layout.preferredWidth = 92f;
                layout.preferredHeight = 92f;
                layout.flexibleWidth = 0f;
            }
        }

        private void AddHoldButton(Button btn, System.Action down, System.Action up)
        {
            var trigger = btn.gameObject.AddComponent<UnityEngine.EventSystems.EventTrigger>();
            var downEntry = new UnityEngine.EventSystems.EventTrigger.Entry { eventID = UnityEngine.EventSystems.EventTriggerType.PointerDown };
            downEntry.callback.AddListener((_) => down());
            trigger.triggers.Add(downEntry);
            var upEntry = new UnityEngine.EventSystems.EventTrigger.Entry { eventID = UnityEngine.EventSystems.EventTriggerType.PointerUp };
            upEntry.callback.AddListener((_) => up());
            trigger.triggers.Add(upEntry);
            var exitEntry = new UnityEngine.EventSystems.EventTrigger.Entry { eventID = UnityEngine.EventSystems.EventTriggerType.PointerExit };
            exitEntry.callback.AddListener((_) => up());
            trigger.triggers.Add(exitEntry);
        }

        private void Update()
        {
            if (sim == null) return;
            HandleTouchStick();
            if (input.PausePressed && (sim.State == SimState.Running || sim.State == SimState.Paused))
                TogglePause();
            else
                input.PausePressed = false;

            float step = save.settings.fpsCap == 30 ? 1f / 30f : 1f / 60f;
            accumulator += Math.Min(Time.deltaTime, 0.1f);
            int guard = 0;
            while (accumulator >= step && guard++ < 4)
            {
                if (Time.unscaledTime < hitStopUntil) { accumulator = 0f; break; }
                accumulator -= step;
                if (sim.State == SimState.Running)
                {
                    sim.Update(step, input.Poll());
                    HandleLogSounds();
                    int wholeMinute = (int)(sim.Time / 60f);
                    if (wholeMinute != snapshotMinute) { snapshotMinute = wholeMinute; WriteRestorePoint(); }
                    CheckMerchantProximity();
                }
            }

            bool bossNow = sim.BossSpawned && !sim.BossDefeated;
            if (musicSourceA != null) musicSourceA.volume = (bossNow ? 0.12f : 0.10f) * save.settings.musicVol;
            if (musicSourceB != null) musicSourceB.volume = sim.Time >= 300f ? (bossNow ? 0.085f : 0.07f) * save.settings.musicVol : 0f;
            SyncViews();
            UpdateDamageTexts();
            UpdateHud();
            HandleStateOverlays();
        }

        private void HandleTouchStick()
        {
            float maxRadius = 160f * (save.settings.joystickSize > 0 ? save.settings.joystickSize : 1f);
            bool anyLeft = false;
            foreach (var touch in UnityEngine.InputSystem.EnhancedTouch.Touch.activeTouches)
            {
                Vector2 pos = touch.screenPosition;
                if (pos.x < Screen.width * 0.55f && touch.phase != UnityEngine.InputSystem.TouchPhase.Canceled)
                {
                    anyLeft = true;
                    if (input.GetStick() == null) input.SetStick(new TouchscreenStick());
                    input.GetStick().UpdateFromTouch((int)touch.touchId, pos, maxRadius);
                }
            }
            if (!anyLeft) input.SetStick(null);
        }

        private void HandleLogSounds()
        {
            for (int i = lastLogIndex; i < sim.Log.Count; i++)
            {
                string entry = sim.Log[i];
                if (entry == "dash") sound.DashSound();
                else if (entry == "ultimate") sound.UltimateSound();
                else if (entry == "levelup") sound.LevelUp();
                else if (entry == "boss:spawn") { sound.BossAlarm(); ShowBossBanner("BOSS\n" + T(string.IsNullOrEmpty(sim.Area.nameKey) ? sim.Area.id : sim.Area.nameKey), UiFactory.Gold); shakeMag = Mathf.Min(1f, shakeMag + 0.6f); }
                else if (entry.StartsWith("elite:")) { sound.BossAlarm(); ShowBossBanner(EliteName(entry.Substring(6)), new Color(0.79f, 0.55f, 1f)); }
                else if (entry == "bossDown") { hitStopUntil = Time.unscaledTime + 0.06f; shakeMag = Mathf.Max(shakeMag, 0.7f); }
                else if (entry == "eliteDown") { hitStopUntil = Time.unscaledTime + 0.045f; shakeMag = Mathf.Max(shakeMag, 0.45f); }
                else if (entry == "finalWave:spawn") sound.BossAlarm();
                else if (entry == "merchant:spawn") sound.Pickup();
                else if (entry == "explode" || entry == "bomber:explode") shakeMag = Mathf.Max(shakeMag, 0.22f);
            }
            lastLogIndex = sim.Log.Count;
            if (sim.PlayerHp < lastHp - 1f) sound.Hurt();
            lastHp = sim.PlayerHp;
        }

        private void CheckMerchantProximity()
        {
            if (merchantOpen || sim.State != SimState.Running) return;
            foreach (var d in sim.Drops)
            {
                if (d.kind != "merchant") continue;
                float dist = Vector2.Distance(new Vector2(d.x, d.y), new Vector2(sim.PlayerX, sim.PlayerY));
                if (dist < 80f) ShowMerchant();
            }
        }

        private GameObject GetFromPool(Sprite sprite, float scaleX, float scaleY, Color color, int order)
        {
            GameObject go = null;
            for (int i = pool.Count - 1; i >= 0; i--)
            {
                if (!pool[i].activeSelf) { go = pool[i]; pool.RemoveAt(i); break; }
            }
            if (go == null)
            {
                go = new GameObject("View");
                go.transform.SetParent(viewRoot, false);
                go.AddComponent<SpriteRenderer>();
            }
            var sr = go.GetComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.color = color;
            sr.sortingOrder = order;
            go.transform.localScale = new Vector3(scaleX, scaleY, 1f);
            go.SetActive(true);
            return go;
        }

        private void ReleaseToPool(GameObject go)
        {
            if (go == null) return;
            go.SetActive(false);
            pool.Add(go);
        }

        private void SyncDictionary<T>(Dictionary<int, GameObject> views, List<T> items, Func<T, int> idOf, Action<T, GameObject> place)
        {
            var seen = scratchSeen;
            seen.Clear();
            foreach (var item in items)
            {
                int id = idOf(item);
                seen.Add(id);
                if (!views.TryGetValue(id, out var go))
                {
                    go = GetFromPool(quadSprite, 1f, 1f, Color.white, 0);
                    views[id] = go;
                }
                go.transform.rotation = Quaternion.identity;
                place(item, go);
            }
            var stale = scratchStale;
            stale.Clear();
            foreach (var kv in views) if (!seen.Contains(kv.Key)) stale.Add(kv.Key);
            foreach (int key in stale) { ReleaseToPoolFromDict(views[key]); views.Remove(key); }
        }

        private void ReleaseToPoolFromDict(GameObject go)
        {
            // Views are pooled and reconfigured by place() on reuse.
            ReleaseToPool(go);
        }

        private void PruneCache<T>(Dictionary<int, SpriteRenderer> cache, List<T> items, Func<T, int> idOf)
        {
            scratchCurrent.Clear();
            foreach (var item in items) scratchCurrent.Add(idOf(item));
            scratchGone.Clear();
            foreach (var kv in cache) if (!scratchCurrent.Contains(kv.Key)) scratchGone.Add(kv.Key);
            foreach (int cid in scratchGone) cache.Remove(cid);
        }

        private ElementId WeaponElement(OwnedWeapon w)
        {
            if (w.fusedElement.HasValue) return w.fusedElement.Value;
            if (db != null)
            {
                var wd = db.Weapon(w.id);
                if (wd != null) return wd.element;
            }
            return ElementId.Light;
        }

        private void SyncWeaponOrbs(Vector3 playerWorld)
        {
            if (save.settings.effectQuality == "minimal")
            {
                foreach (var go in weaponOrbViews) ReleaseToPool(go);
                weaponOrbViews.Clear();
                weaponOrbSrs.Clear();
                return;
            }
            int count = sim.Weapons.Count;
            while (weaponOrbViews.Count < count)
            {
                var go = GetFromPool(circleSprite, 0.22f, 0.22f, Color.white, 9);
                weaponOrbViews.Add(go);
                weaponOrbSrs.Add(go.GetComponent<SpriteRenderer>());
            }
            while (weaponOrbViews.Count > count)
            {
                var last = weaponOrbViews[weaponOrbViews.Count - 1];
                weaponOrbViews.RemoveAt(weaponOrbViews.Count - 1);
                weaponOrbSrs.RemoveAt(weaponOrbSrs.Count - 1);
                ReleaseToPool(last);
            }
            for (int i = 0; i < count; i++)
            {
                var w = sim.Weapons[i];
                var go = weaponOrbViews[i];
                var sr = weaponOrbSrs[i];
                if (sr == null) { sr = go.GetComponent<SpriteRenderer>(); weaponOrbSrs[i] = sr; }
                var col = ElementColor(WeaponElement(w));
                float s = w.evolved ? 0.36f : 0.26f;
                if (w.evolved) col = Color.Lerp(col, Color.white, 0.35f);
                sr.sprite = circleSprite;
                sr.color = col;
                sr.sortingOrder = 9;
                go.transform.localScale = new Vector3(s, s, 1f);
                float a = Time.time * 1.7f + i * Mathf.PI * 2f / Mathf.Max(1, count);
                float oy = Mathf.Sin(a) * 0.4f + 0.12f;
                go.transform.position = playerWorld + new Vector3(Mathf.Cos(a) * 0.6f, oy, 0f);
                go.SetActive(true);
            }
        }

        private Color ElementColor(ElementId element)
        {
            switch (element)
            {
                case ElementId.Fire: return new Color(1f, 0.48f, 0.24f);
                case ElementId.Water: return new Color(0.3f, 0.7f, 1f);
                case ElementId.Earth: return new Color(0.79f, 0.56f, 0.31f);
                case ElementId.Wind: return new Color(0.56f, 0.89f, 0.53f);
                case ElementId.Lightning: return new Color(1f, 0.89f, 0.37f);
                case ElementId.Light: return new Color(1f, 0.95f, 0.69f);
                case ElementId.Ice: return new Color(0.65f, 0.93f, 1f);
                default: return Color.white;
            }
        }

        private void TrimParticles()
        {
            int particleCap = save.settings.effectQuality == "minimal" ? 60 : 150;
            while (particles.Count > particleCap)
            {
                var old = particles[0];
                particles.RemoveAt(0);
                ReleaseToPool(old.go);
            }
        }

        private void SpawnBurst(Vector3 worldPos, Color color, int count, float speed)
        {
            if (save.settings.effectQuality == "minimal") count = Mathf.Max(1, count / 3);
            for (int i = 0; i < count; i++)
            {
                float a = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
                float v = speed * UnityEngine.Random.Range(0.35f, 1f);
                var go = GetFromPool(quadSprite, 0.12f, 0.12f, color, 8);
                go.transform.position = worldPos;
                particles.Add(new ParticleView
                {
                    go = go,
                    sr = go.GetComponent<SpriteRenderer>(),
                    vel = new Vector2(Mathf.Cos(a) * v, Mathf.Sin(a) * v - 0.6f),
                    life = 0.45f, maxLife = 0.45f, ring = false, baseScale = UnityEngine.Random.Range(0.08f, 0.16f),
                });
            }
            TrimParticles();
        }

        private void SpawnRing(Vector3 worldPos, Color color)
        {
            var go = GetFromPool(circleSprite, 0.4f, 0.4f, color, 8);
            go.transform.position = worldPos;
            particles.Add(new ParticleView { go = go, sr = go.GetComponent<SpriteRenderer>(), vel = Vector2.zero, life = 0.5f, maxLife = 0.5f, ring = true, baseScale = 0.4f });
        }

        private void SpawnRise(Vector3 worldPos, Color color, int count)
        {
            if (save.settings.effectQuality == "minimal") count = Mathf.Max(1, count / 3);
            for (int i = 0; i < count; i++)
            {
                var go = GetFromPool(circleSprite, 0.09f, 0.09f, color, 8);
                go.transform.position = worldPos + new Vector3(UnityEngine.Random.Range(-0.25f, 0.25f), UnityEngine.Random.Range(-0.05f, 0.1f), 0f);
                particles.Add(new ParticleView
                {
                    go = go,
                    sr = go.GetComponent<SpriteRenderer>(),
                    vel = new Vector2(UnityEngine.Random.Range(-0.2f, 0.2f), UnityEngine.Random.Range(1f, 2.2f)),
                    life = 0.7f, maxLife = 0.7f, ring = false, grav = 0.15f, baseScale = 0.09f,
                });
            }
            TrimParticles();
        }

        private float ShootFreq(ElementId element)
        {
            switch (element)
            {
                case ElementId.Fire: return 520f;
                case ElementId.Water: return 700f;
                case ElementId.Earth: return 290f;
                case ElementId.Wind: return 920f;
                case ElementId.Lightning: return 1260f;
                case ElementId.Light: return 980f;
                case ElementId.Ice: return 1080f;
                default: return 720f;
            }
        }

        private void UpdateParticles(float dt)
        {
            var current = scratchCurrent;
            current.Clear();
            foreach (var e in sim.Enemies)
            {
                current.Add(e.id);
                if (!viewSeenAt.ContainsKey(e.id))
                {
                    viewSeenAt[e.id] = sim.Time;
                    SpawnBurst(ToWorld(e.x, e.y), new Color(0.72f, 0.55f, 1f), 4, 1.2f);
                }
                if (e.hitFlash > 0.55f)
                {
                    float last = lastSparkAt.TryGetValue(e.id, out float lv) ? lv : -1f;
                    if (sim.Time - last > 0.18f)
                    {
                        lastSparkAt[e.id] = sim.Time;
                        Color spark = e.frozen > 0f ? new Color(0.65f, 0.93f, 1f)
                            : e.burn > 0f ? new Color(1f, 0.55f, 0.25f)
                            : e.wet > 0f ? new Color(0.35f, 0.65f, 1f)
                            : e.shocked > 0f ? new Color(1f, 0.89f, 0.37f)
                            : new Color(1f, 0.85f, 0.3f);
                        SpawnBurst(ToWorld(e.x, e.y), spark, 3, 1.8f);
                    }
                }
            }
            var gone = scratchGone;
            gone.Clear();
            foreach (var kv in prevEnemyPos) if (!current.Contains(kv.Key)) gone.Add(kv.Key);
            foreach (int id in gone)
            {
                var prev = prevEnemyPos[id];
                var deathPos = ToWorld(prev.x, prev.y);
                if (prev.type == "boss")
                {
                    SpawnBurst(deathPos, new Color(1f, 0.85f, 0.3f), 26, 4f);
                    SpawnRing(deathPos, new Color(1f, 0.85f, 0.3f));
                    shakeMag = Mathf.Min(1f, shakeMag + 0.55f);
                }
                else if (prev.elite)
                {
                    SpawnBurst(deathPos, new Color(0.79f, 0.55f, 1f), 18, 3.4f);
                    SpawnRing(deathPos, new Color(0.79f, 0.55f, 1f));
                    shakeMag = Mathf.Min(1f, shakeMag + 0.4f);
                }
                else
                {
                    SpawnBurst(deathPos, new Color(0.72f, 0.55f, 1f), 12, 3f);
                }
                prevEnemyPos.Remove(id);
                viewSeenAt.Remove(id);
                lastSparkAt.Remove(id);
            }
            foreach (var e in sim.Enemies)
            {
                if (!prevEnemyPos.TryGetValue(e.id, out var pv))
                {
                    pv = new PrevEnemy();
                    prevEnemyPos[e.id] = pv;
                }
                pv.x = e.x;
                pv.y = e.y;
                pv.type = e.type;
                pv.elite = e.elite;
            }
            if (sim.Level != lastLevelView)
            {
                lastLevelView = sim.Level;
                var levelPos = ToWorld(sim.PlayerX, sim.PlayerY);
                SpawnRing(levelPos, UiFactory.Cyan);
                SpawnRise(levelPos, UiFactory.Cyan, 10);
            }
            if (sim.State != prevViewState)
            {
                if (sim.State == SimState.Chest)
                {
                    var chestPos = ToWorld(sim.PlayerX, sim.PlayerY);
                    SpawnBurst(chestPos, new Color(1f, 0.85f, 0.3f), 16, 3f);
                    SpawnRing(chestPos, new Color(1f, 0.85f, 0.3f));
                }
                prevViewState = sim.State;
            }
            if (sim.dashTimer > 0f && save.settings.effectQuality != "minimal")
            {
                var go = GetFromPool(circleSprite, 0.3f, 0.3f, UiFactory.Cyan, 8);
                go.transform.position = ToWorld(sim.PlayerX, sim.PlayerY);
                particles.Add(new ParticleView { go = go, sr = go.GetComponent<SpriteRenderer>(), vel = new Vector2(-sim.MoveXNow * 0.4f, -sim.MoveYNow * 0.4f), life = 0.3f, maxLife = 0.3f, ring = false, baseScale = 0.3f });
                if (sim.Time - ghostAt > 0.05f && playerView != null && playerView.sprite != null)
                {
                    ghostAt = sim.Time;
                    var pscale = playerView.transform.localScale;
                    var ghostGo = GetFromPool(playerView.sprite, pscale.x, pscale.y, new Color(0.37f, 0.9f, 0.9f, 0.45f), 9);
                    ghostGo.transform.position = playerView.transform.position;
                    ghostGo.transform.rotation = playerView.transform.rotation;
                    particles.Add(new ParticleView { go = ghostGo, sr = ghostGo.GetComponent<SpriteRenderer>(), vel = Vector2.zero, life = 0.25f, maxLife = 0.25f, ring = false, grav = 0f, alphaMul = 0.45f, baseScale = pscale.x });
                }
            }
            if (sim.Time - ambientAt > 0.5f)
            {
                ambientAt = sim.Time;
                if (save.settings.effectQuality != "minimal" && particles.Count < 140)
                {
                    var go = GetFromPool(circleSprite, 0.07f, 0.07f, new Color(1f, 0.9f, 0.62f), 8);
                    var pp = ToWorld(sim.PlayerX, sim.PlayerY);
                    go.transform.position = pp + new Vector3(UnityEngine.Random.Range(-6f, 6f), UnityEngine.Random.Range(-3.5f, 3.5f), 0f);
                    particles.Add(new ParticleView
                    {
                        go = go,
                        sr = go.GetComponent<SpriteRenderer>(),
                        vel = new Vector2(UnityEngine.Random.Range(-0.12f, 0.12f), UnityEngine.Random.Range(-0.08f, 0.08f)),
                        life = 1.6f, maxLife = 1.6f, ring = false, grav = 0f, baseScale = 0.07f,
                    });
                }
            }
            if (sim.Time - stepAt > 0.12f && (Mathf.Abs(sim.MoveXNow) + Mathf.Abs(sim.MoveYNow) > 0.1f) && save.settings.effectQuality != "minimal")
            {
                stepAt = sim.Time;
                if (particles.Count < 150)
                {
                    var go = GetFromPool(circleSprite, 0.09f, 0.06f, new Color(0.8f, 0.72f, 0.58f), 8);
                    go.transform.position = ToWorld(sim.PlayerX, sim.PlayerY) + new Vector3(UnityEngine.Random.Range(-0.08f, 0.08f), -0.22f, 0f);
                    particles.Add(new ParticleView
                    {
                        go = go,
                        sr = go.GetComponent<SpriteRenderer>(),
                        vel = new Vector2(UnityEngine.Random.Range(-0.15f, 0.15f), UnityEngine.Random.Range(0.05f, 0.25f)),
                        life = 0.35f, maxLife = 0.35f, ring = false, grav = 0.25f, baseScale = 0.09f,
                    });
                }
            }
            if (sim.Time - orbTrailAt > 0.07f)
            {
                orbTrailAt = sim.Time;
                if (save.settings.effectQuality != "minimal" && sim.Weapons.Count > 0)
                {
                    var pp = ToWorld(sim.PlayerX, sim.PlayerY);
                    int n = sim.Weapons.Count;
                    for (int i = 0; i < n && particles.Count < 150; i++)
                    {
                        var w = sim.Weapons[i];
                        float a = Time.time * 1.7f + i * Mathf.PI * 2f / n;
                        var go = GetFromPool(circleSprite, 0.12f, 0.12f, ElementColor(WeaponElement(w)), 8);
                        go.transform.position = pp + new Vector3(Mathf.Cos(a) * 0.6f, Mathf.Sin(a) * 0.4f + 0.12f, 0f);
                        particles.Add(new ParticleView { go = go, sr = go.GetComponent<SpriteRenderer>(), vel = Vector2.zero, life = 0.3f, maxLife = 0.3f, ring = false, grav = 0f, baseScale = 0.12f });
                    }
                }
            }
            scratchCast.Clear();
            foreach (var pr in sim.Projectiles)
            {
                scratchCast.Add(pr.id);
                if (!castSeen.Contains(pr.id))
                {
                    SpawnBurst(ToWorld(pr.x, pr.y), ElementColor(pr.element), 2, 0.8f);
                    if (Time.time - lastShootSoundAt > 0.12f)
                    {
                        lastShootSoundAt = Time.time;
                        sound.ShootPitch(ShootFreq(pr.element));
                    }
                }
            }
            castSeen.Clear();
            foreach (int pid in scratchCast) castSeen.Add(pid);
            foreach (var fx in sim.ExplosionFxList)
            {
                if (fxSeen.Add(fx))
                {
                    SpawnBurst(ToWorld(fx.x, fx.y), ElementColor(fx.element), fx.radius > 120f ? 12 : 7, 2.6f);
                }
            }
            foreach (var fx in sim.ChainFxList)
            {
                if (fxSeen.Add(fx))
                {
                    var col = ElementColor(fx.element);
                    int step = Mathf.Max(1, fx.points.Count / 6);
                    for (int pi = 0; pi < fx.points.Count; pi += step)
                    {
                        SpawnBurst(ToWorld(fx.points[pi].x, fx.points[pi].y), col, 1, 1f);
                    }
                }
            }
            if (fxSeen.Count > 256) fxSeen.Clear();
            for (int i = particles.Count - 1; i >= 0; i--)
            {
                var pt = particles[i];
                pt.life -= dt;
                if (pt.life <= 0f)
                {
                    ReleaseToPool(pt.go);
                    particles.RemoveAt(i);
                    continue;
                }
                var pos = pt.go.transform.position;
                pos.x += pt.vel.x * dt;
                pos.y += pt.vel.y * dt;
                if (!pt.ring) pt.vel.y -= 5.2f * pt.grav * dt;
                pt.go.transform.position = pos;
                float ratio = pt.life / pt.maxLife;
                if (pt.ring)
                {
                    float s = pt.baseScale + (1f - ratio) * 3.2f;
                    pt.go.transform.localScale = new Vector3(s, s, 1f);
                }
                var sr = pt.sr;
                if (sr == null)
                {
                    sr = pt.go.GetComponent<SpriteRenderer>();
                    pt.sr = sr;
                }
                if (sr != null) { var c = sr.color; c.a = ratio * pt.alphaMul; sr.color = c; }
            }
        }

        private void UpdateDamageTexts()
        {
            if (!save.settings.showDamage || sim.State != SimState.Running)
            {
                foreach (var label in damageTexts) label.gameObject.SetActive(false);
                return;
            }
            if (sim.Texts.Count > 0)
            {
                int newestId = sim.Texts[sim.Texts.Count - 1].id;
                if (newestId > lastSeenTextId)
                {
                    lastSeenTextId = newestId;
                    if (Time.time - lastHitSoundAt > 0.11f)
                    {
                        lastHitSoundAt = Time.time;
                        sound.Hit();
                    }
                }
            }
            for (int i = 0; i < damageTexts.Count; i++)
            {
                var label = damageTexts[i];
                if (i >= sim.Texts.Count) { label.gameObject.SetActive(false); continue; }
                var t = sim.Texts[i];
                label.gameObject.SetActive(true);
                label.text = t.value;
                label.color = ColorUtility.TryParseHtmlString(t.color, out var c) ? c : Color.white;
                label.fontSize = t.color == "#ffd84d" ? 38 : 30;
                Vector3 screen = cam.WorldToScreenPoint(ToWorld(t.x, t.y));
                float rise = (0.7f - t.life) * 40f;
                label.rectTransform.anchoredPosition = new Vector2(
                    (screen.x / Mathf.Max(1f, Screen.width)) * 1920f - 960f,
                    (screen.y / Mathf.Max(1f, Screen.height)) * 1080f - 540f + rise);
            }
        }

        private readonly Dictionary<long, GameObject> decorViews = new Dictionary<long, GameObject>();
        private readonly HashSet<long> decorWanted = new HashSet<long>();
        private readonly List<long> decorStale = new List<long>();
        private readonly List<GameObject> decorPool = new List<GameObject>();
        private Sprite grassSprite;
        private Sprite rockSprite;
        private Sprite flowerSprite;
        private Sprite lanternSprite;
        private Sprite crystalSprite;
        private string weaponSig = "";
        private Text fpsText;
        private float fpsAccum;
        private int fpsFrames;
        private int lastKillHundred;
        private float lastVibrateAt = -1f;
        private int hudHpShown = int.MinValue;
        private int hudHpMaxShown = int.MinValue;
        private int hudLevelShown = int.MinValue;
        private int hudTimeShown = int.MinValue;
        private string hudEventSuffix = "";
        private int hudKillsShown = int.MinValue;
        private int hudCoinsShown = int.MinValue;
        private int hudManaShown = int.MinValue;

        private void SyncDecor()
        {
            if (grassSprite == null)
            {
                string[] rows = { "G...G...G", ".G...G...G", "..G...G...", ".GG...GG.." };
                var pal = new Dictionary<char, string> { ['G'] = "#3d7a44" };
                grassSprite = SpriteFactory.Make(rows, pal);
                rockSprite = SpriteFactory.RockSprite();
                flowerSprite = SpriteFactory.FlowerSprite();
                lanternSprite = SpriteFactory.LanternPostSprite();
                crystalSprite = SpriteFactory.CrystalSprite();
            }
            float cell = 2.56f;
            long cx0 = (long)Math.Floor((sim.PlayerX / Scale - 6f) / cell);
            long cx1 = (long)Math.Floor((sim.PlayerX / Scale + 6f) / cell);
            long cy0 = (long)Math.Floor((sim.PlayerY / Scale - 6f) / cell);
            long cy1 = (long)Math.Floor((sim.PlayerY / Scale + 6f) / cell);
            var wanted = decorWanted;
            wanted.Clear();
            for (long cx = cx0; cx <= cx1; cx++)
            {
                for (long cy = cy0; cy <= cy1; cy++)
                {
                    long key = (cx << 32) ^ (cy & 0xffffffffL);
                    uint h = (uint)(cx * 374761393L + cy * 668265263L);
                    h = (h ^ (h >> 13)) * 1274126177u;
                    if (h % 4 != 0) continue;
                    wanted.Add(key);
                    if (!decorViews.TryGetValue(key, out var go))
                    {
                        if (decorPool.Count > 0)
                        {
                            go = decorPool[decorPool.Count - 1];
                            decorPool.RemoveAt(decorPool.Count - 1);
                        }
                        else
                        {
                            go = new GameObject("Decor");
                            go.transform.SetParent(viewRoot, false);
                            go.AddComponent<SpriteRenderer>();
                        }
                        var sr = go.GetComponent<SpriteRenderer>();
                        uint variant = h % 9;
                        if (variant == 0) { sr.sprite = rockSprite; sr.color = new Color(0.8f, 0.8f, 0.85f, 0.9f); }
                        else if (variant == 1) { sr.sprite = flowerSprite; sr.color = Color.white; }
                        else if (variant == 4) { sr.sprite = lanternSprite; sr.color = Color.white; }
                        else if (variant == 5) { sr.sprite = crystalSprite; sr.color = new Color(0.8f, 1f, 1f, 0.95f); }
                        else { sr.sprite = grassSprite; sr.color = new Color(0.55f, 0.75f, 0.55f, 0.6f); }
                        sr.sortingOrder = 0;
                        float ox = ((h >> 8) % 100) / 100f - 0.5f;
                        float oy = ((h >> 16) % 100) / 100f - 0.5f;
                        float sc = 0.85f + ((h >> 24) % 40) / 80f;
                        go.transform.position = new Vector3(cx * cell + ox * cell, cy * cell + oy * cell, 0f);
                        go.transform.rotation = Quaternion.identity;
                        go.transform.localScale = new Vector3(sc, sc, 1f);
                        if (variant == 4) go.transform.localScale = new Vector3(sc * 0.8f, sc * 1.6f, 1f);
                        if (variant == 5) go.transform.localScale = new Vector3(sc * 1.4f, sc * 1.4f, 1f);
                        go.SetActive(true);
                        decorViews[key] = go;
                    }
                }
            }
            var stale = decorStale;
            stale.Clear();
            foreach (var kv in decorViews) if (!wanted.Contains(kv.Key)) stale.Add(kv.Key);
            foreach (long key in stale)
            {
                var oldGo = decorViews[key];
                oldGo.SetActive(false);
                decorPool.Add(oldGo);
                decorViews.Remove(key);
            }
        }

        private Image MakeRadialVignette(Transform parent, Color edgeColor)
        {
            var tex = new Texture2D(128, 128, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear };
            for (int y = 0; y < 128; y++)
            {
                for (int x = 0; x < 128; x++)
                {
                    float dx = (x - 64f) / 64f;
                    float dy = (y - 64f) / 64f;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    float a = Mathf.Clamp01((d - 0.5f) / 0.5f);
                    tex.SetPixel(x, y, new Color(edgeColor.r, edgeColor.g, edgeColor.b, a));
                }
            }
            tex.Apply();
            var go = new GameObject("HurtVignette");
            go.transform.SetParent(parent, false);
            var img = go.AddComponent<Image>();
            img.sprite = Sprite.Create(tex, new Rect(0, 0, 128, 128), new Vector2(0.5f, 0.5f), 16f);
            img.color = new Color(1f, 1f, 1f, 0f);
            img.raycastTarget = false;
            UiFactory.SetRect(img.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            return img;
        }

        private void SyncViews()
        {
            UpdateParticles(Time.deltaTime);
            SyncDecor();
            var p = ToWorld(sim.PlayerX, sim.PlayerY);
            playerView.transform.position = p;
            var walkFrames = SessionConfig.CharacterId == "brann" ? sprites.brannWalk : SessionConfig.CharacterId == "sefa" ? sprites.sefaWalk : sprites.liraWalk;
            if (walkFrames != null && walkFrames.Length > 0)
            {
                bool movingNow = Mathf.Abs(sim.MoveXNow) + Mathf.Abs(sim.MoveYNow) > 0.1f || sim.dashTimer > 0f;
                playerView.sprite = movingNow ? walkFrames[(int)(Time.time * 10f) % walkFrames.Length] : walkFrames[0];
            }
            if (vignetteQuad != null) vignetteQuad.transform.position = new Vector3(p.x, p.y, 0f);
            if (fogQuad != null)
            {
                bool fogOn = sim.FogTimer > 0f;
                if (fogQuad.activeSelf != fogOn) fogQuad.SetActive(fogOn);
                if (fogOn)
                {
                    fogQuad.transform.position = new Vector3(p.x, p.y, 0f);
                    fogQuad.transform.Rotate(0f, 0f, Time.deltaTime * 2f);
                }
            }
            float tiltDeg = Mathf.Clamp(sim.MoveXNow * 8f, -8f, 8f);
            float squash = sim.dashTimer > 0f ? 1.12f : 1f;
            float basePs = sprites.cc0Loaded ? 1.35f : 1.15f;
            playerView.transform.rotation = Quaternion.Euler(0f, 0f, -tiltDeg);
            playerView.transform.localScale = new Vector3(basePs * squash, basePs * (sim.dashTimer > 0f ? 0.9f : 1f), 1f);
            float bob = sim.PlayerHp > 0f && (Math.Abs(sim.MoveXNow) + Math.Abs(sim.MoveYNow) > 0.1f) ? Mathf.Sin(Time.time * 10f) * 0.03f : 0f;
            playerView.transform.position += new Vector3(0f, bob, 0f);
            SyncWeaponOrbs(p);

            // Camera follow with light smoothing
            if (cam != null)
            {
                Vector3 target = new Vector3(p.x, p.y, -10f);
                cam.transform.position = Vector3.Lerp(cam.transform.position, target, 1f - Mathf.Exp(-8f * Time.deltaTime));
                shakeMag = Mathf.Max(0f, shakeMag - Time.deltaTime * 1.4f);
                if (shakeMag > 0.01f && save.settings.shake)
                {
                    Vector2 off = UnityEngine.Random.insideUnitCircle * shakeMag * 0.35f;
                    cam.transform.position += new Vector3(off.x, off.y, 0f);
                }
                if (groundQuad != null)
                {
                    groundQuad.transform.position = new Vector3(p.x, p.y, -1f);
                    if (groundMat != null)
                    {
                        float repeatWorld = 10f;
                        groundMat.SetTextureOffset("_MainTex", new Vector2((p.x / repeatWorld) % 1f, (p.y / repeatWorld) % 1f));
                    }
                }
            }

            SyncDictionary(shadowViews, sim.Enemies, e => e.id, (e, go) =>
            {
                if (!shadowSrs.TryGetValue(e.id, out var sr)) { sr = go.GetComponent<SpriteRenderer>(); shadowSrs[e.id] = sr; }
                sr.sprite = circleSprite;
                sr.color = new Color(0f, 0f, 0f, 0.32f);
                float sw = (e.radius * 2.4f) / Scale;
                go.transform.localScale = new Vector3(sw, sw * 0.42f, 1f);
                go.transform.position = ToWorld(e.x, e.y) + new Vector3(0f, -e.radius / Scale, 0f);
                sr.sortingOrder = 1;
            });

            SyncDictionary(enemyViews, sim.Enemies, e => e.id, (e, go) =>
            {
                if (!enemySrs.TryGetValue(e.id, out var sr)) { sr = go.GetComponent<SpriteRenderer>(); enemySrs[e.id] = sr; }
                sr.sprite = SpriteFactory.ForEnemy(sprites, e.type);
                sr.flipX = false;
                bool sheetUsed = false;
                {
                    float dxToPlayer = sim.PlayerX - e.x;
                    float dyToPlayer = sim.PlayerY - e.y;
                    bool sideView = Mathf.Abs(dxToPlayer) >= Mathf.Abs(dyToPlayer);
                    var frames = sideView
                        ? (sprites.animSide.TryGetValue(e.type, out var sideFrames) ? sideFrames : null)
                        : (sprites.animFront.TryGetValue(e.type, out var frontFrames) ? frontFrames : null);
                    if (frames != null && frames.Length > 0)
                    {
                        int frameIndex = (int)(Time.time * 8f + e.id * 0.7f) % frames.Length;
                        if (frameIndex < 0) frameIndex += frames.Length;
                        sr.sprite = frames[frameIndex];
                        sr.flipX = sideView && dxToPlayer < 0f;
                        sheetUsed = true;
                    }
                }
                float baseScale = sprites.cc0Loaded
                    ? (sheetUsed && e.type == "boss" ? 1.5f : e.type == "boss" ? 2.3f : e.elite ? 1.7f : 1.15f)
                    : (e.elite ? 1.7f : e.type == "boss" ? 2.6f : 1.1f);
                if (!viewSeenAt.ContainsKey(e.id)) viewSeenAt[e.id] = sim.Time;
                float spawnScale = Mathf.Clamp((sim.Time - viewSeenAt[e.id]) * 4f, 0.05f, 1f);
                float s = baseScale * spawnScale;
                float bobY = Mathf.Sin(Time.time * 7f + e.id * 1.37f) * 0.04f;
                go.transform.localScale = new Vector3(s, s, 1f);
                go.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Sin(Time.time * 5f + e.id) * 4f);
                go.transform.position = ToWorld(e.x, e.y) + new Vector3(0f, bobY, 0f);
                sr.sortingOrder = 5;
                Color tint = e.type == "boss" ? new Color(1f, 0.85f, 0.85f)
                    : e.type == "shadow" ? new Color(0.75f, 0.7f, 0.95f)
                    : e.type == "wisp" ? new Color(0.55f, 0.9f, 1f)
                    : e.type == "splitter" ? new Color(0.6f, 1f, 0.6f)
                    : e.type == "bat" || e.type == "eliteBatQueen" ? new Color(0.9f, 0.8f, 0.8f)
                    : e.type == "archer" || e.type == "eliteSummoner" ? new Color(0.85f, 0.95f, 0.85f)
                    : new Color(0.92f, 0.88f, 0.85f);
                if (e.frozen > 0f) tint = Color.Lerp(tint, new Color(0.55f, 0.85f, 1f), 0.45f);
                else if (e.burn > 0f) tint = Color.Lerp(tint, new Color(1f, 0.55f, 0.25f), 0.45f);
                else if (e.wet > 0f) tint = Color.Lerp(tint, new Color(0.35f, 0.65f, 1f), 0.35f);
                sr.color = e.hitFlash > 0.4f
                    ? new Color(tint.r * 1.7f, tint.g * 1.7f, tint.b * 1.7f, 1f)
                    : tint;
                float hpRatio = e.maxHp > 0f ? Mathf.Clamp01(e.hp / e.maxHp) : 1f;
                if (hpRatio < 1f)
                {
                    if (!hpBarBgViews.TryGetValue(e.id, out var bgGo))
                    {
                        bgGo = GetFromPool(quadSprite, 1f, 1f, new Color(0f, 0f, 0f, 0.55f), 6);
                        hpBarBgViews[e.id] = bgGo;
                        var fgGo = GetFromPool(quadSprite, 1f, 1f, e.type == "boss" ? new Color(1f, 0.36f, 0.43f) : new Color(0.49f, 0.9f, 0.53f), 6);
                        hpBarFgViews[e.id] = fgGo;
                    }
                    var fg = hpBarFgViews[e.id];
                    float bw = Mathf.Max(0.68f, e.radius * 2.2f / Scale);
                    float bh = 0.14f;
                    var barPos = ToWorld(e.x, e.y) + new Vector3(0f, e.radius / Scale + 0.85f, 0f);
                    bgGo.transform.rotation = Quaternion.identity;
                    bgGo.transform.position = barPos;
                    bgGo.transform.localScale = new Vector3(bw, bh, 1f);
                    fg.transform.rotation = Quaternion.identity;
                    fg.transform.position = barPos + new Vector3(-(bw * (1f - hpRatio)) * 0.5f, 0f, 0f);
                    fg.transform.localScale = new Vector3(Mathf.Max(0.01f, bw * hpRatio), bh, 1f);
                }
            });
            scratchCurrent.Clear();
            foreach (var e in sim.Enemies) if (e.maxHp > 0f && e.hp < e.maxHp) scratchCurrent.Add(e.id);
            scratchGone.Clear();
            foreach (var kv in hpBarBgViews) if (!scratchCurrent.Contains(kv.Key)) scratchGone.Add(kv.Key);
            foreach (int hid in scratchGone)
            {
                ReleaseToPool(hpBarBgViews[hid]);
                hpBarBgViews.Remove(hid);
                if (hpBarFgViews.TryGetValue(hid, out var fgOld)) { ReleaseToPool(fgOld); hpBarFgViews.Remove(hid); }
            }
            scratchCurrent.Clear();
            foreach (var e in sim.Enemies) scratchCurrent.Add(e.id);
            scratchGone.Clear();
            foreach (var kv in enemySrs) if (!scratchCurrent.Contains(kv.Key)) scratchGone.Add(kv.Key);
            foreach (int eid in scratchGone) enemySrs.Remove(eid);
            scratchGone.Clear();
            foreach (var kv in shadowSrs) if (!scratchCurrent.Contains(kv.Key)) scratchGone.Add(kv.Key);
            foreach (int eid in scratchGone) shadowSrs.Remove(eid);

            UpdateFxViews();
            SyncDictionary(projectileViews, sim.Projectiles, pr => pr.id, (pr, go) =>
            {
                if (!projectileSrs.TryGetValue(pr.id, out var sr)) { sr = go.GetComponent<SpriteRenderer>(); projectileSrs[pr.id] = sr; }
                var elementSprite = SpriteFactory.ElementSprite(sprites, pr.element);
                sr.sprite = elementSprite != null ? elementSprite : quadSprite;
                sr.color = ElementColor(pr.element);
                float s = (pr.radius * 2f) / Scale * 2f;
                go.transform.localScale = new Vector3(s, s * 0.4f, 1f);
                go.transform.position = ToWorld(pr.x, pr.y);
                float projAngle = pr.boomerang ? Time.time * 720f : Mathf.Atan2(pr.vy, pr.vx) * Mathf.Rad2Deg;
                go.transform.rotation = Quaternion.Euler(0f, 0f, projAngle);
                if (UnityEngine.Random.value < 0.35f && particles.Count < 150 && save.settings.effectQuality != "minimal")
                {
                    var trailGo = GetFromPool(circleSprite, 0.18f, 0.18f, ElementColor(pr.element), 8);
                    trailGo.transform.position = ToWorld(pr.x, pr.y);
                    particles.Add(new ParticleView { go = trailGo, sr = trailGo.GetComponent<SpriteRenderer>(), vel = new Vector2(-pr.vx / Scale * 0.08f, -pr.vy / Scale * 0.08f), life = 0.25f, maxLife = 0.25f, ring = false, baseScale = 0.18f });
                }
                sr.sortingOrder = 7;
            });

            SyncDictionary(bulletViews, sim.EnemyBullets, b => b.id, (b, go) =>
            {
                if (!bulletSrs.TryGetValue(b.id, out var sr)) { sr = go.GetComponent<SpriteRenderer>(); bulletSrs[b.id] = sr; }
                sr.sprite = circleSprite;
                sr.color = new Color(1f, 0.35f, 0.24f);
                float s = (b.radius * 2f) / Scale * 2.2f;
                go.transform.localScale = new Vector3(s, s, 1f);
                go.transform.position = ToWorld(b.x, b.y);
                sr.sortingOrder = 7;
            });

            SyncDictionary(gemViews, sim.Gems, g => g.id, (g, go) =>
            {
                if (!gemSrs.TryGetValue(g.id, out var sr)) { sr = go.GetComponent<SpriteRenderer>(); gemSrs[g.id] = sr; }
                sr.sprite = quadSprite;
                sr.color = g.value >= 25 ? new Color(1f, 0.35f, 0.82f) : g.value >= 5 ? new Color(0.48f, 0.84f, 1f) : new Color(0.3f, 0.7f, 1f);
                float s = g.value >= 25 ? 0.34f : g.value >= 5 ? 0.26f : 0.19f;
                go.transform.localScale = new Vector3(s, s, 1f);
                var cw = ToWorld(g.x, g.y);
                go.transform.position = cw;
                sr.sortingOrder = 3;
                if (gemPrev.TryGetValue(g.id, out var gp))
                {
                    float dx = cw.x - gp.x;
                    float dy = cw.y - gp.y;
                    if (dx * dx + dy * dy > 0.004f && particles.Count < 150 && save.settings.effectQuality != "minimal")
                    {
                        var tgo = GetFromPool(circleSprite, 0.07f, 0.07f, new Color(0.72f, 1f, 1f), 8);
                        tgo.transform.position = cw;
                        particles.Add(new ParticleView { go = tgo, sr = tgo.GetComponent<SpriteRenderer>(), vel = new Vector2(-dx * 2f, -dy * 2f), life = 0.25f, maxLife = 0.25f, ring = false, grav = 0f, baseScale = 0.07f });
                    }
                }
                gemPrev[g.id] = cw;
            });
            if (gemPrev.Count > sim.Gems.Count + 64)
            {
                scratchCurrent.Clear();
                foreach (var g in sim.Gems) scratchCurrent.Add(g.id);
                scratchGone.Clear();
                foreach (var kv in gemPrev) if (!scratchCurrent.Contains(kv.Key)) scratchGone.Add(kv.Key);
                foreach (int gid in scratchGone) gemPrev.Remove(gid);
            }

            SyncDictionary(manaViews, sim.ManaBalls, m => m.id, (m, go) =>
            {
                if (!manaSrs.TryGetValue(m.id, out var sr)) { sr = go.GetComponent<SpriteRenderer>(); manaSrs[m.id] = sr; }
                sr.sprite = circleSprite;
                sr.color = UiFactory.Cyan;
                float s = m.value >= 25 ? 0.55f : 0.38f;
                go.transform.localScale = new Vector3(s, s, 1f);
                go.transform.position = ToWorld(m.x, m.y);
                sr.sortingOrder = 3;
            });

            SyncDictionary(dropViews, sim.Drops, d => d.id, (d, go) =>
            {
                if (!dropSrs.TryGetValue(d.id, out var sr)) { sr = go.GetComponent<SpriteRenderer>(); dropSrs[d.id] = sr; }
                go.transform.position = ToWorld(d.x, d.y);
                sr.sortingOrder = 6;
                if (d.kind == "merchant")
                {
                    sr.sprite = sprites.lantern;
                    sr.color = Color.white;
                    float ms = sprites.cc0Loaded ? 1.5f : 2.2f;
                    go.transform.localScale = new Vector3(ms, ms * 1.2f, 1f);
                }
                else if (d.kind == "chest" || d.kind == "treasure")
                {
                    if (sprites.chest != null)
                    {
                        sr.sprite = sprites.chest;
                        sr.color = Color.white;
                        go.transform.localScale = new Vector3(1.1f, 1.1f, 1f);
                    }
                    else
                    {
                        sr.sprite = quadSprite;
                        sr.color = new Color(0.65f, 0.42f, 0.18f);
                        go.transform.localScale = new Vector3(0.85f, 0.6f, 1f);
                    }
                    float chestPulse = 1f + 0.10f * Mathf.Sin(Time.time * 4f);
                    go.transform.localScale = new Vector3(go.transform.localScale.x * chestPulse, go.transform.localScale.y * chestPulse, 1f);
                }
                else if (d.kind == "meat" && sprites.potion != null)
                {
                    sr.sprite = sprites.potion;
                    sr.color = Color.white;
                    go.transform.localScale = new Vector3(0.8f, 0.8f, 1f);
                }
                else
                {
                    sr.sprite = quadSprite;
                    sr.color = d.kind == "meat" ? new Color(0.91f, 0.42f, 0.42f) : d.kind == "magnet" ? new Color(1f, 0.3f, 0.43f) : new Color(0.17f, 0.14f, 0.22f);
                    go.transform.localScale = new Vector3(0.4f, 0.4f, 1f);
                }
            });

            SyncDictionary(mineViews, sim.Mines, m => m.id, (m, go) =>
            {
                if (!mineSrs.TryGetValue(m.id, out var sr)) { sr = go.GetComponent<SpriteRenderer>(); mineSrs[m.id] = sr; }
                sr.sprite = quadSprite;
                sr.color = ElementColor(m.element);
                go.transform.localScale = new Vector3(0.35f, 0.35f, 1f);
                go.transform.position = ToWorld(m.x, m.y);
                sr.sortingOrder = 4;
            });

            SyncDictionary(hazardViews, sim.Hazards, h => h.id, (h, go) =>
            {
                if (!hazardSrs.TryGetValue(h.id, out var sr)) { sr = go.GetComponent<SpriteRenderer>(); hazardSrs[h.id] = sr; }
                sr.sprite = circleSprite;
                float s = (h.radius * 2f) / Scale;
                go.transform.localScale = new Vector3(s, s, 1f);
                go.transform.position = ToWorld(h.x, h.y);
                sr.color = h.done ? new Color(1f, 0.35f, 0.16f, 0.4f) : new Color(1f, 0.85f, 0.3f, 0.35f + 0.2f * Mathf.Sin(Time.time * 20f));
                sr.sortingOrder = 2;
            });

            PruneCache(projectileSrs, sim.Projectiles, pr => pr.id);
            PruneCache(bulletSrs, sim.EnemyBullets, b => b.id);
            PruneCache(gemSrs, sim.Gems, g => g.id);
            PruneCache(manaSrs, sim.ManaBalls, m => m.id);
            PruneCache(dropSrs, sim.Drops, d => d.id);
            PruneCache(mineSrs, sim.Mines, m => m.id);
            PruneCache(hazardSrs, sim.Hazards, h => h.id);

            // Orbit orbs
            var wantedOrbs = new List<Vector2Like>();
            foreach (var w in sim.Weapons) wantedOrbs.AddRange(w.orbPoints);
            SyncDictionary(orbViews, wantedOrbs, o => wantedOrbs.IndexOf(o) + 100000, (o, go) =>
            {
                int oid = wantedOrbs.IndexOf(o) + 100000;
                if (!orbSrs.TryGetValue(oid, out var sr)) { sr = go.GetComponent<SpriteRenderer>(); orbSrs[oid] = sr; }
                sr.sprite = circleSprite;
                sr.color = new Color(0.8f, 0.58f, 0.3f);
                go.transform.localScale = new Vector3(0.5f, 0.5f, 1f);
                go.transform.position = ToWorld(o.x, o.y);
                sr.sortingOrder = 8;
            });
            PruneCache(orbSrs, wantedOrbs, o => wantedOrbs.IndexOf(o) + 100000);
        }

        private void UpdateTelegraph()
        {
            if (telegraphLine == null) return;
            Enemy teleEnemy = null;
            foreach (var e in sim.Enemies)
                if (!e.dead && e.chargeState == "windup") { teleEnemy = e; break; }
            if (teleEnemy == null) { telegraphLine.positionCount = 0; return; }
            var from = ToWorld(teleEnemy.x, teleEnemy.y);
            telegraphLine.positionCount = 2;
            telegraphLine.SetPosition(0, new Vector3(from.x, from.y, -0.4f));
            telegraphLine.SetPosition(1, new Vector3(from.x + teleEnemy.chargeDirX * 4.5f, from.y + teleEnemy.chargeDirY * 4.5f, -0.4f));
        }

        private void UpdateFxViews()
        {
            UpdateTelegraph();
            if (chainLines != null)
            {
                for (int i = 0; i < chainLines.Length; i++)
                {
                    var lr = chainLines[i];
                    if (i < sim.ChainFxList.Count)
                    {
                        var fx = sim.ChainFxList[i];
                        lr.positionCount = fx.points.Count;
                        for (int pi = 0; pi < fx.points.Count; pi++)
                        {
                            var wp = ToWorld(fx.points[pi].x, fx.points[pi].y);
                            lr.SetPosition(pi, new Vector3(wp.x, wp.y, -0.5f));
                        }
                        lr.material.color = ElementColor(fx.element);
                        lr.enabled = true;
                    }
                    else lr.enabled = false;
                }
            }
            if (boomRings != null)
            {
                for (int i = 0; i < boomRings.Length; i++)
                {
                    var go = boomRings[i];
                    if (i < sim.ExplosionFxList.Count)
                    {
                        var fx = sim.ExplosionFxList[i];
                        float t = 1f - Mathf.Clamp01(fx.life / Mathf.Max(0.01f, fx.maxLife));
                        float r = (fx.radius / Scale) * (0.45f + 0.75f * t);
                        go.SetActive(true);
                        go.transform.position = ToWorld(fx.x, fx.y) + new Vector3(0f, 0f, -0.5f);
                        go.transform.localScale = new Vector3(r * 2f, r * 2f, 1f);
                        var sr = boomRingSrs != null && boomRingSrs[i] != null ? boomRingSrs[i] : go.GetComponent<SpriteRenderer>();
                        var col = ElementColor(fx.element);
                        col.a = (1f - t) * 0.9f;
                        sr.color = col;
                    }
                    else go.SetActive(false);
                }
            }
        }

        private void ShowBossBanner(string text, Color color)
        {
            if (bossBanner == null) return;
            bossBanner.text = text;
            bossBanner.color = color;
            bossBannerTime = 2.5f;
            bossBanner.gameObject.SetActive(true);
        }

        private string EliteName(string type)
        {
            switch (type)
            {
                case "eliteCharger": return T("elite_ashKnight");
                case "eliteSummoner": return T("elite_mistWitch");
                case "eliteTank": return T("elite_crackedGolem");
                case "eliteBatQueen": return T("elite_batQueen");
                default: return type;
            }
        }

        // Short haptic tick with a cooldown. Handheld.Vibrate() is a fixed long buzz
        // on Android, which feels punishing in a crowd, so use a 35 ms one-shot.
        private void Vibrate()
        {
            if (Time.time - lastVibrateAt < 0.15f) return;
            lastVibrateAt = Time.time;
#if UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                using (var version = new AndroidJavaClass("android.os.Build$VERSION"))
                using (var unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                using (var activity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity"))
                using (var service = activity.Call<AndroidJavaObject>("getSystemService", "vibrator"))
                {
                    if (service == null) { Handheld.Vibrate(); return; }
                    if (version.GetStatic<int>("SDK_INT") >= 26)
                    {
                        using (var effect = new AndroidJavaClass("android.os.VibrationEffect"))
                        using (var oneShot = effect.CallStatic<AndroidJavaObject>("createOneShot", 35L, -1))
                        {
                            service.Call("vibrate", oneShot);
                        }
                    }
                    else
                    {
                        service.Call("vibrate", 35L);
                    }
                }
            }
            catch
            {
                Handheld.Vibrate();
            }
#else
            Handheld.Vibrate();
#endif
        }

        private void UpdateHud()
        {
            var stats = sim.PlayerStats();
            hpBar.fillAmount = Mathf.Clamp01(sim.PlayerHp / stats.maxHp);
            int hpShown = Mathf.Max(0, Mathf.CeilToInt(sim.PlayerHp));
            int hpMax = Mathf.RoundToInt(stats.maxHp);
            if (hpShown != hudHpShown || hpMax != hudHpMaxShown)
            {
                hudHpShown = hpShown;
                hudHpMaxShown = hpMax;
                hpText.text = hpShown + " / " + hpMax;
            }
            xpBar.fillAmount = Mathf.Clamp01((float)sim.Xp / Math.Max(1, sim.XpNext));
            if (hudLevelShown != sim.Level)
            {
                hudLevelShown = sim.Level;
                levelText.text = T("level") + " " + sim.Level;
            }
            float remain = sim.Infinite ? sim.Time : Mathf.Max(0f, sim.Area.nightLength - sim.Time);
            string eventSuffix = sim.FogTimer > 0f ? " · " + T("eventFog") : sim.MeteorTimer > 0f ? " · " + T("eventMeteor") : "";
            int timeShown = (int)remain;
            if (timeShown != hudTimeShown || eventSuffix != hudEventSuffix)
            {
                hudTimeShown = timeShown;
                hudEventSuffix = eventSuffix;
                timerText.text = FormatTime(timeShown) + eventSuffix;
            }
            Enemy boss = null;
            foreach (var e in sim.Enemies) if (e.type == "boss") { boss = e; break; }
            if (bossBarRoot != null)
            {
                bossBarRoot.SetActive(boss != null);
                if (boss != null && bossBar != null) bossBar.fillAmount = Mathf.Clamp01(boss.hp / boss.maxHp);
                if (boss != null && bossLabel != null)
                {
                    string bossText = "BOSS · " + T(string.IsNullOrEmpty(sim.Area.nameKey) ? sim.Area.id : sim.Area.nameKey);
                    if (bossLabel.text != bossText) bossLabel.text = bossText;
                }
            }
            if (bossBanner != null && bossBannerTime > 0f)
            {
                bossBannerTime -= Time.deltaTime;
                var bc = bossBanner.color;
                bc.a = Mathf.Clamp01(bossBannerTime / 0.6f);
                bossBanner.color = bc;
                if (bossBannerTime <= 0f) bossBanner.gameObject.SetActive(false);
            }
            fpsAccum += Time.deltaTime;
            fpsFrames++;
            if (fpsAccum >= 0.5f && fpsText != null)
            {
                fpsText.text = $"{Mathf.RoundToInt(fpsFrames / fpsAccum)} FPS";
                fpsFrames = 0;
                fpsAccum = 0f;
            }
            if (hudKillsShown != sim.Kills)
            {
                hudKillsShown = sim.Kills;
                killText.text = T("kills") + ": " + sim.Kills;
            }
            int hundreds = sim.Kills / 100;
            if (hundreds > lastKillHundred) { lastKillHundred = hundreds; ShowBossBanner($"{hundreds * 100} {T("kills")}", new Color(0.49f, 0.90f, 0.53f)); }
            if (hudCoinsShown != sim.RunCoins)
            {
                hudCoinsShown = sim.RunCoins;
                coinText.text = sim.RunCoins.ToString();
            }
            if (sim.RunCoins > lastCoinsView)
            {
                lastCoinsView = sim.RunCoins;
                SpawnBurst(ToWorld(sim.PlayerX, sim.PlayerY), new Color(1f, 0.85f, 0.3f), 4, 1.4f);
                sound.Play(1320f, 0.06f, 0.1f);
            }
            else if (sim.RunCoins < lastCoinsView) lastCoinsView = sim.RunCoins;
            manaBar.fillAmount = sim.Mana / 100f;
            int manaShown = Mathf.FloorToInt(sim.Mana);
            if (hudManaShown != manaShown)
            {
                hudManaShown = manaShown;
                manaText.text = sim.Mana >= 100f ? T("ultimateReady") : T("mana") + " " + manaShown + "%";
            }
            if (sim.PlayerHp > 0f && sim.PlayerHp < stats.maxHp * 0.25f && Time.time - lastBeatAt > 0.95f)
            {
                lastBeatAt = Time.time;
                sound.Heartbeat();
            }
            if (fadeImage != null && fadeImage.gameObject.activeSelf)
            {
                fadeAlpha = Mathf.Max(0f, fadeAlpha - Time.deltaTime * 2.2f);
                fadeImage.color = new Color(0f, 0f, 0f, fadeAlpha);
                if (fadeAlpha <= 0f) fadeImage.gameObject.SetActive(false);
            }
            if (sim.PlayerHp < lastHpView - 0.5f)
            {
                hurtFlash = Mathf.Min(1f, hurtFlash + 0.55f);
                if (save.settings.vibration) Vibrate();
                shakeMag = Mathf.Max(shakeMag, 0.3f);
            }
            else if (sim.PlayerHp > lastHpView + 4f)
            {
                var healPos = ToWorld(sim.PlayerX, sim.PlayerY);
                SpawnBurst(healPos, new Color(0.5f, 1f, 0.55f), 10, 2.2f);
                SpawnRise(healPos, new Color(0.5f, 1f, 0.55f), 6);
            }
            lastHpView = sim.PlayerHp;
            hurtFlash = Mathf.Max(0f, hurtFlash - Time.deltaTime * 1.6f);
            if (hurtVignette != null)
            {
                float lowHp = sim.PlayerHp < stats.maxHp * 0.3f ? 0.16f + 0.1f * Mathf.Sin(Time.time * 6f) : 0f;
                float alpha = Mathf.Min(0.75f, hurtFlash * 0.55f + lowHp);
                var hc = hurtVignette.color;
                hc.a = alpha;
                hurtVignette.color = hc;
            }
            if (dashButton != null)
            {
                dashButton.interactable = sim.dashCd <= 0f && save.settings.dashEnabled;
                var label = dashButton.GetComponentInChildren<Text>();
                if (label != null) label.text = sim.dashCd > 0f ? $"{T("dash")} {sim.dashCd:0.0}" : T("dash");
                bool dashReadyNow = sim.dashCd <= 0f && save.settings.dashEnabled;
                if (dashReadyNow && !dashWasReady) sound.Click();
                dashWasReady = dashReadyNow;
                var dashImg = dashButton.GetComponent<Image>();
                if (dashImg != null) dashImg.color = !save.settings.dashEnabled ? new Color(0.25f, 0.25f, 0.3f) : sim.dashCd <= 0f ? UiFactory.Cyan : UiFactory.ButtonBg;
            }
            if (ultButton != null)
            {
                ultButton.interactable = sim.Mana >= 100f;
                var img = ultButton.GetComponent<Image>();
                if (img != null)
                {
                    if (sim.Mana >= 100f)
                    {
                        float pulse = 0.82f + 0.18f * Mathf.Sin(Time.time * 6f);
                        var readyCol = UiFactory.Cyan;
                        img.color = new Color(Mathf.Min(1f, readyCol.r * pulse + 0.12f), Mathf.Min(1f, readyCol.g * pulse + 0.12f), Mathf.Min(1f, readyCol.b * pulse + 0.12f));
                    }
                    else img.color = UiFactory.ButtonBg;
                }
                var ultLabel = ultButton.GetComponentInChildren<Text>();
                if (ultLabel != null) ultLabel.text = sim.Mana >= 100f ? T("ultimate") : $"{T("ultimate")} {Mathf.Floor(sim.Mana)}%";
                bool ultReadyNow = sim.Mana >= 100f;
                if (ultReadyNow && !ultWasReady) sound.Pickup();
                ultWasReady = ultReadyNow;
            }
            if (weaponText != null)
            {
                string sig = "";
                foreach (var w in sim.Weapons) sig += w.id + ":" + w.level + ":" + (w.evolved ? 1 : 0) + ";";
                if (sig != weaponSig)
                {
                    weaponSig = sig;
                    var parts = new List<string>();
                    foreach (var w in sim.Weapons) parts.Add($"{T("w_" + w.id)} Lv{w.level}{(w.evolved ? " +" : "")}");
                    weaponText.text = string.Join(" · ", parts);
                    if (weaponIconsRoot != null)
                    {
                        var staleIcons = new List<GameObject>();
                        foreach (Transform child in weaponIconsRoot)
                            if (child.name == "WeaponIcon") staleIcons.Add(child.gameObject);
                        foreach (var stale in staleIcons) Destroy(stale);
                        int iconIndex = 0;
                        foreach (var w in sim.Weapons)
                        {
                            var wd = db.Weapon(w.id);
                            if (wd == null) continue;
                            var iconGo = new GameObject("WeaponIcon");
                            iconGo.transform.SetParent(weaponIconsRoot, false);
                            var iconImg = iconGo.AddComponent<Image>();
                            iconImg.sprite = SpriteFactory.ElementSprite(sprites, wd.element);
                            iconImg.color = ElementColor(wd.element);
                            iconImg.raycastTarget = false;
                            iconImg.rectTransform.anchorMin = new Vector2(0f, 1f);
                            iconImg.rectTransform.anchorMax = new Vector2(0f, 1f);
                            iconImg.rectTransform.pivot = new Vector2(0f, 1f);
                            iconImg.rectTransform.anchoredPosition = new Vector2(iconIndex * 34f, -4f);
                            iconImg.rectTransform.sizeDelta = new Vector2(30f, 30f);
                            iconIndex++;
                        }
                    }
                }
            }
        }

        private static string FormatTime(int sec)
        {
            return $"{sec / 60:00}:{sec % 60:00}";
        }

        private void HandleStateOverlays()
        {
            if (sim.State == SimState.LevelUp)
            {
                if (!save.tutorialDone)
                {
                    save.tutorialDone = true;
                    SaveSystem.Persist(save);
                }
                ShowLevelUp();
            }
            else if (sim.State == SimState.Chest) ShowRelicSheet();
            else if (sim.State == SimState.Blessing) ShowBlessing();
            else if (sim.State == SimState.Kurnia) ShowKurnia();
            else if (sim.State == SimState.Won || sim.State == SimState.Lost) ShowResult();
        }

        private void ClearChildren(GameObject root)
        {
            foreach (Transform child in root.transform) Destroy(child.gameObject);
        }

        private void ShowCards(string title, List<Card> cards, string footerLabel, System.Action footerAction)
        {
            ClearChildren(cardsRoot);
            cardsRoot.SetActive(true);
            var box = UiFactory.CenterPanel(cardsRoot.transform, "Box", 1100f, 500f);
            var list = UiFactory.VerticalList(box.transform);
            var titleText = UiFactory.MakeText(list.transform, title, 40, UiFactory.Gold);
            titleText.GetComponent<LayoutElement>().preferredHeight = 60f;
            var rowGo = new GameObject("Row");
            rowGo.transform.SetParent(list.transform, false);
            var row = rowGo.AddComponent<HorizontalLayoutGroup>();
            row.spacing = 14f;
            rowGo.AddComponent<LayoutElement>().preferredHeight = 220f;
            foreach (var card in cards)
            {
                var captured = card;
                var btn = UiFactory.MakeButton(rowGo.transform, CardTitle(captured) + "\n" + CardDesc(captured), () =>
                {
                    sim.ApplyChoice(captured);
                    cardsRoot.SetActive(false);
                    shownChoicesRef = null;
                }, 300f);
                btn.GetComponent<LayoutElement>().preferredWidth = 330f;
                var iconGo = new GameObject("CardIcon");
                iconGo.transform.SetParent(btn.transform, false);
                var iconImg = iconGo.AddComponent<Image>();
                iconImg.sprite = CardIcon(captured);
                iconImg.color = CardIconColor(captured);
                var btnImg = btn.GetComponent<Image>();
                if (btnImg != null) btnImg.color = Color.Lerp(UiFactory.ButtonBg, CardIconColor(captured), 0.35f);
                iconImg.raycastTarget = false;
                iconImg.rectTransform.anchorMin = new Vector2(0f, 1f);
                iconImg.rectTransform.anchorMax = new Vector2(0f, 1f);
                iconImg.rectTransform.pivot = new Vector2(0.5f, 0.5f);
                iconImg.rectTransform.anchoredPosition = new Vector2(44f, -44f);
                iconImg.rectTransform.sizeDelta = new Vector2(56f, 56f);
            }
            if (!string.IsNullOrEmpty(footerLabel) && footerAction != null)
                UiFactory.MakeButton(list.transform, footerLabel, footerAction, 60f);
            var footRow = new GameObject("FootRow");
            footRow.transform.SetParent(list.transform, false);
            var footLayout = footRow.AddComponent<HorizontalLayoutGroup>();
            footLayout.spacing = 12f;
            footRow.AddComponent<LayoutElement>().preferredHeight = 64f;
            UiFactory.MakeButton(footRow.transform, $"{T("reroll")} ({sim.RerollLeft})", () =>
            {
                if (sim.RerollChoices()) { shownChoicesRef = null; ShowLevelUp(); }
            }, 60f);
            UiFactory.MakeButton(footRow.transform, $"{T("skip")} ({sim.SkipLeft})", () =>
            {
                if (sim.SkipChoices()) cardsRoot.SetActive(false);
            }, 60f);
            void _unused() { }
            _unused();
        }

        private Color CardIconColor(Card card)
        {
            if (card.kind == "passive" || card.kind == "heal" || card.kind == "blessing") return Color.white;
            string weaponId = card.kind == "fusion" ? card.aId : card.weapon;
            var wd = weaponId != null ? db.Weapon(weaponId) : null;
            ElementId el = wd != null ? wd.element : card.fusionElement;
            return ElementColor(el);
        }

        private Sprite CardIcon(Card card)
        {
            if (sprites == null) return null;
            if (card.kind == "passive") return SpriteFactory.PassiveIcon(sprites, card.passive);
            if (card.kind == "heal") return SpriteFactory.PassiveIcon(sprites, "ironHeart");
            if (card.kind == "modifier") return SpriteFactory.ElementSprite(sprites, ElementId.Light);
            if (card.kind == "blessing") return SpriteFactory.PassiveIcon(sprites, "wisdomOrb");
            string weaponId = card.kind == "fusion" ? card.aId : card.weapon;
            var wd = weaponId != null ? db.Weapon(weaponId) : null;
            ElementId el = wd != null ? wd.element : card.fusionElement;
            return SpriteFactory.ElementSprite(sprites, el);
        }

        private string CardTitle(Card card)
        {
            switch (card.kind)
            {
                case "weaponNew": return T("weaponNew") + ": " + T("w_" + card.weapon);
                case "weaponUp": return T("weaponUp") + ": " + T("w_" + card.weapon);
                case "passive": return T("passive") + ": " + T("p_" + card.passive);
                case "evolution":
                    var wd = db.Weapon(card.weapon);
                    return T("evolution") + ": " + (wd != null ? T(wd.evolutionKey) : card.weapon);
                case "fusion": return T("fusion") + ": " + T("fusion_" + card.fusionElement.ToString());
                case "heal": return T("healCard");
                case "blessing": return BlessingName(card.blessingId);
                case "modifier": return T("mod_" + card.modifier) + ": " + T("w_" + card.weapon);
                case "kurniaCharge": return T("kurniaCharge");
                default: return card.kind;
            }
        }

        private string BlessingName(string id)
        {
            bool en = Localization.CurrentLang == "en";
            switch (id)
            {
                case "blessSpeed": return en ? "Dawn Step" : "Langkah Fajar";
                case "blessDamage": return en ? "Dawn Flame" : "Api Fajar";
                default: return en ? "Dawn Bloom" : "Bunga Fajar";
            }
        }

        private string CardDesc(Card card)
        {
            if (card.kind == "weaponNew" || card.kind == "weaponUp")
            {
                var wd = db.Weapon(card.weapon);
                if (wd == null) return "";
                var owned = sim.Weapons.Find(w => w.id == card.weapon);
                int lv = owned != null ? owned.level : 1;
                int nextLv = card.kind == "weaponUp" ? Math.Min(8, lv + 1) : 1;
                float dmg = wd.damage * (1f + 0.24f * (nextLv - 1));
                return $"{T("el_" + ElementKey(wd.element))} · Lv {lv} -> {nextLv} · DMG {dmg:0} · CD {wd.cooldown:0.0}s";
            }
            if (card.kind == "passive") return PassiveDesc(card.passive);
            if (card.kind == "heal") return T("healCardDesc");
            if (card.kind == "evolution")
            {
                var wd = db.Weapon(card.weapon);
                return wd != null ? T("w_" + card.weapon) + " -> " + T(wd.evolutionKey) : "";
            }
            if (card.kind == "fusion") return $"{T("w_" + card.aId)} + {T("w_" + card.bId)}";
            if (card.kind == "blessing") return "60s";
            if (card.kind == "kurniaCharge") return T("kurniaChargeDesc");
            if (card.kind == "modifier")
            {
                switch (card.modifier)
                {
                    case "pierce": return "+1 pierce";
                    case "extra": return "+1 projectile";
                    case "damage": return "+15 percent weapon damage";
                    case "area": return "+12 percent weapon area";
                    case "rapid": return "Faster weapon cooldown";
                    case "bounce": return "+1 bounce to the next target";
                    default: return "";
                }
            }
            return "";
        }

        private string ElementKey(ElementId element)
        {
            return element.ToString().ToLowerInvariant();
        }

        private string PassiveDesc(string id)
        {
            bool en = Localization.CurrentLang == "en";
            var table = en
                ? new Dictionary<string, string> { { "ironHeart", "+20 max HP per level" }, { "windBoots", "+8 percent speed" }, { "magnetStone", "+30 percent magnet" }, { "fireGauntlet", "+10 percent damage" }, { "hourglass", "-8 percent cooldown" }, { "moonArmor", "+1 armor" }, { "dawnLeaf", "+0.4 regen" }, { "runeMirror", "+12 percent area" }, { "oldCrystal", "+15 percent duration" }, { "twinEcho", "+1 projectile" }, { "critStone", "+5 percent crit chance" }, { "bloodChalice", "+1 percent lifesteal" }, { "wisdomOrb", "+8 percent XP" }, { "critCharm", "+0.15 crit damage" } }
                : new Dictionary<string, string> { { "ironHeart", "+20 HP maksimum per level" }, { "windBoots", "+8 persen kecepatan" }, { "magnetStone", "+30 persen magnet" }, { "fireGauntlet", "+10 persen damage" }, { "hourglass", "-8 persen cooldown" }, { "moonArmor", "+1 armor" }, { "dawnLeaf", "+0,4 regen" }, { "runeMirror", "+12 persen area" }, { "oldCrystal", "+15 persen durasi" }, { "twinEcho", "+1 proyektil" }, { "critStone", "+5 persen peluang kritis" }, { "bloodChalice", "+1 persen lifesteal" }, { "wisdomOrb", "+8 persen XP" }, { "critCharm", "+0.15 damage kritis" } };
            return table.TryGetValue(id, out var v) ? v : "";
        }

        private void ShowLevelUp()
        {
            if (shownChoicesRef == sim.PendingChoices) return;
            shownChoicesRef = sim.PendingChoices;
            sound.LevelUp();
            ShowCards(T("chooseUpgrade"), sim.PendingChoices, null, null);
        }

        private void ShowKurnia()
        {
            if (shownChoicesRef == sim.PendingKurnia) return;
            shownChoicesRef = sim.PendingKurnia;
            sound.LevelUp();
            ShowCards(T("kurniaTitle"), sim.PendingKurnia, null, null);
        }

        private void ShowBlessing()
        {
            if (shownChoicesRef == sim.PendingChoices) return;
            shownChoicesRef = sim.PendingChoices;
            ShowCards(T("blessingTitle"), sim.PendingChoices, null, null);
        }

        private void ShowRelicSheet()
        {
            string relicSig = "";
            foreach (var r in sim.PendingRelics) relicSig += r.id + ":" + r.grade + ";";
            if (shownRelicsRef as string == relicSig) return;
            shownRelicsRef = relicSig;
            ClearChildren(cardsRoot);
            cardsRoot.SetActive(true);
            var box = UiFactory.CenterPanel(cardsRoot.transform, "Box", 1100f, 500f);
            var list = UiFactory.VerticalList(box.transform);
            var titleText = UiFactory.MakeText(list.transform, T("chooseRelic"), 40, UiFactory.Gold);
            titleText.GetComponent<LayoutElement>().preferredHeight = 60f;
            var rowGo = new GameObject("Row");
            rowGo.transform.SetParent(list.transform, false);
            var row = rowGo.AddComponent<HorizontalLayoutGroup>();
            row.spacing = 14f;
            rowGo.AddComponent<LayoutElement>().preferredHeight = 220f;
            for (int i = 0; i < sim.PendingRelics.Count; i++)
            {
                int index = i;
                var relic = sim.PendingRelics[i];
                var btn = UiFactory.MakeButton(rowGo.transform, $"{T("grade_" + relic.grade)}\n{T("relic_" + relic.id)}", () =>
                {
                    sim.ChooseRelic(index);
                    cardsRoot.SetActive(false);
                    shownRelicsRef = null;
                }, 300f);
                btn.GetComponent<LayoutElement>().preferredWidth = 330f;
                var relicIconGo = new GameObject("RelicIcon");
                relicIconGo.transform.SetParent(btn.transform, false);
                var relicIconImg = relicIconGo.AddComponent<Image>();
                relicIconImg.sprite = SpriteFactory.RelicIcon(sprites, relic.id);
                relicIconImg.raycastTarget = false;
                relicIconImg.rectTransform.anchorMin = new Vector2(0f, 1f);
                relicIconImg.rectTransform.anchorMax = new Vector2(0f, 1f);
                relicIconImg.rectTransform.pivot = new Vector2(0.5f, 0.5f);
                relicIconImg.rectTransform.anchoredPosition = new Vector2(44f, -44f);
                relicIconImg.rectTransform.sizeDelta = new Vector2(56f, 56f);
            }
            var footRow = new GameObject("FootRow");
            footRow.transform.SetParent(list.transform, false);
            var footLayout = footRow.AddComponent<HorizontalLayoutGroup>();
            footLayout.spacing = 12f;
            footRow.AddComponent<LayoutElement>().preferredHeight = 64f;
            UiFactory.MakeButton(footRow.transform, $"{T("rerollRelic")} ({sim.RunCoins})", () =>
            {
                if (sim.RerollRelics()) { shownRelicsRef = null; ShowRelicSheet(); }
            }, 60f);
            UiFactory.MakeButton(footRow.transform, T("takeCoins"), () =>
            {
                sim.RunCoins += 50;
                sim.PendingRelics.Clear();
                sim.State = SimState.Running;
                cardsRoot.SetActive(false);
                shownRelicsRef = null;
            }, 60f);
        }

        private void ShowMerchant()
        {
            if (merchantOpen) return;
            merchantOpen = true;
            sim.Pause();
            ClearChildren(merchantRoot);
            merchantRoot.SetActive(true);
            var box = UiFactory.CenterPanel(merchantRoot.transform, "Box", 720f, 640f);
            var list = UiFactory.VerticalList(box.transform);
            var title = UiFactory.MakeText(list.transform, $"{T("merchantTitle")} ({sim.RunCoins})", 36, UiFactory.Gold);
            title.GetComponent<LayoutElement>().preferredHeight = 56f;
            var items = new[] { "healFull", "magnetAll", "bombClear", "relicRandom" };
            foreach (var itemId in items)
            {
                int price = GameSim.MerchantPrice(itemId);
                string labelKey = itemId == "healFull" ? "heartsFull" : itemId == "magnetAll" ? "magnetAll" : itemId == "bombClear" ? "bombClear" : "relicRandom";
                var btn = UiFactory.MakeButton(list.transform, $"{T(labelKey)} · {price}", () =>
                {
                    if (sim.BuyMerchant(itemId)) { sound.Pickup(); merchantOpen = false; merchantRoot.SetActive(false); ShowMerchant(); }
                }, 60f);
                btn.interactable = sim.RunCoins >= price;
                var merchantIconGo = new GameObject("MerchantIcon");
                merchantIconGo.transform.SetParent(btn.transform, false);
                var merchantIconImg = merchantIconGo.AddComponent<Image>();
                merchantIconImg.sprite = itemId == "healFull" ? SpriteFactory.PassiveIcon(sprites, "ironHeart") : itemId == "magnetAll" ? SpriteFactory.PassiveIcon(sprites, "magnetStone") : itemId == "bombClear" ? SpriteFactory.RelicIcon(sprites, "killExplode") : SpriteFactory.RelicIcon(sprites, "manaHarvest");
                merchantIconImg.raycastTarget = false;
                merchantIconImg.rectTransform.anchorMin = new Vector2(0f, 0.5f);
                merchantIconImg.rectTransform.anchorMax = new Vector2(0f, 0.5f);
                merchantIconImg.rectTransform.pivot = new Vector2(0.5f, 0.5f);
                merchantIconImg.rectTransform.anchoredPosition = new Vector2(38f, 0f);
                merchantIconImg.rectTransform.sizeDelta = new Vector2(40f, 40f);
                var merchantBtnText = btn.GetComponentInChildren<Text>();
                if (merchantBtnText != null) merchantBtnText.rectTransform.offsetMin = new Vector2(64f, merchantBtnText.rectTransform.offsetMin.y);
            }
            UiFactory.MakeButton(list.transform, T("merchantLeave"), CloseMerchant, 60f);
        }

        private void CloseMerchant()
        {
            merchantOpen = false;
            merchantRoot.SetActive(false);
            ClearChildren(merchantRoot);
            if (sim.State == SimState.Paused) sim.Resume();
        }

        private void TogglePause()
        {
            if (sim == null) return;
            if (sim.State == SimState.Running)
            {
                sim.Pause();
                ClearChildren(pauseRoot);
                pauseRoot.SetActive(true);
                var box = UiFactory.CenterPanel(pauseRoot.transform, "Box", 620f, 420f);
                var list = UiFactory.VerticalList(box.transform);
                var title = UiFactory.MakeText(list.transform, T("pause"), 40, UiFactory.Gold);
                title.GetComponent<LayoutElement>().preferredHeight = 60f;
                var pausePortraitGo = new GameObject("PausePortrait");
                pausePortraitGo.transform.SetParent(list.transform, false);
                pausePortraitGo.AddComponent<LayoutElement>().preferredHeight = 100f;
                var pausePortraitImg = pausePortraitGo.AddComponent<Image>();
                pausePortraitImg.sprite = SpriteFactory.ForCharacter(sprites, SessionConfig.CharacterId);
                pausePortraitImg.preserveAspect = true;
                pausePortraitImg.raycastTarget = false;
                var pauseStats = UiFactory.MakeText(list.transform, $"Lv{sim.Level} · {T("kills")} {sim.Kills} · {Mathf.Ceil(sim.PlayerHp)} HP", 24, UiFactory.TextWhite);
                pauseStats.GetComponent<LayoutElement>().preferredHeight = 40f;
                UiFactory.MakeButton(list.transform, T("resume"), () => { sim.Resume(); pauseRoot.SetActive(false); }, 64f);
                UiFactory.MakeButton(list.transform, T("quitToMenu"), () => { pauseRoot.SetActive(false); FinishToMenu(); }, 64f);
            }
            else if (sim.State == SimState.Paused && !merchantOpen)
            {
                sim.Resume();
                pauseRoot.SetActive(false);
            }
        }

        private void ApplyResultsDelta(SimResult results)
        {
            if (appliedBase == null) appliedBase = new SimResult();
            save.coins += Math.Max(0, results.coins - appliedBase.coins);
            save.researchPoints += Math.Max(0, results.researchPoints - appliedBase.researchPoints);
            save.classPoints += Math.Max(0, results.classPoints - appliedBase.classPoints);
            save.totalKills += Math.Max(0, results.kills - appliedBase.kills);
            foreach (var j in results.journal) if (!save.journal.Contains(j)) save.journal.Add(j);
            foreach (var b in results.bookSeen) if (!save.bookSeen.Contains(b)) save.bookSeen.Add(b);
            if (results.won && appliedBase.won == false)
            {
                if (!save.areasCleared.Contains(results.area)) save.areasCleared.Add(results.area);
                save.totalWins += 1;
            }
            int best = save.areaBest.TryGetValue(results.area, out int bv) ? bv : 0;
            if (results.timeSurvived > best) save.areaBest[results.area] = results.timeSurvived;
            appliedBase = results;
            SaveSystem.Persist(save);
        }

        private void ShowResult()
        {
            if (resultApplied && resultRoot.activeSelf) return;
            resultApplied = true;
            var results = sim.Results();
            ApplyResultsDelta(results);
            save.totalRuns += 1;
            SaveSystem.Persist(save);
            SaveSystem.ClearRestore();

            ClearChildren(resultRoot);
            resultRoot.SetActive(true);
            var box = UiFactory.CenterPanel(resultRoot.transform, "Box", 720f, 700f);
            var list = UiFactory.VerticalList(box.transform);
            var portraitGo = new GameObject("ResultPortrait");
            portraitGo.transform.SetParent(list.transform, false);
            portraitGo.AddComponent<LayoutElement>().preferredHeight = 120f;
            var portraitImg = portraitGo.AddComponent<Image>();
            portraitImg.sprite = SpriteFactory.ForCharacter(sprites, SessionConfig.CharacterId);
            portraitImg.preserveAspect = true;
            portraitImg.raycastTarget = false;
            var title = UiFactory.MakeText(list.transform, results.won ? T("victory") : T("defeat"), 38, results.won ? UiFactory.Gold : new Color(0.95f, 0.45f, 0.45f));
            title.GetComponent<LayoutElement>().preferredHeight = 64f;
            if (!results.won)
            {
                string cause = string.IsNullOrEmpty(sim.DeathCause) ? "unknown" : sim.DeathCause;
                var causeText = UiFactory.MakeText(list.transform, T("deadBy_" + cause), 26, new Color(0.85f, 0.75f, 0.85f), TextAnchor.MiddleCenter);
                causeText.GetComponent<LayoutElement>().preferredHeight = 40f;
            }
            foreach (var pair in new[]
            {
                (T("level"), results.level.ToString()),
                (T("kills"), results.kills.ToString()),
                (T("resultCoins"), results.coins.ToString()),
                (T("resultResearch"), results.researchPoints.ToString()),
                (T("resultClass"), results.classPoints.ToString()),
                (T("time"), FormatTime(results.timeSurvived)),
                (T("seedLabel"), results.seed.ToString()),
            })
            {
                var row = UiFactory.MakeText(list.transform, $"{pair.Item1}: {pair.Item2}", 28, UiFactory.TextWhite, TextAnchor.MiddleCenter);
                row.GetComponent<LayoutElement>().preferredHeight = 44f;
            }
            if (results.won)
            {
                UiFactory.MakeButton(list.transform, T("continueInfinite"), () =>
                {
                    if (sim.ContinueInfinite()) { resultRoot.SetActive(false); resultApplied = false; }
                }, 64f);
            }
            UiFactory.MakeButton(list.transform, T("toMenu"), FinishToMenu, 64f);
        }

        private void FinishToMenu()
        {
            if (musicSourceA != null) musicSourceA.Stop();
            if (musicSourceB != null) musicSourceB.Stop();
            if (sim != null) ApplyResultsDelta(sim.Results());
            SaveSystem.ClearRestore();
            SceneManager.LoadScene("MainMenu");
        }

        private void WriteRestorePoint()
        {
            if (sim == null) return;
            var snap = new RestoreSnapshot
            {
                character = sim.Character.id,
                area = sim.Area.id,
                trial = sim.Trial.id,
                seed = sim.Seed,
                time = sim.Time,
                level = sim.Level,
                xp = sim.Xp,
                kills = sim.Kills,
                mana = (int)sim.Mana,
                runCoins = sim.RunCoins,
                hp = sim.PlayerHp,
                x = sim.PlayerX,
                y = sim.PlayerY,
                bossSpawned = sim.BossSpawned,
                bossDefeated = sim.BossDefeated,
                finalWaveSpawned = sim.FinalWaveSpawned,
                elitesSpawned = new List<string>(sim.elitesSpawned).ToArray(),
            };
            var weapons = new List<RestoreWeapon>();
            foreach (var w in sim.Weapons) weapons.Add(new RestoreWeapon { id = w.id, level = w.level, evolved = w.evolved });
            snap.weapons = weapons.ToArray();
            var pIds = new List<string>();
            var pLevels = new List<int>();
            foreach (var kv in sim.Passives) { pIds.Add(kv.Key); pLevels.Add(kv.Value); }
            snap.passiveIds = pIds.ToArray();
            snap.passiveLevels = pLevels.ToArray();
            var relics = new List<RestoreRelic>();
            foreach (var r in sim.Relics) relics.Add(new RestoreRelic { id = r.id, grade = r.grade });
            snap.relics = relics.ToArray();
            SaveSystem.WriteRestore(JsonUtility.ToJson(snap));
        }

        private void OnApplicationPause(bool paused)
        {
            if (paused && sim != null && sim.State == SimState.Running)
            {
                WriteRestorePoint();
                TogglePause();
            }
        }

        private void OnApplicationQuit()
        {
            if (sim != null && sim.State == SimState.Running) WriteRestorePoint();
        }
    }

}
