using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Nocxur.Core;
using Nocxur.Data;
using Nocxur.Save;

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
        private Image fadeImage;
        private float fadeAlpha = 1f;

        private static string T(string key) => Localization.T(key);

        private void Start()
        {
            db = Resources.Load<GameDatabase>("GameDatabase");
            if (db == null) db = BalanceFactory.CreateDatabase();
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
            {
                var starTex = new Texture2D(4, 4, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
                for (int sx = 0; sx < 4; sx++) for (int sy = 0; sy < 4; sy++) starTex.SetPixel(sx, sy, Color.white);
                starTex.Apply();
                var starSprite = Sprite.Create(starTex, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 16f);
                var starRng = new Nocxur.Core.Rng(777);
                for (int i = 0; i < 46; i++)
                {
                    var star = new GameObject("Star");
                    star.transform.SetParent(bg.transform, false);
                    var img = star.AddComponent<Image>();
                    img.sprite = starSprite;
                    img.color = new Color(1f, 1f, 1f, starRng.Range(0.25f, 0.9f));
                    img.raycastTarget = false;
                    var srt = img.rectTransform;
                    srt.anchorMin = Vector2.zero;
                    srt.anchorMax = Vector2.zero;
                    srt.sizeDelta = new Vector2(starRng.Range(4f, 9f), starRng.Range(4f, 9f));
                    srt.anchoredPosition = new Vector2(starRng.Range(40f, 1880f), starRng.Range(40f, 1040f));
                }
                var moonGo = new GameObject("Moon");
                moonGo.transform.SetParent(bg.transform, false);
                var moonImg = moonGo.AddComponent<Image>();
                var moonTex = new Texture2D(32, 32, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
                for (int my = 0; my < 32; my++)
                {
                    for (int mx = 0; mx < 32; mx++)
                    {
                        float dx = (mx - 16f) / 16f;
                        float dy = (my - 16f) / 16f;
                        float d = Mathf.Sqrt(dx * dx + dy * dy);
                        float a = d <= 1f ? 1f : 0f;
                        float bite = ((mx - 22f) * (mx - 22f) + (my - 20f) * (my - 20f)) < 130f ? 0f : a;
                        moonTex.SetPixel(mx, my, new Color(0.965f, 0.769f, 0.325f, bite));
                    }
                }
                moonTex.Apply();
                moonImg.sprite = Sprite.Create(moonTex, new Rect(0, 0, 32, 32), new Vector2(0.5f, 0.5f), 16f);
                moonImg.raycastTarget = false;
                var mrt = moonImg.rectTransform;
                mrt.anchorMin = new Vector2(1f, 1f);
                mrt.anchorMax = new Vector2(1f, 1f);
                mrt.sizeDelta = new Vector2(220f, 220f);
                mrt.anchoredPosition = new Vector2(-170f, -140f);
            }
            var card = UiFactory.CenterPanel(bg.transform, "MenuCard", 1150f, 1000f);
            var list = UiFactory.VerticalList(card.transform);

            var title = UiFactory.MakeText(list.transform, T("title"), 72, UiFactory.Gold);
            title.GetComponent<LayoutElement>().preferredHeight = 96f;
            var tagline = UiFactory.MakeText(list.transform, T("tagline"), 28, UiFactory.Cyan);
            tagline.GetComponent<LayoutElement>().preferredHeight = 48f;

            walletText = UiFactory.MakeText(list.transform, "", 26, UiFactory.Gold);
            walletText.GetComponent<LayoutElement>().preferredHeight = 40f;
            selectionText = UiFactory.MakeText(list.transform, "", 24, new Color(0.66f, 0.72f, 0.87f));
            selectionText.GetComponent<LayoutElement>().preferredHeight = 40f;

            UiFactory.MakeButton(list.transform, T("startNight"), StartNight, 88f);
            continueButton = UiFactory.MakeButton(list.transform, T("continueRun"), ContinueRun, 64f);
            UiFactory.MakeButton(list.transform, T("dailyNight"), () =>
            {
                SessionConfig.DailyNight = true;
                StartNight();
            }, 76f);
            UiFactory.MakeButton(list.transform, T("area"), OpenAreaPanel, 64f);
            UiFactory.MakeButton(list.transform, T("character"), OpenCharacterPanel, 64f);
            UiFactory.MakeButton(list.transform, T("research"), OpenResearchPanel, 64f);
            UiFactory.MakeButton(list.transform, T("trial"), OpenTrialPanel, 64f);
            UiFactory.MakeButton(list.transform, T("book"), OpenBookPanel, 64f);
            UiFactory.MakeButton(list.transform, T("journal"), OpenJournalPanel, 64f);
            UiFactory.MakeButton(list.transform, T("settings"), OpenSettingsPanel, 64f);

            string hintText = T("menuHintTouch") + (UnityEngine.InputSystem.Keyboard.current != null ? " · " + T("menuHintKeys") : "");
            var hint = UiFactory.MakeText(list.transform, hintText, 24, new Color(0.56f, 0.63f, 0.79f));
            hint.GetComponent<LayoutElement>().preferredHeight = 84f;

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
        }

        private void RefreshMenuTexts()
        {
            if (walletText != null)
                walletText.text = $"{T("coins")}: {save.coins} · {T("research")}: {save.researchPoints} · {T("classPoints")}: {save.classPoints}";
            if (selectionText != null)
            {
                var area = db.Area(save.selectedArea);
                selectionText.text = $"{T("area")}: {T("area_" + save.selectedArea)} · {T("character")}: {save.selectedCharacter}";
                if (area == null) selectionText.text = string.Empty;
            }
            if (continueButton != null)
                continueButton.gameObject.SetActive(SaveSystem.ReadRestore() != null);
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
                    string label = $"{T("area_" + area.id)}  {status} {bestText}";
                    var btn = UiFactory.MakeButton(list, label, () =>
                    {
                        SessionConfig.AreaId = area.id;
                        Persist();
                        ClosePanel();
                    }, 64f);
                    btn.interactable = unlocked;
                }
            });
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
                    }, 64f);
                }
            });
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
                }
                UiFactory.MakeText(list, "Relic", 26, UiFactory.Cyan, TextAnchor.MiddleLeft).GetComponent<LayoutElement>().preferredHeight = 40f;
                foreach (var r in db.relics)
                {
                    var row = UiFactory.MakeText(list, T("relic_" + r.id), 24, UiFactory.TextWhite, TextAnchor.MiddleLeft);
                    row.GetComponent<LayoutElement>().preferredHeight = 40f;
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
                UiFactory.MakeText(list, "Ultimate", 26, UiFactory.Cyan, TextAnchor.MiddleLeft).GetComponent<LayoutElement>().preferredHeight = 40f;
                foreach (string line in new[]
                {
                    "Lira: light weapon, 50 mana, clear Hutan Senja.",
                    "Brann: orbit weapon, 500 kills, clear Hutan Senja.",
                    "Sefa: chain weapon, 50 mana, clear Hutan Senja.",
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
                        var row = UiFactory.MakeText(list, Humanize(entry), 26, UiFactory.TextWhite, TextAnchor.MiddleLeft);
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
            });
        }
    }
}
