using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Nocxur.Core;
using Nocxur.Data;
using Nocxur.Save;
using Nocxur.Sim;
using Nocxur.UI;

namespace Nocxur.Presentation
{
    public sealed partial class ArenaController : MonoBehaviour
    {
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

            scratchElites.Clear();
            foreach (var e in sim.Enemies) if (e.elite || e.type == "boss") scratchElites.Add(e);
            SyncDictionary(auraViews, scratchElites, e => e.id, (e, go) =>
            {
                if (!auraSrs.TryGetValue(e.id, out var sr)) { sr = go.GetComponent<SpriteRenderer>(); auraSrs[e.id] = sr; }
                sr.sprite = circleSprite;
                float pulse = 0.6f + 0.4f * Mathf.Sin(Time.time * 5f + e.id);
                bool boss = e.type == "boss";
                sr.color = boss ? new Color(1f, 0.85f, 0.3f, 0.2f + pulse * 0.18f) : new Color(0.79f, 0.6f, 1f, 0.16f + pulse * 0.14f);
                float aw = (e.radius * 3.2f) / Scale;
                go.transform.localScale = new Vector3(aw, aw * 0.5f, 1f);
                go.transform.position = ToWorld(e.x, e.y) + new Vector3(0f, -e.radius / Scale, 0f);
                sr.sortingOrder = 2;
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
            PruneCache(auraSrs, scratchElites, e => e.id);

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
    }
}
