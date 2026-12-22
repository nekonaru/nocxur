using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Nocxur.Core;
using Nocxur.Data;
using Nocxur.Save;
using Nocxur.Presentation;

namespace Nocxur.UI
{
    // Main menu scene controller. Builds the whole menu in code and wires the
    // same flows as the web build: wallet, area, character, research, trial,
    // book, journal, settings, start and restore-point continue.
    public sealed class MenuController : MonoBehaviour
    {
        private GameDatabase db;
        private SaveData save;
        private Transform root;
        private GameObject panelRoot;
        private Text walletText;
        private Text selectionText;
        private Button continueButton;
        private SpriteFactory.SpriteSet menuSprites;
        private Image fadeImage;
        private Image menuGlow;
        private float fadeAlpha = 1f;

        private static string T(string key) => Localization.T(key);

        private void Start()
        {
            db = Resources.Load<GameDatabase>("GameDatabase");
            if (db == null) db = BalanceFactory.CreateDatabase();
            menuSprites = SpriteFactory.BuildAll();
            save = SaveSystem.Load();
            Localization.CurrentLang = save.settings.lang;
            Application.targetFrameRate = save.settings.fpsCap > 0 ? save.settings.fpsCap : 60;
            UiFactory.ApplyTextScale(save.settings.textScale);
            QualitySettings.vSyncCount = 0;

            var canvas = UiFactory.MakeCanvas();
            root = canvas.transform;
            BuildMenu();
            save.selectedCharacter = SessionConfig.CharacterId;
            save.selectedArea = SessionConfig.AreaId;
            save.selectedTrial = SessionConfig.TrialId;
            RefreshMenuTexts();
        }

