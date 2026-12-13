using System.Collections.Generic;
using UnityEngine;
using Nocxur.Data;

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
            public Sprite brute, bomber, spitter, splitter;
            public Sprite[] liraWalk, brannWalk, sefaWalk;
            public Sprite chest, potion;
            public readonly Dictionary<string, Sprite[]> animSide = new Dictionary<string, Sprite[]>();
            public readonly Dictionary<string, Sprite[]> animFront = new Dictionary<string, Sprite[]>();
            public Sprite eliteCharger, eliteSummoner, eliteTank, eliteBatQueen;
            public readonly Dictionary<ElementId, Sprite> elementSprites = new Dictionary<ElementId, Sprite>();
            public readonly Dictionary<string, Sprite> passiveIcons = new Dictionary<string, Sprite>();
            public bool cc0Loaded;
        }

        private static Sprite ringSpriteCache;

        private static readonly string[] ChestMap =
        {
            ".KKKKKKKKKK.",
            "KGGGGGGGGGGK",
            "KGGKDDDDKGGK",
            ".KKKKKKKKKK.",
            ".KDDDDDDDDK.",
            ".KDKKKKKKDK.",
            ".KDDDDDDDDK.",
            "..KKKKKKKK..",
        };

        private static readonly string[] PotionMap =
        {
            "....GG....",
            "...G..G...",
            "...KGGK...",
            "..KFFFFK..",
            ".KFFFFFFK.",
            ".KFGGGFFK.",
            "..KFFFFK..",
            "...KKKK...",
        };

        private static void ClearTex(Texture2D tex)
        {
            var pixels = new Color[tex.width * tex.height];
            tex.SetPixels(pixels);
        }

        private static void Plot(Texture2D tex, int x, int y, Color c)
        {
            if (x < 0 || y < 0 || x >= tex.width || y >= tex.height) return;
            tex.SetPixel(x, y, c);
        }

        private static void FillRectPx(Texture2D tex, int x, int y, int w, int h, Color c)
        {
            for (int yy = y; yy < y + h; yy++)
                for (int xx = x; xx < x + w; xx++)
                    Plot(tex, xx, yy, c);
        }

        private static void LinePx(Texture2D tex, int x0, int y0, int x1, int y1, Color c, int thick = 1)
        {
            int dx = Mathf.Abs(x1 - x0), sx = x0 < x1 ? 1 : -1;
            int dy = -Mathf.Abs(y1 - y0), sy = y0 < y1 ? 1 : -1;
            int err = dx + dy;
            while (true)
            {
                for (int oy = 0; oy < thick; oy++)
                    for (int ox = 0; ox < thick; ox++)
                        Plot(tex, x0 + ox, y0 + oy, c);
                if (x0 == x1 && y0 == y1) break;
                int e2 = 2 * err;
                if (e2 >= dy) { err += dy; x0 += sx; }
                if (e2 <= dx) { err += dx; y0 += sy; }
            }
        }

        private static void CirclePx(Texture2D tex, int cx, int cy, int r, Color c, int thick = 1, bool filled = false)
        {
            for (int y = cy - r - thick; y <= cy + r + thick; y++)
            {
                for (int x = cx - r - thick; x <= cx + r + thick; x++)
                {
                    float d = Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy));
                    if (filled ? d <= r : (d <= r && d >= r - thick)) Plot(tex, x, y, c);
                }
            }
        }

        private static void DrawStickOn(Texture2D tex, float cx, float baseY, float height, Color main, Color accent, int pose, int bulk, string prop, float lean = 0f, bool crown = false)
        {
            float h = height;
            float hipY = baseY + h * 0.42f;
            float shY = baseY + h * 0.62f;
            float headR = h * 0.13f * (1f + bulk * 0.10f);
            float headX = cx + lean * h + (prop == "lean" ? h * 0.05f : 0f);
            float headY = baseY + h * 0.82f;
            if (prop == "longneck") headY += h * 0.09f;
            float neckY = headY + headR;
            int thick = Mathf.Max(1, Mathf.RoundToInt(h * (0.05f + bulk * 0.02f)));
            Color dark = new Color(0.08f, 0.06f, 0.12f, 1f);
            float swing = pose == 0 ? h * 0.15f : -h * 0.13f;
            float liftL = pose == 1 ? h * 0.07f : 0f;
            float liftR = pose == 0 ? h * 0.07f : 0f;
            if (crown)
            {
                Color cape = new Color(0.48f, 0.12f, 0.24f, 1f);
                int capeTop = Mathf.RoundToInt(shY);
                int capeBase = Mathf.RoundToInt(baseY);
                for (int yy = capeBase; yy <= capeTop; yy++)
                {
                    float tt = capeTop > capeBase ? (yy - capeBase) / (float)(capeTop - capeBase) : 0f;
                    int half = Mathf.Max(1, Mathf.RoundToInt(h * (0.28f - tt * 0.12f)));
                    FillRectPx(tex, Mathf.RoundToInt(cx) - half, yy, half * 2 + 1, 1, cape);
                }
            }
            if (crown)
            {
                Color cape = new Color(0.48f, 0.12f, 0.24f, 1f);
                int capeTop = Mathf.RoundToInt(shY);
                int capeBase = Mathf.RoundToInt(baseY);
                for (int yy = capeBase; yy <= capeTop; yy++)
                {
                    float tt = capeTop > capeBase ? (yy - capeBase) / (float)(capeTop - capeBase) : 0f;
                    int half = Mathf.Max(1, Mathf.RoundToInt(h * (0.28f - tt * 0.12f)));
                    FillRectPx(tex, Mathf.RoundToInt(cx) - half, yy, half * 2 + 1, 1, cape);
                }
            }
            LinePx(tex, Mathf.RoundToInt(cx), Mathf.RoundToInt(hipY), Mathf.RoundToInt(cx - h * 0.10f + swing * 0.4f), Mathf.RoundToInt(baseY + h * 0.03f + liftL), main, thick);
            LinePx(tex, Mathf.RoundToInt(cx), Mathf.RoundToInt(hipY), Mathf.RoundToInt(cx + h * 0.10f - swing * 0.4f), Mathf.RoundToInt(baseY + h * 0.03f + liftR), main, thick);
            LinePx(tex, Mathf.RoundToInt(cx), Mathf.RoundToInt(hipY), Mathf.RoundToInt(cx), Mathf.RoundToInt(neckY), main, thick);
            if (bulk >= 2)
            {
                LinePx(tex, Mathf.RoundToInt(cx - h * 0.05f), Mathf.RoundToInt(hipY), Mathf.RoundToInt(cx - h * 0.05f), Mathf.RoundToInt(neckY), main, thick);
                LinePx(tex, Mathf.RoundToInt(cx + h * 0.05f), Mathf.RoundToInt(hipY), Mathf.RoundToInt(cx + h * 0.05f), Mathf.RoundToInt(neckY), main, thick);
            }
            {
                int torsoW = Mathf.Max(2, Mathf.RoundToInt(h * (0.10f + bulk * 0.03f)));
                Color clothing = Color.Lerp(main, accent, 0.35f);
                FillRectPx(tex, Mathf.RoundToInt(cx) - torsoW / 2, Mathf.RoundToInt(hipY), torsoW, Mathf.Max(1, Mathf.RoundToInt(shY - hipY)), clothing);
                if (bulk >= 2)
                {
                    int padW = Mathf.Max(2, Mathf.RoundToInt(h * 0.11f));
                    int padH = Mathf.Max(2, Mathf.RoundToInt(h * 0.06f));
                    FillRectPx(tex, Mathf.RoundToInt(cx - h * 0.17f), Mathf.RoundToInt(shY - padH / 2), padW, padH, main);
                    FillRectPx(tex, Mathf.RoundToInt(cx + h * 0.06f), Mathf.RoundToInt(shY - padH / 2), padW, padH, main);
                }
            }
            {
                int torsoW = Mathf.Max(2, Mathf.RoundToInt(h * (0.10f + bulk * 0.03f)));
                Color clothing = Color.Lerp(main, accent, 0.35f);
                FillRectPx(tex, Mathf.RoundToInt(cx) - torsoW / 2, Mathf.RoundToInt(hipY), torsoW, Mathf.Max(1, Mathf.RoundToInt(shY - hipY)), clothing);
                if (bulk >= 2)
                {
                    int padW = Mathf.Max(2, Mathf.RoundToInt(h * 0.11f));
                    int padH = Mathf.Max(2, Mathf.RoundToInt(h * 0.06f));
                    FillRectPx(tex, Mathf.RoundToInt(cx - h * 0.17f), Mathf.RoundToInt(shY - padH / 2), padW, padH, main);
                    FillRectPx(tex, Mathf.RoundToInt(cx + h * 0.06f), Mathf.RoundToInt(shY - padH / 2), padW, padH, main);
                }
            }
            if (prop == "longneck")
                LinePx(tex, Mathf.RoundToInt(cx), Mathf.RoundToInt(shY), Mathf.RoundToInt(headX), Mathf.RoundToInt(headY + headR * 0.4f), main, thick);
            float handLy = hipY + h * 0.05f - swing * 0.45f;
            float handRy = hipY + h * 0.05f + swing * 0.45f;
            float handLx = cx - h * 0.20f, handRx = cx + h * 0.20f;
            LinePx(tex, Mathf.RoundToInt(cx), Mathf.RoundToInt(shY), Mathf.RoundToInt(handLx), Mathf.RoundToInt(handLy), main, thick);
            LinePx(tex, Mathf.RoundToInt(cx), Mathf.RoundToInt(shY), Mathf.RoundToInt(handRx), Mathf.RoundToInt(handRy), main, thick);
            LinePx(tex, Mathf.RoundToInt(headX - headR * 1.15f), Mathf.RoundToInt(neckY + h * 0.02f), Mathf.RoundToInt(headX + headR * 0.55f), Mathf.RoundToInt(neckY), accent, thick);
            LinePx(tex, Mathf.RoundToInt(headX - headR * 1.15f), Mathf.RoundToInt(neckY + h * 0.02f), Mathf.RoundToInt(headX - headR * 1.5f), Mathf.RoundToInt(neckY + h * 0.10f), accent, thick);
            CirclePx(tex, Mathf.RoundToInt(headX), Mathf.RoundToInt(headY), Mathf.RoundToInt(headR), main, thick);
            Plot(tex, Mathf.RoundToInt(headX + headR * 0.45f), Mathf.RoundToInt(headY), dark);
            Plot(tex, Mathf.RoundToInt(headX + headR * 0.45f), Mathf.RoundToInt(headY) - 1, dark);
            Plot(tex, Mathf.RoundToInt(headX - headR * 0.1f), Mathf.RoundToInt(headY), dark);
            Plot(tex, Mathf.RoundToInt(headX - headR * 0.1f), Mathf.RoundToInt(headY) - 1, dark);
            if (crown)
            {
                int cyTop = Mathf.RoundToInt(headY + headR * 0.85f);
                int cw = Mathf.RoundToInt(headR * 1.5f);
                int chx = Mathf.RoundToInt(headX);
                Color gold = new Color(1f, 0.85f, 0.3f, 1f);
                int bandH = Mathf.Max(2, Mathf.RoundToInt(h * 0.05f));
                FillRectPx(tex, chx - cw / 2, cyTop, cw, bandH, gold);
                for (int i = -1; i <= 1; i++)
                    FillRectPx(tex, chx + i * cw / 3 - 1, cyTop + bandH, 3, Mathf.Max(2, Mathf.RoundToInt(h * 0.06f)), gold);
            }
            if (bulk >= 3 && prop == "horns")
            {
                for (int i = -1; i <= 1; i++)
                {
                    int spikeX = Mathf.RoundToInt(headX + i * headR * 0.55f);
                    int spikeBase = Mathf.RoundToInt(headY + headR * 0.8f);
                    int spikeH = Mathf.Max(2, Mathf.RoundToInt(h * 0.10f));
                    for (int dy = 0; dy < spikeH; dy++)
                    {
                        int halfSpike = Mathf.Max(0, Mathf.RoundToInt((1f - dy / (float)spikeH) * h * 0.035f));
                        FillRectPx(tex, spikeX - halfSpike, spikeBase + dy, halfSpike * 2 + 1, 1, main);
                    }
                }
            }
            if (prop == "staff")
            {
                int topX = Mathf.RoundToInt(handRx + h * 0.05f);
                int topY = Mathf.RoundToInt(headY + headR * 1.4f);
                LinePx(tex, Mathf.RoundToInt(handRx), Mathf.RoundToInt(handRy), topX, topY, accent, thick);
                FillRectPx(tex, topX - 1, topY - Mathf.RoundToInt(h * 0.06f), 3, Mathf.Max(3, Mathf.RoundToInt(h * 0.13f)), accent);
                FillRectPx(tex, topX - Mathf.RoundToInt(h * 0.06f), topY - 1, Mathf.Max(3, Mathf.RoundToInt(h * 0.13f)), 3, accent);
            }
            else if (prop == "shield")
            {
                int swd = Mathf.Max(4, Mathf.RoundToInt(h * 0.24f));
                int shd = Mathf.Max(5, Mathf.RoundToInt(h * 0.32f));
                FillRectPx(tex, Mathf.RoundToInt(handLx) - swd / 2, Mathf.RoundToInt(handLy) - shd / 2, swd, shd, accent);
                FillRectPx(tex, Mathf.RoundToInt(handLx) - 1, Mathf.RoundToInt(handLy) - 1, 3, 3, main);
            }
            else if (prop == "daggers")
            {
                LinePx(tex, Mathf.RoundToInt(handLx), Mathf.RoundToInt(handLy), Mathf.RoundToInt(handLx - h * 0.10f), Mathf.RoundToInt(handLy + h * 0.04f), accent, thick);
                LinePx(tex, Mathf.RoundToInt(handRx), Mathf.RoundToInt(handRy), Mathf.RoundToInt(handRx + h * 0.10f), Mathf.RoundToInt(handRy + h * 0.04f), accent, thick);
            }
            else if (prop == "bow")
            {
                for (int a = 20; a <= 160; a += 10)
                {
                    float rad = a * Mathf.PI / 180f;
                    int hx = Mathf.RoundToInt(headX + Mathf.Cos(rad) * headR * 1.3f);
                    int hy = Mathf.RoundToInt(headY + Mathf.Sin(rad) * headR * 1.3f);
                    FillRectPx(tex, hx - 1, hy - 1, 2, 2, main);
                }
                int bx = Mathf.RoundToInt(handRx + h * 0.07f);
                int by = Mathf.RoundToInt(handRy);
                int br = Mathf.Max(3, Mathf.RoundToInt(h * 0.15f));
                for (int a = -60; a <= 60; a += 10)
                {
                    float rad = a * Mathf.PI / 180f;
                    Plot(tex, bx + Mathf.RoundToInt(Mathf.Cos(rad) * br * 0.5f), by + Mathf.RoundToInt(Mathf.Sin(rad) * br), accent);
                }
                LinePx(tex, bx, by - br, bx, by + br, main, 1);
            }
            else if (prop == "wings")
            {
                float flap = pose == 0 ? h * 0.05f : -h * 0.03f;
                for (int side = -1; side <= 1; side += 2)
                {
                    int earX = Mathf.RoundToInt(headX + side * headR * 0.55f);
                    int earBase = Mathf.RoundToInt(headY + headR * 0.75f);
                    int earH = Mathf.Max(2, Mathf.RoundToInt(h * 0.09f));
                    for (int dy = 0; dy < earH; dy++)
                    {
                        int halfEar = Mathf.Max(0, Mathf.RoundToInt((1f - dy / (float)earH) * headR * 0.35f));
                        FillRectPx(tex, earX - halfEar, earBase + dy, halfEar * 2 + 1, 1, main);
                    }
                }
                LinePx(tex, Mathf.RoundToInt(cx), Mathf.RoundToInt(shY), Mathf.RoundToInt(cx - h * 0.34f), Mathf.RoundToInt(shY + h * 0.14f + flap), main, thick);
                LinePx(tex, Mathf.RoundToInt(cx - h * 0.34f), Mathf.RoundToInt(shY + h * 0.14f + flap), Mathf.RoundToInt(cx - h * 0.27f), Mathf.RoundToInt(shY - h * 0.08f + flap), main, thick);
                LinePx(tex, Mathf.RoundToInt(cx), Mathf.RoundToInt(shY), Mathf.RoundToInt(cx + h * 0.34f), Mathf.RoundToInt(shY + h * 0.14f + flap), main, thick);
                LinePx(tex, Mathf.RoundToInt(cx + h * 0.34f), Mathf.RoundToInt(shY + h * 0.14f + flap), Mathf.RoundToInt(cx + h * 0.27f), Mathf.RoundToInt(shY - h * 0.08f + flap), main, thick);
            }
            else if (prop == "horns")
            {
                LinePx(tex, Mathf.RoundToInt(headX - headR * 0.7f), Mathf.RoundToInt(headY + headR * 0.6f), Mathf.RoundToInt(headX - headR * 1.5f), Mathf.RoundToInt(headY + headR * 1.6f), main, thick);
                LinePx(tex, Mathf.RoundToInt(headX + headR * 0.7f), Mathf.RoundToInt(headY + headR * 0.6f), Mathf.RoundToInt(headX + headR * 1.5f), Mathf.RoundToInt(headY + headR * 1.6f), main, thick);
            }
            else if (prop == "belly")
            {
                CirclePx(tex, Mathf.RoundToInt(cx), Mathf.RoundToInt(hipY + h * 0.12f), Mathf.RoundToInt(h * 0.10f), accent, thick);
                LinePx(tex, Mathf.RoundToInt(headX), Mathf.RoundToInt(headY + headR), Mathf.RoundToInt(headX + h * 0.05f), Mathf.RoundToInt(headY + headR + h * 0.10f), accent, thick);
                Plot(tex, Mathf.RoundToInt(headX + h * 0.06f), Mathf.RoundToInt(headY + headR + h * 0.11f), new Color(1f, 0.7f, 0.2f, 1f));
            }
            else if (prop == "orb")
            {
                int topX = Mathf.RoundToInt(handRx + h * 0.04f);
                int topY = Mathf.RoundToInt(headY + headR * 1.3f);
                LinePx(tex, Mathf.RoundToInt(handRx), Mathf.RoundToInt(handRy), topX, topY, main, thick);
                CirclePx(tex, topX, topY, Mathf.Max(2, Mathf.RoundToInt(h * 0.06f)), accent, thick);
            }
        }

        private static Sprite StickSprite(int w, int h, float ppu, Color main, Color accent, int pose, int bulk, string prop, float lean = 0f, bool crown = false)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
            ClearTex(tex);
            DrawStickOn(tex, w * 0.5f, h * 0.06f, h * 0.88f, main, accent, pose, bulk, prop, lean, crown);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), ppu);
        }

        private static Sprite MakeElementSprite(ElementId element)
        {
            const int w = 24, h = 16;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
            ClearTex(tex);
            var white = Color.white;
            int cy = h / 2;
            switch (element)
            {
                case ElementId.Fire:
                case ElementId.Lava:
                case ElementId.EmberStorm:
                    for (int x = 3; x < 21; x++)
                    {
                        int half = x < 10 ? 2 : (x < 15 ? 4 : 6 - (x - 14));
                        if (half < 1) half = 1;
                        FillRectPx(tex, x, cy - half, 1, half * 2 + 1, white);
                    }
                    FillRectPx(tex, 19, cy - 1, 3, 3, white);
                    break;
                case ElementId.Water:
                case ElementId.Ice:
                case ElementId.Steam:
                    CirclePx(tex, 10, cy, 5, white, 5, true);
                    LinePx(tex, 14, cy, 21, cy, white, 3);
                    break;
                case ElementId.Earth:
                case ElementId.Crystal:
                    FillRectPx(tex, 7, cy - 5, 10, 10, white);
                    FillRectPx(tex, 10, cy - 7, 4, 14, white);
                    break;
                case ElementId.Wind:
                    for (int a = 0; a < 360; a += 12)
                    {
                        float r = a * Mathf.PI / 180f;
                        Plot(tex, 12 + Mathf.RoundToInt(Mathf.Cos(r) * 6), cy + Mathf.RoundToInt(Mathf.Sin(r) * 5), white);
                    }
                    Plot(tex, 19, cy, white);
                    Plot(tex, 20, cy, white);
                    break;
                case ElementId.Lightning:
                case ElementId.Storm:
                case ElementId.Tempest:
                    LinePx(tex, 20, cy + 5, 12, cy, white, 2);
                    LinePx(tex, 12, cy, 14, cy - 1, white, 2);
                    LinePx(tex, 14, cy - 1, 4, cy - 5, white, 2);
                    break;
                default:
                    FillRectPx(tex, 3, cy - 1, 12, 3, white);
                    for (int i = 0; i < 6; i++)
                    {
                        int hh = 11 - i * 2;
                        if (hh < 1) hh = 1;
                        FillRectPx(tex, 15 + i, cy - 5 + i, 1, hh, white);
                    }
                    break;
            }
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 24f);
        }

        public static Sprite ElementSprite(SpriteSet set, ElementId element)
        {
            if (set.elementSprites.TryGetValue(element, out var spr)) return spr;
            spr = MakeElementSprite(element);
            set.elementSprites[element] = spr;
            return spr;
        }

        public static Sprite RingSprite()
        {
            if (ringSpriteCache != null) return ringSpriteCache;
            const int s = 64;
            var tex = new Texture2D(s, s, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
            ClearTex(tex);
            CirclePx(tex, s / 2, s / 2, 26, Color.white, 4);
            CirclePx(tex, s / 2, s / 2, 18, new Color(1f, 1f, 1f, 0.5f), 2);
            tex.Apply();
            ringSpriteCache = Sprite.Create(tex, new Rect(0, 0, s, s), new Vector2(0.5f, 0.5f), 32f);
            return ringSpriteCache;
        }

        private static Sprite MakeIconSprite(string kind, Color color)
        {
            const int s = 16;
            var tex = new Texture2D(s, s, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
            ClearTex(tex);
            switch (kind)
            {
                case "heart":
                    CirclePx(tex, 5, 10, 3, color, 3, true);
                    CirclePx(tex, 11, 10, 3, color, 3, true);
                    for (int y = 2; y <= 8; y++) { int half = 1 + (8 - y) / 2; FillRectPx(tex, 8 - half, y, half * 2 + 1, 1, color); }
                    break;
                case "boot":
                    FillRectPx(tex, 4, 7, 4, 8, color);
                    FillRectPx(tex, 4, 2, 11, 5, color);
                    break;
                case "magnet":
                    FillRectPx(tex, 3, 6, 4, 8, color);
                    FillRectPx(tex, 9, 6, 4, 8, color);
                    FillRectPx(tex, 3, 3, 10, 4, color);
                    FillRectPx(tex, 3, 12, 4, 3, Color.white);
                    FillRectPx(tex, 9, 12, 4, 3, Color.white);
                    break;
                case "gauntlet":
                    FillRectPx(tex, 5, 3, 7, 7, color);
                    FillRectPx(tex, 4, 10, 3, 4, color);
                    FillRectPx(tex, 7, 10, 3, 5, color);
                    FillRectPx(tex, 10, 10, 3, 4, color);
                    break;
                case "hourglass":
                    FillRectPx(tex, 3, 13, 10, 2, color);
                    FillRectPx(tex, 3, 1, 10, 2, color);
                    LinePx(tex, 4, 13, 8, 8, color, 2);
                    LinePx(tex, 12, 13, 8, 8, color, 2);
                    LinePx(tex, 4, 3, 8, 8, color, 2);
                    LinePx(tex, 12, 3, 8, 8, color, 2);
                    break;
                case "shield":
                    FillRectPx(tex, 3, 6, 10, 8, color);
                    for (int y = 2; y <= 5; y++) { int half = 1 + (5 - y); FillRectPx(tex, 8 - half, y, half * 2 + 1, 1, color); }
                    break;
                case "leaf":
                    for (int i = 0; i < 12; i++) FillRectPx(tex, 3 + i, 2 + i, 3, 2, color);
                    LinePx(tex, 3, 2, 13, 13, new Color(0.1f, 0.35f, 0.18f, 1f), 1);
                    break;
                case "mirror":
                    CirclePx(tex, 8, 10, 5, color, 2);
                    FillRectPx(tex, 7, 2, 2, 4, color);
                    FillRectPx(tex, 4, 1, 8, 2, color);
                    break;
                case "crystal":
                    for (int y = 2; y <= 13; y++) { int half = y < 8 ? 1 + y / 2 : 1 + (13 - y) / 2; FillRectPx(tex, 8 - half, y, half * 2 + 1, 1, color); }
                    LinePx(tex, 8, 3, 8, 13, new Color(0.06f, 0.4f, 0.45f, 1f), 1);
                    break;
                case "echo":
                    CirclePx(tex, 6, 8, 4, color, 2);
                    CirclePx(tex, 10, 8, 4, color, 2);
                    break;
                case "crit":
                    FillRectPx(tex, 7, 3, 2, 10, color);
                    FillRectPx(tex, 3, 7, 10, 2, color);
                    FillRectPx(tex, 5, 5, 2, 2, color);
                    FillRectPx(tex, 9, 5, 2, 2, color);
                    FillRectPx(tex, 5, 9, 2, 2, color);
                    FillRectPx(tex, 9, 9, 2, 2, color);
                    break;
                case "chalice":
                    FillRectPx(tex, 3, 9, 10, 4, color);
                    FillRectPx(tex, 4, 7, 8, 2, color);
                    FillRectPx(tex, 7, 4, 2, 3, color);
                    FillRectPx(tex, 4, 2, 8, 2, color);
                    break;
                case "orb":
                    CirclePx(tex, 8, 8, 6, color, 2);
                    CirclePx(tex, 8, 8, 2, color, 2, true);
                    break;
                case "sun":
                    CirclePx(tex, 8, 8, 4, color, 4, true);
                    for (int a = 0; a < 360; a += 45)
                    {
                        float r = a * Mathf.PI / 180f;
                        LinePx(tex, 8 + Mathf.RoundToInt(Mathf.Cos(r) * 5), 8 + Mathf.RoundToInt(Mathf.Sin(r) * 5), 8 + Mathf.RoundToInt(Mathf.Cos(r) * 7), 8 + Mathf.RoundToInt(Mathf.Sin(r) * 7), color, 1);
                    }
                    break;
                case "play":
                    for (int i = 0; i <= 8; i++) { int half = i / 2; FillRectPx(tex, 4 + i, 8 - half, 1, half * 2 + 1, color); }
                    break;
                case "moon":
                    CirclePx(tex, 8, 8, 6, color, 6, true);
                    CirclePx(tex, 11, 10, 5, new Color(0f, 0f, 0f, 0f), 5, true);
                    break;
                case "map":
                    LinePx(tex, 2, 4, 13, 4, color, 1);
                    LinePx(tex, 2, 12, 13, 12, color, 1);
                    LinePx(tex, 2, 4, 2, 12, color, 1);
                    LinePx(tex, 13, 4, 13, 12, color, 1);
                    LinePx(tex, 6, 4, 6, 12, color, 1);
                    LinePx(tex, 10, 4, 10, 12, color, 1);
                    FillRectPx(tex, 9, 8, 3, 3, color);
                    break;
                case "person":
                    CirclePx(tex, 8, 11, 3, color, 3, true);
                    FillRectPx(tex, 4, 2, 8, 5, color);
                    break;
                case "flask":
                    FillRectPx(tex, 7, 11, 2, 4, color);
                    for (int y = 3; y <= 10; y++) { int half = 1 + (y - 3) / 2; FillRectPx(tex, 8 - half, y, half * 2 + 1, 1, color); }
                    break;
                case "skull":
                    CirclePx(tex, 8, 9, 5, color, 5, true);
                    FillRectPx(tex, 6, 2, 4, 3, color);
                    CirclePx(tex, 6, 9, 1, new Color(0f, 0f, 0f, 0f), 1, true);
                    CirclePx(tex, 10, 9, 1, new Color(0f, 0f, 0f, 0f), 1, true);
                    Plot(tex, 8, 7, new Color(0f, 0f, 0f, 0f));
                    break;
                case "book":
                    LinePx(tex, 3, 3, 3, 13, color, 1);
                    LinePx(tex, 13, 3, 13, 13, color, 1);
                    LinePx(tex, 3, 3, 13, 3, color, 1);
                    LinePx(tex, 3, 13, 13, 13, color, 1);
                    LinePx(tex, 8, 3, 8, 13, color, 1);
                    break;
                case "gear":
                    CirclePx(tex, 8, 8, 4, color, 2);
                    CirclePx(tex, 8, 8, 1, color, 1, true);
                    for (int a = 0; a < 360; a += 45)
                    {
                        float r = a * Mathf.PI / 180f;
                        FillRectPx(tex, 8 + Mathf.RoundToInt(Mathf.Cos(r) * 6) - 1, 8 + Mathf.RoundToInt(Mathf.Sin(r) * 6) - 1, 2, 2, color);
                    }
                    break;
                case "calendar":
                    LinePx(tex, 3, 3, 3, 13, color, 1);
                    LinePx(tex, 13, 3, 13, 13, color, 1);
                    LinePx(tex, 3, 3, 13, 3, color, 1);
                    LinePx(tex, 3, 13, 13, 13, color, 1);
                    FillRectPx(tex, 3, 11, 11, 2, color);
                    FillRectPx(tex, 5, 13, 2, 2, color);
                    FillRectPx(tex, 9, 13, 2, 2, color);
                    break;
                case "sword":
                    LinePx(tex, 4, 3, 12, 12, color, 2);
                    LinePx(tex, 3, 7, 7, 3, color, 2);
                    LinePx(tex, 2, 1, 4, 3, color, 2);
                    break;
                case "scroll":
                    FillRectPx(tex, 3, 6, 10, 5, color);
                    CirclePx(tex, 3, 8, 2, color, 2);
                    CirclePx(tex, 13, 8, 2, color, 2);
                    break;
                case "coin":
                    CirclePx(tex, 8, 8, 6, color, 6, true);
                    CirclePx(tex, 8, 8, 3, new Color(0.55f, 0.38f, 0.08f, 1f), 1);
                    break;
                case "eye":
                    FillRectPx(tex, 4, 9, 8, 1, color);
                    FillRectPx(tex, 3, 8, 2, 1, color);
                    FillRectPx(tex, 11, 8, 2, 1, color);
                    FillRectPx(tex, 4, 6, 8, 1, color);
                    CirclePx(tex, 8, 8, 2, color, 2, true);
                    break;
                case "bomb":
                    CirclePx(tex, 8, 7, 5, color, 5, true);
                    LinePx(tex, 11, 11, 14, 14, color, 1);
                    Plot(tex, 15, 15, new Color(1f, 0.7f, 0.2f, 1f));
                    Plot(tex, 14, 15, new Color(1f, 0.7f, 0.2f, 1f));
                    break;
                case "flame":
                    for (int y = 2; y <= 13; y++)
                    {
                        int half = y < 6 ? 1 + y / 2 : (y < 11 ? 4 : 4 - (y - 10));
                        if (half < 1) half = 1;
                        FillRectPx(tex, 8 - half, y, half * 2 + 1, 1, color);
                    }
                    break;
                case "snow":
                    LinePx(tex, 8, 2, 8, 14, color, 1);
                    LinePx(tex, 3, 5, 13, 11, color, 1);
                    LinePx(tex, 13, 5, 3, 11, color, 1);
                    break;
                case "wave":
                    for (int x = 2; x <= 13; x++)
                    {
                        int wy = 8 + Mathf.RoundToInt(Mathf.Sin(x * 0.9f) * 3f);
                        FillRectPx(tex, x, wy, 1, 2, color);
                    }
                    break;
                case "lantern":
                    LinePx(tex, 5, 4, 11, 4, color, 1);
                    LinePx(tex, 11, 4, 11, 13, color, 1);
                    LinePx(tex, 11, 13, 5, 13, color, 1);
                    LinePx(tex, 5, 13, 5, 4, color, 1);
                    FillRectPx(tex, 4, 13, 8, 2, color);
                    FillRectPx(tex, 4, 2, 8, 2, color);
                    CirclePx(tex, 8, 8, 2, color, 2, true);
                    break;
                case "soul":
                    CirclePx(tex, 8, 7, 4, color, 2);
                    for (int y = 11; y <= 14; y++) { int half = 14 - y; FillRectPx(tex, 8 - half, y, half * 2 + 1, 1, color); }
                    break;
                default:
                    FillRectPx(tex, 2, 7, 9, 2, color);
                    for (int i = 0; i < 5; i++) FillRectPx(tex, 11 + i, 8 - i, 1, 1 + i * 2, color);
                    break;
            }
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, s, s), new Vector2(0.5f, 0.5f), 16f);
        }

        private static readonly Dictionary<string, Sprite> areaThumbCache = new Dictionary<string, Sprite>();

        public static Sprite MenuIcon(SpriteSet set, string kind)
        {
            string key = "menu_" + kind;
            if (set.passiveIcons.TryGetValue(key, out var spr)) return spr;
            Color col;
            switch (kind)
            {
                case "play": col = new Color(0.49f, 0.90f, 0.53f); break;
                case "moon": col = new Color(1f, 0.85f, 0.30f); break;
                case "map": col = new Color(0.56f, 0.72f, 1f); break;
                case "person": col = new Color(1f, 0.85f, 0.30f); break;
                case "flask": col = new Color(0.72f, 0.55f, 1f); break;
                case "skull": col = new Color(0.91f, 0.93f, 1f); break;
                case "book": col = new Color(0.48f, 0.90f, 0.79f); break;
                case "scroll": col = new Color(0.85f, 0.78f, 0.55f); break;
                case "gear": col = new Color(0.85f, 0.86f, 0.90f); break;
                case "calendar": col = new Color(1f, 0.60f, 0.48f); break;
                case "arrow": col = new Color(0.63f, 0.96f, 0.96f); break;
                default: col = new Color(0.91f, 0.85f, 1f); break;
            }
            spr = MakeIconSprite(kind, col);
            set.passiveIcons[key] = spr;
            return spr;
        }

        public static Sprite RelicIcon(SpriteSet set, string relicId)
        {
            string key = "relic_" + relicId;
            if (set.passiveIcons.TryGetValue(key, out var spr)) return spr;
            string kind;
            Color col;
            switch (relicId)
            {
                case "dashTrail": kind = "flame"; col = new Color(1f, 0.54f, 0.24f); break;
                case "killExplode": kind = "bomb"; col = new Color(0.72f, 0.62f, 0.95f); break;
                case "manaHarvest": kind = "orb"; col = new Color(0.72f, 0.55f, 1f); break;
                case "thornWard": kind = "shield"; col = new Color(1f, 0.60f, 0.48f); break;
                case "eliteSense": kind = "eye"; col = new Color(0.48f, 0.90f, 0.90f); break;
                case "greedSigil": kind = "coin"; col = new Color(0.96f, 0.77f, 0.33f); break;
                case "secondWind": kind = "heart"; col = new Color(1f, 0.48f, 0.48f); break;
                case "runeOfEmbers": kind = "flame"; col = new Color(1f, 0.62f, 0.24f); break;
                case "runeOfTides": kind = "wave"; col = new Color(0.30f, 0.70f, 1f); break;
                case "runeOfDawn": kind = "sun"; col = new Color(1f, 0.85f, 0.30f); break;
                case "xpSurge": kind = "crystal"; col = new Color(0.37f, 0.90f, 0.90f); break;
                case "armorPlating": kind = "shield"; col = new Color(0.56f, 0.72f, 1f); break;
                case "dashEcho": kind = "boot"; col = new Color(0.48f, 0.90f, 0.90f); break;
                case "soulLantern": kind = "lantern"; col = new Color(1f, 0.85f, 0.30f); break;
                case "frostWard": kind = "snow"; col = new Color(0.65f, 0.93f, 1f); break;
                case "soulSiphon": kind = "soul"; col = new Color(0.79f, 0.60f, 1f); break;
                default: kind = "crit"; col = new Color(1f, 0.85f, 0.30f); break;
            }
            spr = MakeIconSprite(kind, col);
            set.passiveIcons[key] = spr;
            return spr;
        }

        public static Sprite RockSprite()
        {
            string[] rows = { "....KKKK...", "..KGGGGGGK.", ".KGGgGGGGgK", "KGGGGGGGGGK", ".KKKKKKKKKK" };
            var pal = Pal(('K', "#14101f"), ('G', "#8a8fa3"), ('g', "#c9cedb"));
            return Make(rows, pal);
        }

        public static Sprite FlowerSprite()
        {
            string[] rows = { "....Y....", "..YPYPY..", "....Y....", "....G....", ".G..G..G.", "....G....", "....G...." };
            var pal = Pal(('Y', "#ffd84d"), ('P', "#ff9ad5"), ('G', "#3d7a44"));
            return Make(rows, pal);
        }

        public static Sprite AreaThumb(string areaId)
        {
            if (areaThumbCache.TryGetValue(areaId, out var cached)) return cached;
            const int w = 96, h = 54;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
            Color top, mid, low, far, near, gnd;
            if (areaId == "danauCermin")
            {
                top = new Color(0.02f, 0.07f, 0.10f); mid = new Color(0.05f, 0.16f, 0.20f); low = new Color(0.08f, 0.22f, 0.26f);
                far = new Color(0.05f, 0.16f, 0.20f); near = new Color(0.04f, 0.12f, 0.15f); gnd = new Color(0.03f, 0.09f, 0.11f);
            }
            else if (areaId == "kawahBara")
            {
                top = new Color(0.10f, 0.04f, 0.03f); mid = new Color(0.22f, 0.09f, 0.06f); low = new Color(0.30f, 0.14f, 0.09f);
                far = new Color(0.24f, 0.11f, 0.08f); near = new Color(0.17f, 0.09f, 0.07f); gnd = new Color(0.13f, 0.07f, 0.05f);
            }
            else if (areaId == "reruntuhanKristal")
            {
                top = new Color(0.06f, 0.03f, 0.12f); mid = new Color(0.14f, 0.09f, 0.26f); low = new Color(0.20f, 0.13f, 0.34f);
                far = new Color(0.16f, 0.11f, 0.28f); near = new Color(0.11f, 0.07f, 0.20f); gnd = new Color(0.08f, 0.05f, 0.15f);
            }
            else
            {
                top = new Color(0.027f, 0.043f, 0.118f); mid = new Color(0.07f, 0.11f, 0.24f); low = new Color(0.11f, 0.16f, 0.30f);
                far = new Color(0.086f, 0.137f, 0.247f); near = new Color(0.063f, 0.102f, 0.188f); gnd = new Color(0.043f, 0.07f, 0.125f);
            }
            var rng = new Nocxur.Core.Rng(areaId == "danauCermin" ? 99 : areaId == "reruntuhanKristal" ? 55 : 21);
            for (int y = 0; y < h; y++)
            {
                float t = y / (float)h;
                Color c = t < 0.62f ? Color.Lerp(top, mid, t / 0.62f) : Color.Lerp(mid, low, (t - 0.62f) / 0.38f);
                for (int x = 0; x < w; x++) tex.SetPixel(x, y, c);
            }
            for (int i = 0; i < 26; i++)
            {
                int sx = rng.Range(0, w);
                int sy = rng.Range(h * 55 / 100, h - 3);
                Plot(tex, sx, sy, new Color(1f, 1f, 1f, 0.7f));
            }
            CirclePx(tex, 80, 42, 6, new Color(0.965f, 0.769f, 0.325f), 6, true);
            CirclePx(tex, 84, 44, 5, mid, 5, true);
            for (int x = 0; x < w; x++)
            {
                int hy = Mathf.RoundToInt(30 + Mathf.Sin(x * 0.11f) * 4 + Mathf.Sin(x * 0.04f) * 5);
                for (int y = 0; y < hy; y++) Plot(tex, x, y, far);
            }
            for (int x = 0; x < w; x++)
            {
                int hy = Mathf.RoundToInt(18 + Mathf.Sin(x * 0.07f + 2f) * 4);
                for (int y = 0; y < hy; y++) Plot(tex, x, y, near);
            }
            for (int y = 0; y < 9; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float n = 0.9f + ((x * 13 + y * 7) % 10) * 0.02f;
                    Plot(tex, x, y, new Color(gnd.r * n, gnd.g * n, gnd.b * n));
                }
            }
            tex.Apply();
            var spr = Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100f);
            areaThumbCache[areaId] = spr;
            return spr;
        }

        public static Sprite LanternPostSprite()
        {
            var tex = new Texture2D(16, 32, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
            ClearTex(tex);
            Color wood = new Color(0.36f, 0.24f, 0.12f, 1f);
            FillRectPx(tex, 7, 0, 2, 24, wood);
            FillRectPx(tex, 4, 0, 8, 2, wood);
            FillRectPx(tex, 5, 24, 6, 2, wood);
            FillRectPx(tex, 5, 21, 6, 3, new Color(1f, 0.78f, 0.35f, 1f));
            FillRectPx(tex, 6, 22, 4, 1, new Color(1f, 0.92f, 0.60f, 1f));
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, 16, 32), new Vector2(0.5f, 0.1f), 16f);
        }

        public static Sprite CrystalSprite()
        {
            string[] rows = { "....C....", "...CCC...", "...CCC...", "..CCCCC..", "..CCCCC..", ".CCCCCCC.", ".CCCCCCC." };
            var pal = Pal(('C', "#5ee6e6"));
            return Make(rows, pal);
        }

        public static Sprite PassiveIcon(SpriteSet set, string passiveId)
        {
            if (set.passiveIcons.TryGetValue(passiveId, out var spr)) return spr;
            string kind;
            Color col;
            switch (passiveId)
            {
                case "ironHeart": kind = "heart"; col = new Color(1f, 0.48f, 0.48f); break;
                case "windBoots": kind = "boot"; col = new Color(0.48f, 0.90f, 0.90f); break;
                case "magnetStone": kind = "magnet"; col = new Color(1f, 0.35f, 0.82f); break;
                case "fireGauntlet": kind = "gauntlet"; col = new Color(1f, 0.54f, 0.24f); break;
                case "hourglass": kind = "hourglass"; col = new Color(1f, 0.85f, 0.30f); break;
                case "moonArmor": kind = "shield"; col = new Color(0.56f, 0.72f, 1f); break;
                case "dawnLeaf": kind = "leaf"; col = new Color(0.49f, 0.90f, 0.53f); break;
                case "runeMirror": kind = "mirror"; col = new Color(0.75f, 0.91f, 1f); break;
                case "oldCrystal": kind = "crystal"; col = new Color(0.37f, 0.90f, 0.90f); break;
                case "twinEcho": kind = "echo"; col = new Color(0.79f, 0.55f, 1f); break;
                case "bloodChalice": kind = "chalice"; col = new Color(0.79f, 0.55f, 1f); break;
                case "wisdomOrb": kind = "orb"; col = new Color(0.72f, 0.55f, 1f); break;
                case "critCharm": kind = "crit"; col = new Color(1f, 0.70f, 0.36f); break;
                default: kind = "crit"; col = new Color(1f, 0.85f, 0.30f); break;
            }
            spr = MakeIconSprite(kind, col);
            set.passiveIcons[passiveId] = spr;
            return spr;
        }

        private static void DrawPine(Texture2D tex, int x, int baseY)
        {
            Color c = new Color(0.04f, 0.08f, 0.16f, 1f);
            FillRectPx(tex, x - 1, baseY, 3, 12, c);
            for (int layer = 0; layer < 3; layer++)
            {
                int tierBase = baseY + 8 + layer * 16;
                int tierH = 22;
                int baseHalf = 16 - layer * 4;
                for (int dy = 0; dy < tierH; dy++)
                {
                    int half = Mathf.Max(1, Mathf.RoundToInt(baseHalf * (tierH - dy) / (float)tierH));
                    FillRectPx(tex, x - half, tierBase + dy, half * 2 + 1, 1, c);
                }
            }
        }

        public static Sprite MenuBackground()
        {
            const int w = 512, h = 288;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
            var rng = new Nocxur.Core.Rng(4242);
            Color top = new Color(0.027f, 0.043f, 0.118f);
            Color mid = new Color(0.07f, 0.11f, 0.24f);
            Color low = new Color(0.11f, 0.16f, 0.30f);
            for (int y = 0; y < h; y++)
            {
                float t = y / (float)h;
                Color c = t < 0.62f ? Color.Lerp(top, mid, t / 0.62f) : Color.Lerp(mid, low, (t - 0.62f) / 0.38f);
                for (int x = 0; x < w; x++) tex.SetPixel(x, y, c);
            }
            for (int i = 0; i < 160; i++)
            {
                int sx = rng.Range(0, w);
                int sy = rng.Range(h * 55 / 100, h - 4);
                float tw = rng.Next();
                Color sc = new Color(1f, 1f, 1f, 0.3f + tw * 0.7f);
                Plot(tex, sx, sy, sc);
                if (tw > 0.85f) { Plot(tex, sx + 1, sy, sc); Plot(tex, sx, sy + 1, sc); }
            }
            CirclePx(tex, 440, 238, 18, new Color(0.965f, 0.769f, 0.325f), 18, true);
            CirclePx(tex, 452, 244, 15, new Color(0.06f, 0.10f, 0.22f), 15, true);
            for (int x = 0; x < w; x++)
            {
                int hy = Mathf.RoundToInt(176 + Mathf.Sin(x * 0.02f) * 10 + Mathf.Sin(x * 0.007f) * 14);
                for (int y = 0; y < hy; y++) Plot(tex, x, y, new Color(0.086f, 0.137f, 0.247f));
            }
            for (int x = 0; x < w; x++)
            {
                int hy = Mathf.RoundToInt(120 + Mathf.Sin(x * 0.013f + 2f) * 12 + Mathf.Sin(x * 0.03f) * 5);
                for (int y = 0; y < hy; y++) Plot(tex, x, y, new Color(0.063f, 0.102f, 0.188f));
            }
            for (int y = 0; y < 40; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float n = 0.9f + ((x * 31 + y * 17) % 10) * 0.02f;
                    Plot(tex, x, y, new Color(0.043f * n, 0.07f * n, 0.125f * n));
                }
            }
            DrawPine(tex, 36, 38);
            DrawPine(tex, 74, 42);
            DrawPine(tex, 448, 40);
            DrawPine(tex, 482, 44);
            for (int i = 0; i < 260; i++)
            {
                float a = rng.Range(0f, 6.283f);
                float d = rng.Next() * 54f;
                int gx = 46 + Mathf.RoundToInt(Mathf.Cos(a) * d);
                int gy = 46 + Mathf.RoundToInt(Mathf.Sin(a) * d * 0.55f);
                if (gx < 0 || gy < 0 || gx >= w || gy >= h) continue;
                Color pc = tex.GetPixel(gx, gy);
                Plot(tex, gx, gy, Color.Lerp(pc, new Color(1f, 0.62f, 0.25f), 0.25f));
            }
            LinePx(tex, 28, 42, 64, 48, new Color(0.43f, 0.29f, 0.12f), 3);
            LinePx(tex, 28, 48, 64, 42, new Color(0.36f, 0.24f, 0.10f), 3);
            FillRectPx(tex, 38, 46, 16, 5, new Color(1f, 0.54f, 0.24f));
            FillRectPx(tex, 41, 51, 10, 5, new Color(1f, 0.62f, 0.24f));
            FillRectPx(tex, 44, 56, 5, 5, new Color(1f, 0.85f, 0.30f));
            FillRectPx(tex, 45, 61, 3, 6, new Color(1f, 0.92f, 0.55f));
            DrawStickOn(tex, 12, 40, 42, new Color(0.48f, 0.90f, 0.90f), new Color(1f, 0.85f, 0.30f), 0, 1, "staff");
            DrawStickOn(tex, 46, 38, 40, new Color(1f, 0.85f, 0.30f), new Color(0.56f, 0.72f, 1f), 1, 2, "shield");
            DrawStickOn(tex, 80, 40, 42, new Color(0.79f, 0.60f, 1f), new Color(0.90f, 0.85f, 1f), 0, 1, "daggers");
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100f);
        }

        public static SpriteSet BuildAll()
        {
            var white = new Color(0.94f, 0.93f, 1f);
            var set = new SpriteSet
            {
                liraWalk = new[]
                {
                    StickSprite(48, 54, 48f, new Color(0.48f, 0.90f, 0.90f), new Color(1f, 0.85f, 0.30f), 0, 1, "staff"),
                    StickSprite(48, 54, 48f, new Color(0.48f, 0.90f, 0.90f), new Color(1f, 0.85f, 0.30f), 1, 1, "staff"),
                },
                brannWalk = new[]
                {
                    StickSprite(48, 54, 48f, new Color(1f, 0.85f, 0.30f), new Color(0.56f, 0.72f, 1f), 0, 2, "shield"),
                    StickSprite(48, 54, 48f, new Color(1f, 0.85f, 0.30f), new Color(0.56f, 0.72f, 1f), 1, 2, "shield"),
                },
                sefaWalk = new[]
                {
                    StickSprite(48, 54, 48f, new Color(0.79f, 0.60f, 1f), new Color(0.90f, 0.85f, 1f), 0, 1, "daggers"),
                    StickSprite(48, 54, 48f, new Color(0.79f, 0.60f, 1f), new Color(0.90f, 0.85f, 1f), 1, 1, "daggers"),
                },
                shadow = StickSprite(48, 54, 48f, white, white, 0, 1, ""),
                bat = StickSprite(56, 54, 48f, white, white, 0, 1, "wings"),
                golem = StickSprite(52, 56, 48f, white, white, 0, 2, "horns"),
                brute = StickSprite(52, 56, 48f, white, white, 0, 3, "horns"),
                splitter = StickSprite(52, 56, 48f, white, new Color(0.55f, 1f, 0.55f), 0, 2, "belly"),
                archer = StickSprite(48, 54, 48f, white, new Color(0.85f, 0.78f, 0.55f), 0, 1, "bow"),
                charger = StickSprite(50, 54, 48f, white, white, 0, 1, "horns", 0.12f),
                bomber = StickSprite(48, 54, 48f, white, new Color(1f, 0.70f, 0.30f), 0, 1, "belly"),
                spitter = StickSprite(48, 58, 48f, white, white, 0, 1, "longneck"),
                boss = StickSprite(64, 72, 32f, white, new Color(1f, 0.85f, 0.30f), 0, 2, "horns", 0f, true),
                eliteCharger = StickSprite(50, 54, 48f, white, white, 0, 1, "horns", 0.12f, true),
                eliteSummoner = StickSprite(48, 54, 48f, white, new Color(1f, 0.85f, 0.30f), 0, 1, "orb", 0f, true),
                eliteTank = StickSprite(52, 56, 48f, white, white, 0, 3, "horns", 0f, true),
                eliteBatQueen = StickSprite(56, 54, 48f, white, white, 0, 1, "wings", 0f, true),
                lantern = StickSprite(48, 56, 48f, white, new Color(1f, 0.85f, 0.30f), 0, 1, "orb"),
            };
            set.lira = set.liraWalk[0];
            set.brann = set.brannWalk[0];
            set.sefa = set.sefaWalk[0];
            Sprite Cc0(string n) => Resources.Load<Sprite>("CC0/" + n);
            var itemPal = Pal(('K', "#14101f"), ('G', "#f6c453"), ('D', "#6e4a1f"), ('F', "#b78cff"));
            set.chest = Cc0("chest") ?? Make(ChestMap, itemPal);
            set.potion = Cc0("potion") ?? Make(PotionMap, itemPal);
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
                case "bat": case "wisp": return set.bat;
                case "eliteBatQueen": return set.eliteBatQueen;
                case "golem": return set.golem;
                case "eliteTank": return set.eliteTank;
                case "splitter": return set.splitter;
                case "brute": return set.brute;
                case "bomber": return set.bomber;
                case "spitter": return set.spitter;
                case "archer": return set.archer;
                case "eliteSummoner": return set.eliteSummoner;
                case "charger": return set.charger;
                case "eliteCharger": return set.eliteCharger;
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
