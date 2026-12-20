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
        private Color ElementColor(ElementId element)
        {
            if (save.settings.colorblind)
            {
                // Okabe-Ito inspired palette, distinguishable with red-green color blindness.
                switch (element)
                {
                    case ElementId.Fire: return new Color(0.84f, 0.37f, 0f);
                    case ElementId.Water: return new Color(0f, 0.45f, 0.70f);
                    case ElementId.Earth: return new Color(0.55f, 0.32f, 0.04f);
                    case ElementId.Wind: return new Color(0f, 0.62f, 0.45f);
                    case ElementId.Lightning: return new Color(0.90f, 0.62f, 0f);
                    case ElementId.Light: return new Color(0.94f, 0.89f, 0.26f);
                    case ElementId.Ice: return new Color(0.34f, 0.71f, 0.91f);
                    default: return Color.white;
                }
            }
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
    }
}
