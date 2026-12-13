using System.Collections.Generic;
using UnityEngine;

namespace Nocxur.Presentation
{
    // All sprites are generated from tiny pixel maps at runtime, mirroring the
    // web build. Textures use Point filtering so pixels stayA crisp.
    public static class SpriteFactory
    {
        private static readonly string[] PlayerMap =
        {
            "....KKKK....",
            "...KCCCCK...",
            "..KCCCCCCK..",
            "..CFFFFFCC..",
            "..CFeFFeFC..",
            "...CCCCCC...",
            "..KBBBBBBK..",
            ".KBBBBBBBBK.",
            ".KBBKBBKBBK.",
            "...B.BB.B...",
            "...B.BB.B...",
            "..DD.DD.DD..",
        };

        private static readonly string[] ShadowMap =
        {
            "...KKKKKK...",
            "..KDDDDDDK..",
            ".KDDDDDDDDK.",
            ".KDeDDDD eDK.",
            ".KDDDDDDDDK.",
            ".KDDDwwDDDK.",
            "..KDDDDDDK..",
            "..KD.DD.DK..",
            "...D.DD.D...",
            "...D....D...",
        };

        private static readonly string[] BatMap =
        {
            "K..........K",
            "KK..KKKK..KK",
            ".KKKBBBBKKK.",
            "..KBBeBBeBK..",
            "...KBBBBBK...",
            "....K.B.K....",
            "...K.K.K.K...",
        };

        private static readonly string[] GolemMap =
        {
            "..KKKKKKKK..",
            ".KDDDDDDDDK.",
            ".KDeDDDD eDK.",
            "KDDDDDDDDDDK",
            "KDDKDDDDKDDK",
            "KDDDwwwwDDDK",
            ".KDDDDDDDDK.",
            "..KDDKKDDK..",
            "..KD.KK.DK..",
            "..D..KK..D..",
        };

        private static readonly string[] ArcherMap =
        {
            "....KKK.....",
            "...KHHHK....",
            "..KHFeHFHK..",
            "..KHeFFeHK..",
            "...KHHHHK...",
            "..KBBBBBBK.Y",
            ".KBBBBBBBK.Y",
            ".KBKBBBKBBK.",
            "...B.BB.B.Y.",
            "...B.BB.B...",
        };

        private static readonly string[] ChargerMap =
        {
            ".K........K.",
            "..K.KKKK.K..",
            "..KDDDDDDK..",
            ".KDeDDDD eDK.",
            ".KDDDDDDDDK.",
            "..KDDwwDDK..",
            ".KDDDDDDDDK.",
            "KDDDKDDKDDDK",
            "...D.DD.D...",
            "..D..DD..D..",
        };

        private static readonly string[] BossMap =
        {
            "K....KKKKKK....K",
            ".K..KDDDDDDK..K.",
            "..KKDDDDDDDDKK..",
            ".KDDDeDDDD eDDDK.",
            ".KDDDDDDDDDDDDDK.",
            "KDDDDDwwwwwDDDDDK",
            "KDDKDDDDDDDDKDDDK",
            ".KDDDDDDDDDDDDDK.",
            ".KDDDKDDDDKDDDK..",
            "..KDD.DDDD.DDK...",
            "..KD..D..D..DK...",
            ".KD..D.DD.D..K...",
        };

        private static readonly string[] LanternMap =
        {
            "....KKKK....",
            "...K....K...",
            "..KKKKKKKK..",
            "..KGGGGGGK..",
            "..KGFFFGCK..",
            "..KGFFFGCK..",
            "..KFFFFFK...",
            "..KGGGGGK...",
            "...KKKKKK...",
            "....K..K....",
        };

        private static Color Hex(string hex)
        {
            return ColorUtility.TryParseHtmlString(hex, out var c) ? c : Color.magenta;
        }

