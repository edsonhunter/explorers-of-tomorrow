using System;
using System.Collections.Generic;
using ExplorersOfTomorrow.Domain.Board;
using ExplorersOfTomorrow.Presentation.Common;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ExplorersOfTomorrow.Presentation.MapEditor
{
    /// <summary>
    /// Responsive uGUI map editor toolbar replacing legacy IMGUI OnGUI controls.
    /// </summary>
    public sealed class MapEditorToolbarView : MonoBehaviour
    {
        private static readonly Color ActiveButtonColor = new Color(0.24f, 0.62f, 0.42f, 1f);
        private static readonly Color InactiveButtonColor = new Color(0.20f, 0.22f, 0.26f, 0.95f);
        private static readonly Color ActionButtonColor = new Color(0.24f, 0.34f, 0.48f, 0.95f);
        private static readonly Color PrimaryButtonColor = new Color(0.18f, 0.55f, 0.36f, 1f);
        private static readonly Color DangerButtonColor = new Color(0.58f, 0.22f, 0.22f, 0.95f);

        private readonly Dictionary<TileType, Image> _tileToolBackgrounds = new Dictionary<TileType, Image>();
        private readonly Dictionary<TileType, TextMeshProUGUI> _tileToolLabels = new Dictionary<TileType, TextMeshProUGUI>();
        private Image _spawnToolBackground;
        private TextMeshProUGUI _spawnToolLabel;
        private Button _artifactButton;
        private TextMeshProUGUI _artifactButtonLabel;
        private Button _undoButton;
        private Button _redoButton;
        private TMP_InputField _mapNameInput;
        private TextMeshProUGUI _statusLabel;
        private GameObject _canvasRoot;
        private UiThemeSO _theme;
        private bool _isBuilt;

        public bool IsTypingMapName => _mapNameInput != null && _mapNameInput.isFocused;

        public event Action<TileType> TileToolSelected;
        public event Action SpawnToolSelected;
        public event Action CycleArtifactRequested;
        public event Action UndoRequested;
        public event Action RedoRequested;
        public event Action ClearRequested;
        public event Action LoadRequested;
        public event Action SaveRequested;
        public event Action PlayTestRequested;
        public event Action BackRequested;
        public event Action<string> MapNameChanged;

        private void OnDestroy()
        {
            if (_mapNameInput != null)
            {
                _mapNameInput.onValueChanged.RemoveListener(HandleMapNameChanged);
            }

            if (_canvasRoot != null)
            {
                Destroy(_canvasRoot);
            }
        }

        public void BuildToolbar(string initialMapName, UiThemeSO uiTheme = null)
        {
            _theme = UiThemeRegistry.Resolve(uiTheme);

            if (_isBuilt)
            {
                SetMapName(initialMapName);
                return;
            }

            _isBuilt = true;

            _canvasRoot = new GameObject("MapEditorCanvas");
            Canvas canvas = _canvasRoot.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 50;

            CanvasScaler scaler = _canvasRoot.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            _canvasRoot.AddComponent<GraphicRaycaster>();

            BuildTopBar(_canvasRoot.transform, initialMapName);
            BuildBottomBar(_canvasRoot.transform);
        }

        public void SetMapName(string mapName)
        {
            if (_mapNameInput != null)
            {
                _mapNameInput.SetTextWithoutNotify(mapName ?? string.Empty);
            }
        }

        public void SetStatus(string message, bool isError = false)
        {
            if (_statusLabel == null)
            {
                return;
            }

            _statusLabel.text = message ?? string.Empty;
            _statusLabel.color = isError
                ? new Color(1f, 0.60f, 0.56f, 1f)
                : new Color(0.68f, 0.96f, 0.72f, 1f);
        }

        public void RefreshState(MapEditorPaletteState palette, bool canUndo, bool canRedo)
        {
            if (palette != null)
            {
                foreach (KeyValuePair<TileType, Image> pair in _tileToolBackgrounds)
                {
                    bool selected = !palette.IsSpawnToolSelected && pair.Key == palette.SelectedTileType;
                    ApplyToolButtonStyle(
                        pair.Value,
                        _tileToolLabels.TryGetValue(pair.Key, out TextMeshProUGUI label) ? label : null,
                        selected);
                }

                ApplyToolButtonStyle(_spawnToolBackground, _spawnToolLabel, palette.IsSpawnToolSelected);

                if (_artifactButtonLabel != null)
                {
                    _artifactButtonLabel.text = palette.GetSelectedArtifactLabel();
                }

                if (_artifactButton != null)
                {
                    _artifactButton.interactable = !palette.IsSpawnToolSelected && palette.SelectedTileType == TileType.Prize;
                }
            }

            if (_undoButton != null)
            {
                _undoButton.interactable = canUndo;
            }

            if (_redoButton != null)
            {
                _redoButton.interactable = canRedo;
            }
        }

        private void ApplyToolButtonStyle(Image bg, TextMeshProUGUI label, bool selected)
        {
            if (bg != null)
            {
                if (_theme != null)
                {
                    UiStyleHelper.ApplySpriteOrFallback(
                        bg,
                        selected ? _theme.ButtonHighlightSprite : _theme.ButtonPrimarySprite,
                        selected ? Color.white : _theme.TabInactiveTint,
                        selected ? ActiveButtonColor : InactiveButtonColor);
                }
                else
                {
                    bg.color = selected ? ActiveButtonColor : InactiveButtonColor;
                }
            }

            if (label != null)
            {
                label.color = _theme != null
                    ? (selected ? _theme.TextOnLight : _theme.MutedTextOnDark)
                    : Color.white;
            }
        }

        private void BuildTopBar(Transform parent, string initialMapName)
        {
            RectTransform bar = CreatePanel(
                "TopBar",
                parent,
                _theme != null ? _theme.HudPillSprite : null,
                _theme != null ? _theme.HudPillTint : Color.white,
                new Color(0.08f, 0.10f, 0.13f, 0.88f));
            bar.anchorMin = new Vector2(0f, 1f);
            bar.anchorMax = new Vector2(1f, 1f);
            bar.pivot = new Vector2(0.5f, 1f);
            bar.anchoredPosition = Vector2.zero;
            bar.sizeDelta = new Vector2(0f, 88f);

            HorizontalLayoutGroup layout = bar.gameObject.AddComponent<HorizontalLayoutGroup>();
            layout.padding = new RectOffset(20, 20, 12, 12);
            layout.spacing = 12f;
            layout.childAlignment = TextAnchor.MiddleLeft;
            layout.childControlWidth = false;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = true;

            Sprite neutralBtn = _theme != null ? _theme.ButtonNeutralTintableSprite : null;
            Sprite secondaryBtn = _theme != null ? _theme.ButtonSecondarySprite : null;
            Color dangerTint = _theme != null ? _theme.DangerTint : DangerButtonColor;
            Color positiveTint = _theme != null ? _theme.PositiveTint : PrimaryButtonColor;

            CreateButton(bar, "Back", neutralBtn, dangerTint, DangerButtonColor, 120f, () => BackRequested?.Invoke());

            _mapNameInput = CreateInputField(bar, "Map ID...", initialMapName, 260f);
            _mapNameInput.onValueChanged.AddListener(HandleMapNameChanged);

            _statusLabel = CreateLabel(bar, "Ready", 480f, TextAlignmentOptions.Left);

            _undoButton = CreateButton(bar, "Undo", secondaryBtn, Color.white, ActionButtonColor, 110f, () => UndoRequested?.Invoke());
            _redoButton = CreateButton(bar, "Redo", secondaryBtn, Color.white, ActionButtonColor, 110f, () => RedoRequested?.Invoke());
            CreateButton(bar, "Clear", neutralBtn, dangerTint, DangerButtonColor, 110f, () => ClearRequested?.Invoke());
            CreateButton(bar, "Load", secondaryBtn, Color.white, ActionButtonColor, 110f, () => LoadRequested?.Invoke());
            CreateButton(bar, "Save", neutralBtn, positiveTint, PrimaryButtonColor, 120f, () => SaveRequested?.Invoke());
            CreateButton(bar, "Play Test", neutralBtn, positiveTint, PrimaryButtonColor, 150f, () => PlayTestRequested?.Invoke());
        }

        private void BuildBottomBar(Transform parent)
        {
            RectTransform bar = CreatePanel(
                "BottomBar",
                parent,
                _theme != null ? _theme.HudPillSprite : null,
                _theme != null ? _theme.HudPillTint : Color.white,
                new Color(0.08f, 0.10f, 0.13f, 0.88f));
            bar.anchorMin = new Vector2(0f, 0f);
            bar.anchorMax = new Vector2(1f, 0f);
            bar.pivot = new Vector2(0.5f, 0f);
            bar.anchoredPosition = Vector2.zero;
            bar.sizeDelta = new Vector2(0f, 92f);

            HorizontalLayoutGroup layout = bar.gameObject.AddComponent<HorizontalLayoutGroup>();
            layout.padding = new RectOffset(20, 20, 14, 14);
            layout.spacing = 14f;
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.childControlWidth = false;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = true;

            CreateTileToolButton(bar, "Normal", TileType.Normal);
            CreateTileToolButton(bar, "Wall", TileType.Wall);
            CreateTileToolButton(bar, "Dig", TileType.Dig);
            CreateTileToolButton(bar, "Prize", TileType.Prize);

            Button spawnBtn = CreateButton(
                bar,
                "Spawn",
                _theme != null ? _theme.ButtonPrimarySprite : null,
                _theme != null ? _theme.TabInactiveTint : Color.white,
                InactiveButtonColor,
                150f,
                () => SpawnToolSelected?.Invoke());
            _spawnToolBackground = spawnBtn.GetComponent<Image>();
            _spawnToolLabel = spawnBtn.GetComponentInChildren<TextMeshProUGUI>();

            _artifactButton = CreateButton(
                bar,
                "Artifact: Random",
                _theme != null ? _theme.ButtonSecondarySprite : null,
                Color.white,
                ActionButtonColor,
                260f,
                () => CycleArtifactRequested?.Invoke());
            _artifactButtonLabel = _artifactButton.GetComponentInChildren<TextMeshProUGUI>();
        }

        private void CreateTileToolButton(Transform parent, string label, TileType tileType)
        {
            Button button = CreateButton(
                parent,
                label,
                _theme != null ? _theme.ButtonPrimarySprite : null,
                _theme != null ? _theme.TabInactiveTint : Color.white,
                InactiveButtonColor,
                150f,
                () => TileToolSelected?.Invoke(tileType));
            _tileToolBackgrounds[tileType] = button.GetComponent<Image>();
            _tileToolLabels[tileType] = button.GetComponentInChildren<TextMeshProUGUI>();
        }

        private void HandleMapNameChanged(string value)
        {
            MapNameChanged?.Invoke(value);
        }

        private static RectTransform CreatePanel(string name, Transform parent, Sprite sprite, Color spriteTint, Color fallbackColor)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            Image image = go.AddComponent<Image>();
            UiStyleHelper.ApplySpriteOrFallback(image, sprite, spriteTint, fallbackColor);
            return go.GetComponent<RectTransform>();
        }

        private Button CreateButton(
            Transform parent,
            string text,
            Sprite sprite,
            Color spriteTint,
            Color fallbackColor,
            float width,
            Action onClick)
        {
            var go = new GameObject(text + "Button");
            go.transform.SetParent(parent, false);

            LayoutElement layout = go.AddComponent<LayoutElement>();
            layout.preferredWidth = width;
            layout.minWidth = width;

            Image image = go.AddComponent<Image>();
            UiStyleHelper.ApplySpriteOrFallback(image, sprite, spriteTint, fallbackColor);

            Button button = go.AddComponent<Button>();
            button.targetGraphic = image;
            UiStyleHelper.ConfigureButtonTransitions(button);
            button.onClick.AddListener(() => onClick?.Invoke());

            var textGo = new GameObject("Label");
            textGo.transform.SetParent(go.transform, false);
            RectTransform textRect = textGo.AddComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = new Vector2(8f, 4f);
            textRect.offsetMax = new Vector2(-8f, -4f);

            TextMeshProUGUI tmp = textGo.AddComponent<TextMeshProUGUI>();
            ConfigureTmp(tmp, text, 22f, TextAlignmentOptions.Center, _theme != null ? _theme.TextOnDark : Color.white);
            return button;
        }

        private TextMeshProUGUI CreateLabel(Transform parent, string text, float width, TextAlignmentOptions alignment)
        {
            var go = new GameObject("StatusLabel");
            go.transform.SetParent(parent, false);

            LayoutElement layout = go.AddComponent<LayoutElement>();
            layout.preferredWidth = width;
            layout.flexibleWidth = 1f;

            TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
            ConfigureTmp(tmp, text, 20f, alignment, _theme != null ? _theme.TextOnDark : Color.white);
            return tmp;
        }

        private TMP_InputField CreateInputField(Transform parent, string placeholder, string initialValue, float width)
        {
            var go = new GameObject("MapNameInput");
            go.transform.SetParent(parent, false);

            LayoutElement layout = go.AddComponent<LayoutElement>();
            layout.preferredWidth = width;
            layout.minWidth = width;

            Image bg = go.AddComponent<Image>();
            UiStyleHelper.ApplySpriteOrFallback(
                bg,
                _theme != null ? _theme.InsetPanelSprite : null,
                _theme != null ? _theme.InsetTint : Color.white,
                new Color(0.14f, 0.16f, 0.20f, 1f));

            var textArea = new GameObject("TextArea");
            textArea.transform.SetParent(go.transform, false);
            RectTransform areaRect = textArea.AddComponent<RectTransform>();
            areaRect.anchorMin = Vector2.zero;
            areaRect.anchorMax = Vector2.one;
            areaRect.offsetMin = new Vector2(12f, 6f);
            areaRect.offsetMax = new Vector2(-12f, -6f);
            textArea.AddComponent<RectMask2D>();

            var placeholderGo = new GameObject("Placeholder");
            placeholderGo.transform.SetParent(textArea.transform, false);
            RectTransform phRect = placeholderGo.AddComponent<RectTransform>();
            phRect.anchorMin = Vector2.zero;
            phRect.anchorMax = Vector2.one;
            phRect.offsetMin = Vector2.zero;
            phRect.offsetMax = Vector2.zero;
            TextMeshProUGUI phText = placeholderGo.AddComponent<TextMeshProUGUI>();
            Color phColor = _theme != null ? _theme.MutedTextOnDark : new Color(0.6f, 0.65f, 0.7f, 0.8f);
            ConfigureTmp(phText, placeholder, 22f, TextAlignmentOptions.MidlineLeft, phColor);

            var textGo = new GameObject("Text");
            textGo.transform.SetParent(textArea.transform, false);
            RectTransform txtRect = textGo.AddComponent<RectTransform>();
            txtRect.anchorMin = Vector2.zero;
            txtRect.anchorMax = Vector2.one;
            txtRect.offsetMin = Vector2.zero;
            txtRect.offsetMax = Vector2.zero;
            TextMeshProUGUI txt = textGo.AddComponent<TextMeshProUGUI>();
            ConfigureTmp(txt, string.Empty, 22f, TextAlignmentOptions.MidlineLeft, _theme != null ? _theme.TextOnDark : Color.white);

            TMP_InputField input = go.AddComponent<TMP_InputField>();
            input.textViewport = areaRect;
            input.textComponent = txt;
            input.placeholder = phText;
            input.SetTextWithoutNotify(initialValue ?? string.Empty);
            return input;
        }

        private void ConfigureTmp(
            TextMeshProUGUI tmp,
            string text,
            float fontSize,
            TextAlignmentOptions alignment,
            Color color)
        {
            UiStyleHelper.ApplyFont(tmp, _theme);

            tmp.text = text;
            tmp.fontSize = fontSize;
            tmp.alignment = alignment;
            tmp.color = color;
            tmp.enableAutoSizing = false;
            tmp.overflowMode = TextOverflowModes.Ellipsis;
        }
    }
}
