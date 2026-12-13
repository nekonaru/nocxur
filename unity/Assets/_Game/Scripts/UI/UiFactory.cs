using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace Nocxur.UI
{
    // Builds all UI from code. Scenes stay minimal bootstraps, which keeps the
    // batchmode setup script simple and the layouts identical across scenes.
    public static class UiFactory
    {
        public static readonly Color Night = new Color(0.106f, 0.063f, 0.204f, 0.95f);
        public static readonly Color Midnight = new Color(0.059f, 0.106f, 0.239f, 1f);
        public static readonly Color Gold = new Color(0.965f, 0.769f, 0.325f);
        public static readonly Color Cyan = new Color(0.369f, 0.902f, 0.902f);
        public static readonly Color PanelBg = new Color(0.067f, 0.047f, 0.149f, 0.94f);
        public static readonly Color ButtonBg = new Color(0.106f, 0.063f, 0.204f, 0.95f);
        public static readonly Color TextWhite = new Color(0.933f, 0.949f, 1f);

        private static Font cachedFont;

        public static Font DefaultFont()
        {
            if (cachedFont != null) return cachedFont;
            cachedFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (cachedFont == null) cachedFont = Resources.GetBuiltinResource<Font>("Arial.ttf");
            return cachedFont;
        }

        public static Canvas MakeCanvas()
        {
            var go = new GameObject("Canvas");
            var canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = go.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            // Match height fully: landscape phones vary in width, and
            // constant-height scaling keeps touch targets a consistent size.
            scaler.matchWidthOrHeight = 1f;
            go.AddComponent<GraphicRaycaster>();
            // EventSystem lives with the canvas for pointer input.
            if (UnityEngine.EventSystems.EventSystem.current == null)
            {
                var es = new GameObject("EventSystem");
                es.AddComponent<UnityEngine.EventSystems.EventSystem>();
                var module = es.AddComponent<InputSystemUIInputModule>();
                // A programmatically added module has no actions asset, so
                // pointer input never reaches buttons. Build the standard UI
                // action set in code (mouse + touchscreen) and assign it.
                var asset = ScriptableObject.CreateInstance<InputActionAsset>();
                var map = new InputActionMap("UI");
                var point = map.AddAction("Point", InputActionType.PassThrough);
                point.AddBinding("<Mouse>/position");
                point.AddBinding("<Touchscreen>/primaryTouch/position");
                var click = map.AddAction("Click", InputActionType.PassThrough);
                click.AddBinding("<Mouse>/leftButton");
                click.AddBinding("<Touchscreen>/primaryTouch/contact");
                click.AddBinding("<Touchscreen>/primaryTouch/press");
                var middle = map.AddAction("MiddleClick", InputActionType.PassThrough);
                middle.AddBinding("<Mouse>/middleButton");
                var right = map.AddAction("RightClick", InputActionType.PassThrough);
                right.AddBinding("<Mouse>/rightButton");
                var scroll = map.AddAction("ScrollWheel", InputActionType.PassThrough);
                scroll.AddBinding("<Mouse>/scroll");
                var move = map.AddAction("Move", InputActionType.Value);
                move.AddBinding("<Gamepad>/leftStick");
                move.AddBinding("<Keyboard>/upArrow");
                move.AddBinding("<Keyboard>/downArrow");
                move.AddBinding("<Keyboard>/leftArrow");
                move.AddBinding("<Keyboard>/rightArrow");
                var submit = map.AddAction("Submit", InputActionType.Button);
                submit.AddBinding("<Keyboard>/enter");
                submit.AddBinding("<Gamepad>/buttonSouth");
                var cancel = map.AddAction("Cancel", InputActionType.Button);
                cancel.AddBinding("<Keyboard>/escape");
                cancel.AddBinding("<Gamepad>/buttonEast");
                asset.AddActionMap(map);
                module.actionsAsset = asset;
                module.point = InputActionReference.Create(map.FindAction("Point"));
                module.move = InputActionReference.Create(map.FindAction("Move"));
                module.leftClick = InputActionReference.Create(map.FindAction("Click"));
                module.middleClick = InputActionReference.Create(map.FindAction("MiddleClick"));
                module.rightClick = InputActionReference.Create(map.FindAction("RightClick"));
                module.scrollWheel = InputActionReference.Create(map.FindAction("ScrollWheel"));
                module.submit = InputActionReference.Create(map.FindAction("Submit"));
                module.cancel = InputActionReference.Create(map.FindAction("Cancel"));
                asset.Enable();
            }
            return canvas;
        }

        public static void ApplyTextScale(float scale)
        {
            foreach (var scaler in Object.FindObjectsOfType<CanvasScaler>())
                scaler.scaleFactor = Mathf.Max(0.7f, scale);
        }

        public static GameObject Panel(Transform parent, string name, Color color, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var img = go.AddComponent<Image>();
            img.color = color;
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = offsetMin;
            rt.offsetMax = offsetMax;
            return go;
        }

        public static GameObject CenterPanel(Transform parent, string name, float width, float height)
        {
            var go = Panel(parent, name, PanelBg, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-width / 2f, -height / 2f), new Vector2(width / 2f, height / 2f));
            return go;
        }

        public static Text MakeText(Transform parent, string content, int fontSize, Color color, TextAnchor anchor = TextAnchor.MiddleCenter)
        {
            var go = new GameObject("Text");
            go.transform.SetParent(parent, false);
            var text = go.AddComponent<Text>();
            text.font = DefaultFont();
            text.text = content;
            text.fontSize = fontSize;
            text.color = color;
            text.alignment = anchor;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            var rt = text.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            // Callers in layout groups set preferredHeight on this component.
            // It must always exist or the first MakeText consumer throws and
            // aborts the rest of the screen build (the stuck-on-title bug).
            go.AddComponent<LayoutElement>();
            return text;
        }

        public static Text MakeLabel(Transform parent, string content, int fontSize, Color color, TextAnchor anchor = TextAnchor.MiddleLeft)
        {
            var text = MakeText(parent, content, fontSize, color, anchor);
            return text;
        }

        public static Button MakeButton(Transform parent, string label, System.Action onClick, float height = 64f)
        {
            var go = new GameObject("Button");
            go.transform.SetParent(parent, false);
            var img = go.AddComponent<Image>();
            img.color = ButtonBg;
            var btn = go.AddComponent<Button>();
            btn.targetGraphic = img;
            var text = MakeText(go.transform, label, 28, TextWhite);
            text.raycastTarget = false;
            var rt = go.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(0f, height);
            var layout = go.AddComponent<LayoutElement>();
            layout.preferredHeight = height;
            layout.flexibleWidth = 1f;
            if (onClick != null) btn.onClick.AddListener(() => onClick());
            return btn;
        }

        public static Button MakeButton(Transform parent, string label, System.Action onClick, float height, Sprite icon)
        {
            var btn = MakeButton(parent, label, onClick, height);
            if (icon != null)
            {
                var iconGo = new GameObject("BtnIcon");
                iconGo.transform.SetParent(btn.transform, false);
                var iconImg = iconGo.AddComponent<Image>();
                iconImg.sprite = icon;
                iconImg.raycastTarget = false;
                iconImg.rectTransform.anchorMin = new Vector2(0f, 0.5f);
                iconImg.rectTransform.anchorMax = new Vector2(0f, 0.5f);
                iconImg.rectTransform.pivot = new Vector2(0.5f, 0.5f);
                iconImg.rectTransform.anchoredPosition = new Vector2(46f, 0f);
                iconImg.rectTransform.sizeDelta = new Vector2(44f, 44f);
                var text = btn.GetComponentInChildren<Text>();
                if (text != null) text.rectTransform.offsetMin = new Vector2(72f, text.rectTransform.offsetMin.y);
            }
            return btn;
        }

        public static void SetRect(RectTransform rt, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax)
        {
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = offsetMin;
            rt.offsetMax = offsetMax;
        }

        public static GameObject VerticalList(Transform parent)
        {
            var go = new GameObject("List");
            go.transform.SetParent(parent, false);
            var layout = go.AddComponent<VerticalLayoutGroup>();
            layout.spacing = 10f;
            layout.childControlHeight = true;
            layout.childForceExpandHeight = false;
            layout.childControlWidth = true;
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(16f, 16f);
            rt.offsetMax = new Vector2(-16f, -16f);
            return go;
        }
    }
}
