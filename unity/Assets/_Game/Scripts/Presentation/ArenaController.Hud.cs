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
            tutorialText = UiFactory.MakeText(root, "", 24, UiFactory.Cyan);
            tutorialText.rectTransform.anchorMin = new Vector2(0.5f, 0f);
            tutorialText.rectTransform.anchorMax = new Vector2(0.5f, 0f);
            tutorialText.rectTransform.pivot = new Vector2(0.5f, 0f);
            tutorialText.rectTransform.anchoredPosition = new Vector2(0f, 150f);
            tutorialText.rectTransform.sizeDelta = new Vector2(900f, 40f);
            tutorialText.gameObject.SetActive(false);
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
            if (tutorialText != null)
            {
                bool showTut = !save.tutorialDone && sim.State == SimState.Running && sim.Time < 12f;
                if (showTut)
                {
                    string tutKey = sim.Time < 4f ? "tutMove" : sim.Time < 8f ? "tutAuto" : "tutGem";
                    string tutTxt = T(tutKey);
                    if (tutorialText.text != tutTxt) tutorialText.text = tutTxt;
                }
                if (tutorialText.gameObject.activeSelf != showTut) tutorialText.gameObject.SetActive(showTut);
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
    }
}