        public static Sprite Make(string[] rows, Dictionary<char, string> paletteHex)
        {
            int h = rows.Length;
            int w = rows[0].Length;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp,
            };
            for (int y = 0; y < h; y++)
            {
                string row = rows[y];
                for (int x = 0; x < w; x++)
                {
                    char ch = row[x];
                    Color c = Color.clear;
                    if (ch != '.' && ch != ' ' && paletteHex.TryGetValue(ch, out var hex)) c = Hex(hex);
                    tex.SetPixel(x, h - 1 - y, c);
                }
            }
            tex.Apply();
            float ppu = 16f;
            return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), ppu);
        }

        private static Dictionary<char, string> Pal(params (char, string)[] entries)
        {
            var d = new Dictionary<char, string>();
            foreach (var (k, v) in entries) d[k] = v;
            return d;
        }

        public sealed class SpriteSet
        {
            public Sprite lira, brann, sefa, shadow, bat, golem, archer, charger, boss, lantern;
            public Sprite chest, potion;
            public readonly Dictionary<string, Sprite[]> animSide = new Dictionary<string, Sprite[]>();
            public readonly Dictionary<string, Sprite[]> animFront = new Dictionary<string, Sprite[]>();
            public bool cc0Loaded;
        }

        public static SpriteSet BuildAll()
        {
            var dark = new Dictionary<char, string> { ['K'] = "#14101f", ['F'] = "#f2c9a0", ['e'] = "#14101f", ['D'] = "#241a33" };
            var liraPal = new Dictionary<char, string>(dark) { ['C'] = "#5ee6e6", ['B'] = "#2b4a73" };
            var brannPal = new Dictionary<char, string>(dark) { ['C'] = "#f6c453", ['B'] = "#6e4a1f" };
            var sefaPal = new Dictionary<char, string>(dark) { ['C'] = "#b78cff", ['B'] = "#4a2b73" };
            var enemyPal = Pal(('K', "#0d0a18"), ('D', "#3b2d57"), ('e', "#ff5a6e"), ('w', "#8f7bb8"));
            var batPal = new Dictionary<char, string>(enemyPal) { ['B'] = "#5a4390" };
            var golemPal = new Dictionary<char, string>(enemyPal) { ['D'] = "#6e5a44", ['w'] = "#a8895e" };
            var archerPal = new Dictionary<char, string>(enemyPal) { ['D'] = "#3b2d57", ['H'] = "#2e5a3d", ['B'] = "#3d2b1f", ['F'] = "#f2c9a0", ['Y'] = "#d8c690" };
            var set = new SpriteSet
            {
                lira = Make(PlayerMap, liraPal),
                brann = Make(PlayerMap, brannPal),
                sefa = Make(PlayerMap, sefaPal),
                shadow = Make(ShadowMap, enemyPal),
                bat = Make(BatMap, batPal),
                golem = Make(GolemMap, golemPal),
                archer = Make(ArcherMap, archerPal),
                charger = Make(ChargerMap, enemyPal),
                boss = Make(BossMap, enemyPal),
                lantern = Make(LanternMap, Pal(('K', "#14101f"), ('G', "#5ee6e6"), ('F', "#ffd678"), ('C', "#5ee6e6"))),
            };
            // CC0 sprites (Kenney Tiny Dungeon) replace generated art when the
            // Resources/CC0 files are present, keeping the code generated maps
            // as fallback so the game still runs from an unsetup project.
            Sprite Cc0(string n) => Resources.Load<Sprite>("CC0/" + n);
            if (Cc0("player_lira") != null)
            {
                set.lira = Cc0("player_lira");
                set.brann = Cc0("player_brann") ?? set.brann;
                set.sefa = Cc0("player_sefa") ?? set.sefa;
                set.shadow = Cc0("enemy_shadow") ?? set.shadow;
                set.bat = Cc0("enemy_bat") ?? set.bat;
                set.golem = Cc0("enemy_golem") ?? set.golem;
                set.archer = Cc0("enemy_archer") ?? set.archer;
                set.charger = Cc0("enemy_charger") ?? set.charger;
                set.boss = Cc0("enemy_boss") ?? set.boss;
                set.lantern = Cc0("merchant") ?? set.lantern;
                set.chest = Cc0("chest");
                set.potion = Cc0("potion");
                set.cc0Loaded = true;
            }
            BuildSheetFrames(set);
            return set;
        }

        private static Sprite[] MakeFrames(Texture2D tex, int frameW, int rowTopY, int frames)
        {
            var result = new Sprite[frames];
            for (int i = 0; i < frames; i++)
            {
                float rectY = tex.height - rowTopY - frameW;
                result[i] = Sprite.Create(tex, new Rect(i * frameW, rectY, frameW, frameW), new Vector2(0.5f, 0.5f), 16f);
            }
            return result;
        }

        private static void BuildSheetFrames(SpriteSet set)
        {
            void AddSheet(string type, string resource, int frameW, int sideY, int frontY, int frames)
            {
                var tex = Resources.Load<Texture2D>("CC0/sheets/" + resource);
                if (tex == null) return;
                set.animSide[type] = MakeFrames(tex, frameW, sideY, frames);
                set.animFront[type] = MakeFrames(tex, frameW, frontY, frames);
            }
            AddSheet("shadow", "zombie", 16, 32, 64, 4);
            AddSheet("golem", "blue_zombie", 16, 32, 64, 4);
            AddSheet("eliteTank", "blue_zombie", 16, 32, 64, 4);
            AddSheet("charger", "skeleton_hat", 16, 16, 32, 4);
            AddSheet("eliteCharger", "skeleton_hat", 16, 16, 32, 4);
            AddSheet("boss", "goldbeard", 32, 32, 64, 4);
        }

        public static Sprite ForEnemy(SpriteSet set, string type)
        {
            switch (type)
            {
                case "boss": return set.boss;
                case "bat": case "wisp": case "eliteBatQueen": return set.bat;
                case "golem": case "splitter": case "eliteTank": return set.golem;
                case "archer": case "eliteSummoner": return set.archer;
                case "charger": case "eliteCharger": return set.charger;
                default: return set.shadow;
            }
        }

        public static Sprite ForCharacter(SpriteSet set, string characterId)
        {
            switch (characterId)
            {
                case "brann": return set.brann;
                case "sefa": return set.sefa;
                default: return set.lira;
            }
        }
    }
}
