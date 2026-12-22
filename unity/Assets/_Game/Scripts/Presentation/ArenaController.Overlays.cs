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
    public sealed partial class ArenaController : MonoBehaviour
    {
        private void HandleStateOverlays()
        {
            if (sim.State == SimState.LevelUp) ShowLevelUp();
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
                string pair = string.IsNullOrEmpty(wd.pairedPassive) ? "" : $" · {T("pairHint")}: {T("p_" + wd.pairedPassive)}";
                return $"{T("el_" + ElementKey(wd.element))} · Lv {lv} -> {nextLv} · DMG {dmg:0} · CD {wd.cooldown:0.0}s{pair}";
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
            bool firstTips = !save.tutorialDone;
            if (firstTips) { save.tutorialDone = true; SaveSystem.Persist(save); }
            ShowCards(T("chooseUpgrade") + (firstTips ? "\n" + T("tutCard") : ""), sim.PendingChoices, null, null);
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
            if (SessionConfig.DailyNight) results.coins = Mathf.RoundToInt(results.coins * 1.5f);
            ApplyResultsDelta(results);
            save.totalRuns += 1;
            save.recentRuns.Insert(0, new RecentRun
            {
                area = sim.Area.id,
                character = sim.Character.id,
                cause = string.IsNullOrEmpty(sim.DeathCause) ? "unknown" : sim.DeathCause,
                time = results.timeSurvived,
                level = results.level,
            });
            if (save.recentRuns.Count > 10) save.recentRuns.RemoveAt(10);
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
            if (SessionConfig.DailyNight)
            {
                var dailyText = UiFactory.MakeText(list.transform, T("dailyBonus"), 24, UiFactory.Gold, TextAnchor.MiddleCenter);
                dailyText.GetComponent<LayoutElement>().preferredHeight = 34f;
            }
            if (!results.won)
            {
                string cause = string.IsNullOrEmpty(sim.DeathCause) ? "unknown" : sim.DeathCause;
                var causeText = UiFactory.MakeText(list.transform, T("deadBy_" + cause), 26, new Color(0.85f, 0.75f, 0.85f), TextAnchor.MiddleCenter);
                causeText.GetComponent<LayoutElement>().preferredHeight = 40f;
                bool hasArmor = sim.Passives.ContainsKey("moonArmor") && sim.Passives["moonArmor"] > 0;
                string tipKey = cause == "meteor" ? "suggestMeteor" : (cause == "enemy" || cause == "bullet") && !hasArmor ? "suggestArmor" : cause == "enemy" ? "suggestKite" : "suggestDash";
                var tipText = UiFactory.MakeText(list.transform, T(tipKey), 22, new Color(0.7f, 0.8f, 0.9f), TextAnchor.MiddleCenter);
                tipText.GetComponent<LayoutElement>().preferredHeight = 34f;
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
    }
}
