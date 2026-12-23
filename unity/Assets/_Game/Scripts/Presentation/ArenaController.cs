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
    // Arena scene controller: owns the sim, syncs pooled sprite views to it,
    // drives HUD and card overlays, writes restore points, and applies results.
    public sealed partial class ArenaController : MonoBehaviour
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
        private readonly Dictionary<int, GameObject> auraViews = new Dictionary<int, GameObject>();
        private readonly Dictionary<int, SpriteRenderer> auraSrs = new Dictionary<int, SpriteRenderer>();
        private readonly List<Enemy> scratchElites = new List<Enemy>();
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
        private Text tutorialText;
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
        private AudioSource musicSourceC;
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
            musicSourceC = gameObject.AddComponent<AudioSource>();
            musicSourceC.clip = MakeBeatClip();
            musicSourceC.loop = true;
            musicSourceC.volume = 0f;
            musicSourceC.Play();
        }

        private AudioClip MakeBeatClip()
        {
            int rate = 22050;
            int samples = rate;
            var clip = AudioClip.Create("nocxur_beat", samples, 1, rate, false);
            var data = new float[samples];
            for (int i = 0; i < samples; i++)
            {
                float t = i / (float)rate;
                float kick = Mathf.Sin(2f * Mathf.PI * 75f * t) * Mathf.Exp(-t * 25f) * 0.5f;
                float tt = t - 0.5f;
                float tick = tt > 0f ? Mathf.Sin(2f * Mathf.PI * 1600f * tt) * Mathf.Exp(-tt * 60f) * 0.15f : 0f;
                data[i] = kick + tick;
            }
            clip.SetData(data, 0);
            return clip;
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
            if (musicSourceC != null) musicSourceC.volume = sim.Time >= 300f ? (bossNow ? 0.09f : 0.05f) * save.settings.musicVol : 0f;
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
                else if (entry.StartsWith("reaction:")) sound.Pickup();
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