        private void BuildMenu()
        {
            var bg = UiFactory.Panel(root, "Background", UiFactory.Midnight, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            var bgImg = bg.GetComponent<Image>();
            if (bgImg != null)
            {
                bgImg.sprite = SpriteFactory.MenuBackground();
                bgImg.color = Color.white;
                bgImg.preserveAspect = false;
            }
            
            var glowTex = new Texture2D(64, 64, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear };
            for (int gy = 0; gy < 64; gy++)
            {
                for (int gx = 0; gx < 64; gx++)
                {
                    float gd = Mathf.Sqrt((gx - 32f) * (gx - 32f) + (gy - 32f) * (gy - 32f)) / 32f;
                    float ga = Mathf.Clamp01(1f - gd);
                    glowTex.SetPixel(gx, gy, new Color(1f, 0.62f, 0.25f, ga * ga * 0.55f));
                }
            }
            glowTex.Apply();
            var glowGo = new GameObject("FireGlow");
            glowGo.transform.SetParent(bg.transform, false);
            menuGlow = glowGo.AddComponent<Image>();
            menuGlow.sprite = Sprite.Create(glowTex, new Rect(0, 0, 64, 64), new Vector2(0.5f, 0.5f), 100f);
            menuGlow.color = Color.white;
            menuGlow.raycastTarget = false;
            menuGlow.rectTransform.anchorMin = new Vector2(0.09f, 0.16f);
            menuGlow.rectTransform.anchorMax = new Vector2(0.09f, 0.16f);
            menuGlow.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            menuGlow.rectTransform.sizeDelta = new Vector2(260f, 190f);
            var card = UiFactory.CenterPanel(bg.transform, "MenuCard", 1150f, 1000f);
            var cardImg = card.GetComponent<Image>();
            if (cardImg != null) cardImg.color = new Color(0.05f, 0.06f, 0.12f, 0.82f);
            var list = UiFactory.VerticalList(card.transform);

            var title = UiFactory.MakeText(list.transform, T("title"), 72, UiFactory.Gold);
            title.GetComponent<LayoutElement>().preferredHeight = 96f;
            var titleOutline = title.gameObject.AddComponent<Outline>();
            titleOutline.effectColor = new Color(0.02f, 0.01f, 0.08f, 0.9f);
            titleOutline.effectDistance = new Vector2(4f, -4f);
            var tagline = UiFactory.MakeText(list.transform, T("tagline"), 28, UiFactory.Cyan);
            tagline.GetComponent<LayoutElement>().preferredHeight = 48f;

            walletText = UiFactory.MakeText(list.transform, "", 26, UiFactory.Gold);
            walletText.GetComponent<LayoutElement>().preferredHeight = 40f;
            selectionText = UiFactory.MakeText(list.transform, "", 24, new Color(0.66f, 0.72f, 0.87f));
            selectionText.GetComponent<LayoutElement>().preferredHeight = 40f;

            UiFactory.MakeButton(list.transform, T("startNight"), StartNight, 104f, SpriteFactory.MenuIcon(menuSprites, "play"));
            continueButton = UiFactory.MakeButton(list.transform, T("continueRun"), ContinueRun, 64f, SpriteFactory.MenuIcon(menuSprites, "arrow"));
            UiFactory.MakeButton(list.transform, T("dailyNight"), () =>
            {
                SessionConfig.DailyNight = true;
                StartNight();
            }, 88f, SpriteFactory.MenuIcon(menuSprites, "calendar"));
            UiFactory.MakeButton(list.transform, T("area"), OpenAreaPanel, 72f, SpriteFactory.MenuIcon(menuSprites, "map"));
            UiFactory.MakeButton(list.transform, T("character"), OpenCharacterPanel, 72f, SpriteFactory.MenuIcon(menuSprites, "person"));
            UiFactory.MakeButton(list.transform, T("research"), OpenResearchPanel, 72f, SpriteFactory.MenuIcon(menuSprites, "flask"));
            UiFactory.MakeButton(list.transform, T("trial"), OpenTrialPanel, 72f, SpriteFactory.MenuIcon(menuSprites, "skull"));
            UiFactory.MakeButton(list.transform, T("book"), OpenBookPanel, 72f, SpriteFactory.MenuIcon(menuSprites, "book"));
            UiFactory.MakeButton(list.transform, T("journal"), OpenJournalPanel, 72f, SpriteFactory.MenuIcon(menuSprites, "scroll"));
            UiFactory.MakeButton(list.transform, T("feedback"), OpenFeedbackPanel, 64f, SpriteFactory.MenuIcon(menuSprites, "scroll"));
            UiFactory.MakeButton(list.transform, T("settings"), OpenSettingsPanel, 64f, SpriteFactory.MenuIcon(menuSprites, "gear"));

            string hintText = T("menuHintTouch") + (UnityEngine.InputSystem.Keyboard.current != null ? " · " + T("menuHintKeys") : "");
            var hint = UiFactory.MakeText(list.transform, hintText, 24, new Color(0.56f, 0.63f, 0.79f));
            hint.GetComponent<LayoutElement>().preferredHeight = 84f;
            var versionText = UiFactory.MakeText(list.transform, "v" + Application.version, 20, new Color(0.5f, 0.55f, 0.7f));
            versionText.GetComponent<LayoutElement>().preferredHeight = 32f;

            var fadeGo = new GameObject("Fade");
            fadeGo.transform.SetParent(root, false);
            fadeImage = fadeGo.AddComponent<Image>();
            fadeImage.color = new Color(0f, 0f, 0f, 1f);
            fadeImage.raycastTarget = false;
            UiFactory.SetRect(fadeImage.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            panelRoot = new GameObject("PanelRoot");
            panelRoot.transform.SetParent(root, false);
            panelRoot.SetActive(false);
            var prt = panelRoot.AddComponent<RectTransform>();
            UiFactory.SetRect(prt, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            var pimg = panelRoot.AddComponent<Image>();
            pimg.color = new Color(0.016f, 0.012f, 0.047f, 0.72f);
            pimg.raycastTarget = true;
        }

        private void Update()
        {
            if (fadeImage != null && fadeImage.gameObject.activeSelf)
            {
                fadeAlpha = Mathf.Max(0f, fadeAlpha - Time.deltaTime * 2.2f);
                fadeImage.color = new Color(0f, 0f, 0f, fadeAlpha);
                if (fadeAlpha <= 0f) fadeImage.gameObject.SetActive(false);
            }
            if (menuGlow != null)
            {
                float pulse = 0.82f + 0.18f * Mathf.Sin(Time.time * 7f);
                menuGlow.rectTransform.localScale = new Vector3(pulse, pulse, 1f);
            }
        }

        private string NextGoalText()
        {
            foreach (var c in db.characters)
            {
                if (save.unlockedCharacters.Contains(c.id)) continue;
                int cost = c.id == "brann" ? 300 : c.id == "sefa" ? 600 : 0;
                if (cost > 0) return $"{T("nextGoal")}: {c.id} ({cost} {T("coins")})";
            }
            foreach (var a in db.areas)
            {
                if (AreaUnlocked(a.id)) continue;
                return $"{T("nextGoal")}: {AreaDisplayName(a.id)} ({T("clearPrev")})";
            }
            return "";
        }

        private void RefreshMenuTexts()
        {
            if (walletText != null)
                walletText.text = $"{T("coins")}: {save.coins} · {T("research")}: {save.researchPoints} · {T("classPoints")}: {save.classPoints}";
            if (selectionText != null)
            {
                var area = db.Area(save.selectedArea);
                selectionText.text = $"{T("area")}: {AreaDisplayName(save.selectedArea)} · {T("character")}: {save.selectedCharacter}";
                string goal = NextGoalText();
                if (!string.IsNullOrEmpty(goal)) selectionText.text += " · " + goal;
                if (area == null) selectionText.text = string.Empty;
            }
            if (continueButton != null)
            {
                string restoreJson = SaveSystem.ReadRestore();
                continueButton.gameObject.SetActive(restoreJson != null);
                if (restoreJson != null)
                {
                    var snap = JsonUtility.FromJson<RestoreSnapshot>(restoreJson);
                    var contLabel = continueButton.GetComponentInChildren<Text>();
                    if (contLabel != null) contLabel.text = $"{T("continueRun")} · {FormatTime(snap != null ? (int)snap.time : 0)}";
                }
            }
        }

        private void Persist()
        {
            save.selectedCharacter = SessionConfig.CharacterId;
            save.selectedArea = SessionConfig.AreaId;
            save.selectedTrial = SessionConfig.TrialId;
            SaveSystem.Persist(save);
        }

        private void StartNight()
        {
            SessionConfig.ResumeFromRestore = false;
            if (!SessionConfig.DailyNight) SessionConfig.DailyNight = false;
            SessionConfig.RestoreJson = null;
            Persist();
            SceneManager.LoadScene("Arena");
        }

        private void ContinueRun()
        {
            var json = SaveSystem.ReadRestore();
            if (json == null) return;
            SessionConfig.DailyNight = false;
            SessionConfig.ResumeFromRestore = true;
            SessionConfig.RestoreJson = json;
            SceneManager.LoadScene("Arena");
        }

        private void ShowPanel(string title, System.Action<Transform> build)
        {
            foreach (Transform child in panelRoot.transform) Destroy(child.gameObject);
            panelRoot.SetActive(true);
            var card = UiFactory.CenterPanel(panelRoot.transform, "Panel", 820f, 900f);
            var list = UiFactory.VerticalList(card.transform);
            var head = new GameObject("Head");
            head.transform.SetParent(list.transform, false);
            var hLayout = head.AddComponent<HorizontalLayoutGroup>();
            hLayout.spacing = 12f;
            head.AddComponent<LayoutElement>().preferredHeight = 64f;
            var titleText = UiFactory.MakeText(head.transform, title, 36, UiFactory.Gold, TextAnchor.MiddleLeft);
            titleText.GetComponent<LayoutElement>().flexibleWidth = 1f;
            UiFactory.MakeButton(head.transform, T("close"), ClosePanel, 56f);
            var scrollGo = new GameObject("Scroll");
            scrollGo.transform.SetParent(list.transform, false);
            scrollGo.AddComponent<LayoutElement>().preferredHeight = 700f;
            var scroll = scrollGo.AddComponent<ScrollRect>();
            scroll.horizontal = false;
            var content = UiFactory.VerticalList(scrollGo.transform);
            scroll.content = content.GetComponent<RectTransform>();
            var fitter = content.AddComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            build(content.transform);
        }

        private void ClosePanel()
        {
            panelRoot.SetActive(false);
            foreach (Transform child in panelRoot.transform) Destroy(child.gameObject);
            RefreshMenuTexts();
        }

        private bool AreaUnlocked(string areaId)
        {
            if (areaId == "hutanSenja") return true;
            if (areaId == "reruntuhanKristal") return save.areasCleared.Contains("hutanSenja");
            if (areaId == "danauCermin") return save.areasCleared.Contains("reruntuhanKristal");
            if (areaId == "kawahBara") return save.areasCleared.Contains("danauCermin");
            return save.areasCleared.Contains("hutanSenja");
        }

        private void OpenAreaPanel()
        {
            ShowPanel(T("area"), (list) =>
            {
                foreach (var area in db.areas)
                {
                    bool unlocked = AreaUnlocked(area.id);
                    bool cleared = save.areasCleared.Contains(area.id);
                    int best = save.areaBest.TryGetValue(area.id, out int b) ? b : 0;
                    string status = !unlocked ? T("locked") : cleared ? T("cleared") + " · " + T("infinite") : "";
                    string bestText = best > 0 ? $"{T("best")}: {FormatTime(best)}" : "";
                    string label = $"{AreaDisplayName(area.id)}  {status} {bestText}";
                    var btn = UiFactory.MakeButton(list, label, () =>
                    {
                        SessionConfig.AreaId = area.id;
                        Persist();
                        ClosePanel();
                    }, 64f);
                    btn.interactable = unlocked;
                    var thumbGo = new GameObject("AreaThumb");
                    thumbGo.transform.SetParent(btn.transform, false);
                    var thumbImg = thumbGo.AddComponent<Image>();
                    thumbImg.sprite = SpriteFactory.AreaThumb(area.id);
                    thumbImg.raycastTarget = false;
                    thumbImg.rectTransform.anchorMin = new Vector2(0f, 0.5f);
                    thumbImg.rectTransform.anchorMax = new Vector2(0f, 0.5f);
                    thumbImg.rectTransform.pivot = new Vector2(0.5f, 0.5f);
                    thumbImg.rectTransform.anchoredPosition = new Vector2(58f, 0f);
                    thumbImg.rectTransform.sizeDelta = new Vector2(84f, 48f);
                    var btnText = btn.GetComponentInChildren<Text>();
                    if (btnText != null) btnText.rectTransform.offsetMin = new Vector2(110f, btnText.rectTransform.offsetMin.y);
                }
            });
        }

        private string AreaDisplayName(string areaId)
        {
            foreach (var a in db.areas)
                if (a.id == areaId && !string.IsNullOrEmpty(a.nameKey)) return T(a.nameKey);
            return T("area_" + areaId);
        }

        private static string FormatTime(int sec)
        {
            return $"{sec / 60:00}:{sec % 60:00}";
        }

        private void OpenCharacterPanel()
        {
            ShowPanel(T("character"), (list) =>
            {
                foreach (var c in db.characters)
                {
                    bool owned = save.unlockedCharacters.Contains(c.id);
                    int costCoins = c.id == "brann" ? 300 : c.id == "sefa" ? 600 : 0;
                    int costClass = c.id == "brann" ? 1 : c.id == "sefa" ? 3 : 0;
                    string label;
                    System.Action action;
                    bool interactable;
                    if (owned)
                    {
                        label = $"{c.id} · {T("w_" + c.weaponId)} · {T("owned")}";
                        action = () => { SessionConfig.CharacterId = c.id; Persist(); ClosePanel(); };
                        interactable = true;
                    }
                    else
                    {
                        label = $"{c.id} · {costCoins} {T("coins")} + {costClass} {T("classPoints")}";
                        action = () =>
                        {
                            save.coins -= costCoins;
                            save.classPoints -= costClass;
                            save.unlockedCharacters.Add(c.id);
                            SessionConfig.CharacterId = c.id;
                            Persist();
                            ClosePanel();
                        };
                        interactable = save.coins >= costCoins && save.classPoints >= costClass;
                    }
                    var btn = UiFactory.MakeButton(list, label, action, 64f);
                    btn.interactable = interactable;
                    var portraitGo = new GameObject("Portrait");
                    portraitGo.transform.SetParent(btn.transform, false);
                    var portraitImg = portraitGo.AddComponent<Image>();
                    portraitImg.sprite = SpriteFactory.ForCharacter(menuSprites, c.id);
                    portraitImg.raycastTarget = false;
                    portraitImg.rectTransform.anchorMin = new Vector2(0f, 0.5f);
                    portraitImg.rectTransform.anchorMax = new Vector2(0f, 0.5f);
                    portraitImg.rectTransform.pivot = new Vector2(0.5f, 0.5f);
                    portraitImg.rectTransform.anchoredPosition = new Vector2(42f, 0f);
                    portraitImg.rectTransform.sizeDelta = new Vector2(44f, 52f);
                    var charBtnText = btn.GetComponentInChildren<Text>();
                    if (charBtnText != null) charBtnText.rectTransform.offsetMin = new Vector2(76f, charBtnText.rectTransform.offsetMin.y);
                    if (owned)
                    {
                        string charId = c.id;
                        int tier = save.classPaths.TryGetValue(charId, out int existing) ? existing : 0;
                        if (tier < 3)
                        {
                            int[] costs = { 1, 2, 3 };
                            int cost = costs[tier];
                            var pathBtn = UiFactory.MakeButton(list, $"{T("classPathBuy")} {charId} {tier}/3 · {cost} {T("classPoints")}", () =>
                            {
                                save.classPoints -= cost;
                                save.classPaths[charId] = tier + 1;
                                Persist();
                                OpenCharacterPanel();
                            }, 56f);
                            pathBtn.interactable = save.classPoints >= cost;
                        }
                    }
                }
            });
        }

        private void OpenResearchPanel()
        {
            ShowPanel($"{T("research")} · {save.researchPoints} {T("points")}", (list) =>
            {
                var branches = new List<string>();
                var byBranch = new Dictionary<string, List<ResearchNodeData>>();
                foreach (var node in db.researchNodes)
                {
                    if (!byBranch.TryGetValue(node.branch, out var arr)) { arr = new List<ResearchNodeData>(); byBranch[node.branch] = arr; branches.Add(node.branch); }
                    arr.Add(node);
                }
                foreach (var branch in branches)
                {
                    var header = UiFactory.MakeText(list, branch, 26, UiFactory.Cyan, TextAnchor.MiddleLeft);
                    header.GetComponent<LayoutElement>().preferredHeight = 40f;
                    foreach (var node in byBranch[branch])
                    {
                        int tier = save.researchOwned.TryGetValue(node.id, out int t) ? t : 0;
                        bool maxed = tier >= 5;
                        bool prevOwned = node.tier == 1 || (save.researchOwned.TryGetValue(branch + "_" + (node.tier - 1), out int pt) && pt > 0);
                        string label = maxed ? $"{branch} {tier}/5 {T("maxTier")}" : $"{branch} {tier}/5 · {node.cost} {T("points")}";
                        var btn = UiFactory.MakeButton(list, label, () =>
                        {
                            save.researchPoints -= node.cost;
                            save.researchOwned[node.id] = tier + 1;
                            Persist();
                            OpenResearchPanel();
                        }, 56f);
                        btn.interactable = !maxed && prevOwned && save.researchPoints >= node.cost;
                    }
                }
            });
        }

        private void OpenTrialPanel()
        {
            ShowPanel(T("trial"), (list) =>
            {
                foreach (var trial in db.trials)
                {
                    string id = trial.id;
                    UiFactory.MakeButton(list, T("trial_" + id), () =>
                    {
                        SessionConfig.TrialId = id;
                        Persist();
                        ClosePanel();
                    }, 64f, SpriteFactory.MenuIcon(menuSprites, "skull"));
                }
            });
        }

        private static Color ElementTint(ElementId element)
        {
            switch (element)
            {
                case ElementId.Fire:
                case ElementId.Lava:
                case ElementId.EmberStorm: return new Color(1f, 0.54f, 0.24f);
                case ElementId.Water:
                case ElementId.Ice:
                case ElementId.Steam: return new Color(0.30f, 0.70f, 1f);
                case ElementId.Earth:
                case ElementId.Crystal: return new Color(0.79f, 0.63f, 0.42f);
                case ElementId.Wind: return new Color(0.48f, 0.90f, 0.79f);
                case ElementId.Lightning:
                case ElementId.Storm:
                case ElementId.Tempest: return new Color(1f, 0.89f, 0.37f);
                case ElementId.Light:
                case ElementId.Solar: return new Color(1f, 0.85f, 0.45f);
                default: return Color.white;
            }
        }

        private void OpenBookPanel()
        {
            ShowPanel(T("book"), (list) =>
            {
                var discovered = new HashSet<string>(save.bookSeen);
                UiFactory.MakeText(list, T("weaponNew"), 26, UiFactory.Cyan, TextAnchor.MiddleLeft).GetComponent<LayoutElement>().preferredHeight = 40f;
                foreach (var w in db.weapons)
                {
                    bool seen = discovered.Contains(w.id);
                    var row = UiFactory.MakeText(list, seen ? T("w_" + w.id) : "???", 26, UiFactory.TextWhite, TextAnchor.MiddleLeft);
                    row.GetComponent<LayoutElement>().preferredHeight = 44f;
                    if (seen)
                    {
                        var bookIconGo = new GameObject("BookIcon");
                        bookIconGo.transform.SetParent(row.transform, false);
                        var bookIconImg = bookIconGo.AddComponent<Image>();
                        bookIconImg.sprite = SpriteFactory.ElementSprite(menuSprites, w.element);
                        bookIconImg.color = ElementTint(w.element);
                        bookIconImg.raycastTarget = false;
                        bookIconImg.rectTransform.anchorMin = new Vector2(0f, 0.5f);
                        bookIconImg.rectTransform.anchorMax = new Vector2(0f, 0.5f);
                        bookIconImg.rectTransform.pivot = new Vector2(0.5f, 0.5f);
                        bookIconImg.rectTransform.anchoredPosition = new Vector2(24f, 0f);
                        bookIconImg.rectTransform.sizeDelta = new Vector2(30f, 30f);
                        row.rectTransform.offsetMin = new Vector2(48f, row.rectTransform.offsetMin.y);
                    }
                }
                UiFactory.MakeText(list, T("relics"), 26, UiFactory.Cyan, TextAnchor.MiddleLeft).GetComponent<LayoutElement>().preferredHeight = 40f;
                foreach (var r in db.relics)
                {
                    var row = UiFactory.MakeText(list, T("relic_" + r.id), 24, UiFactory.TextWhite, TextAnchor.MiddleLeft);
                    row.GetComponent<LayoutElement>().preferredHeight = 40f;
                    var relicBookIconGo = new GameObject("BookRelicIcon");
                    relicBookIconGo.transform.SetParent(row.transform, false);
                    var relicBookIconImg = relicBookIconGo.AddComponent<Image>();
                    relicBookIconImg.sprite = SpriteFactory.RelicIcon(menuSprites, r.id);
                    relicBookIconImg.raycastTarget = false;
                    relicBookIconImg.rectTransform.anchorMin = new Vector2(0f, 0.5f);
                    relicBookIconImg.rectTransform.anchorMax = new Vector2(0f, 0.5f);
                    relicBookIconImg.rectTransform.pivot = new Vector2(0.5f, 0.5f);
                    relicBookIconImg.rectTransform.anchoredPosition = new Vector2(24f, 0f);
                    relicBookIconImg.rectTransform.sizeDelta = new Vector2(28f, 28f);
                    row.rectTransform.offsetMin = new Vector2(48f, row.rectTransform.offsetMin.y);
                }
                UiFactory.MakeText(list, T("fusion"), 26, UiFactory.Cyan, TextAnchor.MiddleLeft).GetComponent<LayoutElement>().preferredHeight = 40f;
                foreach (var pair in BalanceFactory.Fusions())
                {
                    string pairKey = pair.Key;
                    string[] elements = pairKey.Split('|');
                    var ids = new List<string>();
                    foreach (string el in elements)
                    {
                        foreach (var wd in db.weapons)
                        {
                            if (wd.element.ToString().ToLowerInvariant() == el) { ids.Add(wd.id); break; }
                        }
                    }
                    ids.Sort();
                    string weaponPair = string.Join("|", ids);
                    bool marked = save.bookmarksFusion.Contains(weaponPair);
                    string fusionLabel = T("fusion_" + pair.Value.ToString());
                    string capturedPair = weaponPair;
                    UiFactory.MakeButton(list, $"{fusionLabel} · {pairKey}: {(marked ? T("on") : T("off"))}", () =>
                    {
                        if (save.bookmarksFusion.Contains(capturedPair)) save.bookmarksFusion.Remove(capturedPair);
                        else save.bookmarksFusion.Add(capturedPair);
                        Persist();
                        OpenBookPanel();
                    }, 56f);
                }
                UiFactory.MakeText(list, T("ultimate"), 26, UiFactory.Cyan, TextAnchor.MiddleLeft).GetComponent<LayoutElement>().preferredHeight = 40f;
                foreach (string line in new[]
                {
                    T("ultCondLira"),
                    T("ultCondBrann"),
                    T("ultCondSefa"),
                })
                {
                    var row = UiFactory.MakeText(list, line, 22, UiFactory.TextWhite, TextAnchor.MiddleLeft);
                    row.GetComponent<LayoutElement>().preferredHeight = 40f;
                }
            });
        }

        private void OpenJournalPanel()
        {
            ShowPanel(T("journal"), (list) =>
            {
                if (save.journal == null || save.journal.Count == 0)
                {
                    var empty = UiFactory.MakeText(list, T("lockedEntry"), 26, UiFactory.TextWhite, TextAnchor.MiddleLeft);
                    empty.GetComponent<LayoutElement>().preferredHeight = 44f;
                }
                else
                {
                    foreach (var entry in save.journal)
                    {
                        var row = UiFactory.MakeText(list, JournalLabel(entry), 26, UiFactory.TextWhite, TextAnchor.MiddleLeft);
                        row.GetComponent<LayoutElement>().preferredHeight = 44f;
                    }
                }
            });
        }

        private static string Humanize(string id)
        {
            if (string.IsNullOrEmpty(id)) return id;
            string spaced = id.Replace('_', ' ');
            return char.ToUpperInvariant(spaced[0]) + spaced.Substring(1);
        }

        private string JournalLabel(string id)
        {
            if (id == "boss_kill") return T("bossDefeated");
            if (id != null && id.StartsWith("elite_"))
            {
                bool killed = id.EndsWith("_kill");
                string type = killed ? id.Substring(6, id.Length - 11) : id.Substring(6);
                string key = null;
                switch (type)
                {
                    case "eliteCharger": key = "elite_ashKnight"; break;
                    case "eliteSummoner": key = "elite_mistWitch"; break;
                    case "eliteTank": key = "elite_crackedGolem"; break;
                    case "eliteBatQueen": key = "elite_batQueen"; break;
                }
                if (key != null) return killed ? T(key) + " " + T("journalDefeated") : T(key);
            }
            return Humanize(id);
        }

        private void OpenFeedbackPanel()
        {
            ShowPanel(T("feedbackTitle"), (list) =>
            {
                var hint = UiFactory.MakeText(list, T("feedbackHint"), 24, new Color(0.66f, 0.72f, 0.87f), TextAnchor.MiddleLeft);
                hint.GetComponent<LayoutElement>().preferredHeight = 60f;
                string summary = FeedbackSummary();
                var body = UiFactory.MakeText(list, summary, 20, UiFactory.TextWhite, TextAnchor.UpperLeft);
                body.GetComponent<LayoutElement>().preferredHeight = 220f;
                UiFactory.MakeButton(list, T("feedbackCopy"), () =>
                {
                    GUIUtility.systemCopyBuffer = summary;
                    OpenFeedbackPanel();
                }, 64f);
            });
        }

        private string FeedbackSummary()
        {
            var sb = new System.Text.StringBuilder();
            sb.AppendLine("Nocxur v" + Application.version);
            sb.AppendLine(SystemInfo.deviceModel + " · " + SystemInfo.operatingSystem);
            sb.AppendLine(T("feedbackRuns") + ": " + save.totalRuns);
            foreach (var run in save.recentRuns)
            {
                sb.AppendLine("- " + run.area + " / " + run.character + " / " + (run.time / 60).ToString("00") + ":" + (run.time % 60).ToString("00") + " / Lv " + run.level + " / " + T("deadBy_" + run.cause));
            }
            if (save.recentRuns.Count == 0) sb.Append(T("feedbackEmpty"));
            return sb.ToString();
        }

        private void OpenSettingsPanel()
        {
            ShowPanel(T("settings"), (list) =>
            {
                UiFactory.MakeButton(list, $"{T("settingsLang")}: {(save.settings.lang == "en" ? "English" : "Bahasa Indonesia")}", () =>
                {
                    save.settings.lang = save.settings.lang == "en" ? "id" : "en";
                    Localization.CurrentLang = save.settings.lang;
                    Persist();
                    OpenSettingsPanel();
                    RefreshMenuTexts();
                }, 64f);
                UiFactory.MakeButton(list, $"{T("settingsSound")}: {(save.settings.sound ? T("on") : T("off"))}", () =>
                {
                    save.settings.sound = !save.settings.sound;
                    Persist();
                    OpenSettingsPanel();
                }, 64f);
                UiFactory.MakeButton(list, $"{T("settingsVibration")}: {(save.settings.vibration ? T("on") : T("off"))}", () =>
                {
                    save.settings.vibration = !save.settings.vibration;
                    Persist();
                    OpenSettingsPanel();
                }, 64f);
                UiFactory.MakeButton(list, $"{T("settingsShake")}: {(save.settings.shake ? T("on") : T("off"))}", () =>
                {
                    save.settings.shake = !save.settings.shake;
                    Persist();
                    OpenSettingsPanel();
                }, 64f);
                UiFactory.MakeButton(list, $"{T("settingsDamage")}: {(save.settings.showDamage ? T("on") : T("off"))}", () =>
                {
                    save.settings.showDamage = !save.settings.showDamage;
                    Persist();
                    OpenSettingsPanel();
                }, 64f);
                UiFactory.MakeButton(list, $"{T("settingsColorblind")}: {(save.settings.colorblind ? T("on") : T("off"))}", () =>
                {
                    save.settings.colorblind = !save.settings.colorblind;
                    Persist();
                    OpenSettingsPanel();
                }, 64f);
                UiFactory.MakeButton(list, $"{T("settingsMusic")}: {(save.settings.music ? T("on") : T("off"))}", () =>
                {
                    save.settings.music = !save.settings.music;
                    Persist();
                    OpenSettingsPanel();
                }, 64f);
                UiFactory.MakeButton(list, $"{T("settingsMusicVol")}: {Mathf.RoundToInt(save.settings.musicVol * 100)}%", () =>
                {
                    save.settings.musicVol = save.settings.musicVol >= 1f ? 0f : Mathf.Min(1f, save.settings.musicVol + 0.2f);
                    Persist();
                    OpenSettingsPanel();
                }, 64f);
                UiFactory.MakeButton(list, $"{T("settingsSfxVol")}: {Mathf.RoundToInt(save.settings.sfxVol * 100)}%", () =>
                {
                    save.settings.sfxVol = save.settings.sfxVol >= 1f ? 0f : Mathf.Min(1f, save.settings.sfxVol + 0.2f);
                    Persist();
                    OpenSettingsPanel();
                }, 64f);
                UiFactory.MakeButton(list, $"{T("settingsDash")}: {(save.settings.dashEnabled ? T("on") : T("off"))}", () =>
                {
                    save.settings.dashEnabled = !save.settings.dashEnabled;
                    Persist();
                    OpenSettingsPanel();
                }, 64f);
                UiFactory.MakeButton(list, $"{T("settingsFps")}: {save.settings.fpsCap}", () =>
                {
                    save.settings.fpsCap = save.settings.fpsCap == 60 ? 30 : 60;
                    Application.targetFrameRate = save.settings.fpsCap;
                    Persist();
                    OpenSettingsPanel();
                }, 64f);
                UiFactory.MakeButton(list, $"{T("settingsQuality")}: {T(save.settings.effectQuality == "minimal" ? "qualityMinimal" : "qualityFull")}", () =>
                {
                    save.settings.effectQuality = save.settings.effectQuality == "minimal" ? "full" : "minimal";
                    Persist();
                    OpenSettingsPanel();
                }, 64f);
                var joy = UiFactory.MakeButton(list, $"{T("settingsJoystick")}: {save.settings.joystickSize:0.0}", () =>
                {
                    save.settings.joystickSize = save.settings.joystickSize >= 1.5f ? 0.7f : save.settings.joystickSize + 0.2f;
                    Persist();
                    OpenSettingsPanel();
                }, 64f);
                var txt = UiFactory.MakeButton(list, $"{T("settingsText")}: {save.settings.textScale:0.0}", () =>
                {
                    save.settings.textScale = save.settings.textScale >= 1.4f ? 0.9f : save.settings.textScale + 0.1f;
                    UiFactory.ApplyTextScale(save.settings.textScale);
                    Persist();
                    OpenSettingsPanel();
                }, 64f);
                UiFactory.MakeText(list.transform, T("version") + ": " + Application.version, 24, UiFactory.TextWhite, TextAnchor.MiddleCenter);
            });
        }
    }
}
