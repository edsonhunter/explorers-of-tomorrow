using System;
using ExplorersOfTomorrow.Application.Localization;
using ExplorersOfTomorrow.Application.Ports;
using ExplorersOfTomorrow.Application.Services;
using ExplorersOfTomorrow.Presentation.Common;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ExplorersOfTomorrow.Presentation.Settings
{
    /// <summary>
    /// Responsive uGUI Settings modal for runtime language switching (PT-BR / EN) and audio controls.
    /// </summary>
    public sealed class SettingsModalView : MonoBehaviour
    {
        private static readonly Color TriggerBgColor = new Color(0.22f, 0.24f, 0.29f, 0.92f);
        private static readonly Color BackdropColor = new Color(0.04f, 0.05f, 0.07f, 0.78f);
        private static readonly Color CardBgColor = new Color(0.14f, 0.12f, 0.10f, 0.98f);
        private static readonly Color RowBgColor = new Color(0.20f, 0.17f, 0.14f, 1f);
        private static readonly Color ActionColor = new Color(0.26f, 0.44f, 0.58f, 1f);
        private static readonly Color ActiveGreenColor = new Color(0.22f, 0.58f, 0.36f, 1f);
        private static readonly Color DangerColor = new Color(0.66f, 0.22f, 0.22f, 1f);

        private readonly SettingsModalViewState _state = new SettingsModalViewState();

        private UserSettingsService _settingsService;
        private ILocalizationService _localization;
        private IAudioService _audio;
        private Func<bool> _canOpenCheck;
        private UiThemeSO _theme;
        private bool _isBuilt;

        private GameObject _canvasRoot;
        private TextMeshProUGUI _triggerLabel;
        private GameObject _modalRoot;
        private TextMeshProUGUI _titleLabel;
        private TextMeshProUGUI _languageTitleLabel;
        private TextMeshProUGUI _languageButtonLabel;
        private TextMeshProUGUI _muteTitleLabel;
        private TextMeshProUGUI _muteButtonLabel;
        private Image _muteButtonImage;
        private TextMeshProUGUI _sfxTitleLabel;
        private TextMeshProUGUI _sfxValueLabel;
        private TextMeshProUGUI _musicTitleLabel;
        private TextMeshProUGUI _musicValueLabel;

        public bool IsOpen => _state.IsOpen;
        public event Action<bool> OpenStateChanged;

        private void Update()
        {
            if (!_isBuilt)
            {
                return;
            }

            if (UnityEngine.Input.GetKeyDown(KeyCode.Escape) && _state.IsOpen)
            {
                Close();
            }
        }

        private void OnDestroy()
        {
            if (_localization != null)
            {
                _localization.LanguageChanged -= HandleLanguageChanged;
            }

            if (_canvasRoot != null)
            {
                Destroy(_canvasRoot);
            }
        }

        public void Initialize(
            UserSettingsService settingsService,
            ILocalizationService localization,
            IAudioService audio = null,
            Func<bool> canOpenCheck = null,
            UiThemeSO uiTheme = null)
        {
            if (_localization != null)
            {
                _localization.LanguageChanged -= HandleLanguageChanged;
            }

            _settingsService = settingsService;
            _localization = localization ?? InMemoryLocalizationService.DefaultPortuguese;
            _audio = audio;
            _canOpenCheck = canOpenCheck;
            _theme = UiThemeRegistry.Resolve(uiTheme);

            _localization.LanguageChanged += HandleLanguageChanged;

            if (!_isBuilt)
            {
                BuildUi();
            }

            Refresh();
        }

        public void Open()
        {
            if (_canOpenCheck != null && !_canOpenCheck())
            {
                return;
            }

            if (_state.Open())
            {
                Refresh();
                OpenStateChanged?.Invoke(true);
            }
        }

        public void Close()
        {
            if (_state.Close())
            {
                Refresh();
                OpenStateChanged?.Invoke(false);
            }
        }

        public void Toggle()
        {
            if (_state.IsOpen)
            {
                Close();
            }
            else
            {
                Open();
            }
        }

        public void Refresh()
        {
            if (!_isBuilt)
            {
                return;
            }

            ILocalizationService loc = _localization ?? InMemoryLocalizationService.DefaultPortuguese;
            if (_triggerLabel != null)
            {
                _triggerLabel.text = loc.Get(LocalizationKeys.SettingsTrigger);
            }

            if (_modalRoot != null)
            {
                _modalRoot.SetActive(_state.IsOpen);
            }

            if (!_state.IsOpen || _settingsService == null)
            {
                return;
            }

            if (_titleLabel != null)
            {
                _titleLabel.text = loc.Get(LocalizationKeys.SettingsTitle);
            }

            if (_languageTitleLabel != null)
            {
                _languageTitleLabel.text = loc.Get(LocalizationKeys.SettingsLanguageLabel);
            }

            if (_languageButtonLabel != null)
            {
                _languageButtonLabel.text = SettingsModalViewState.FormatLanguageValue(_settingsService.CurrentLanguage, loc);
            }

            bool isMuted = _settingsService.IsMuted;
            if (_muteTitleLabel != null)
            {
                _muteTitleLabel.text = loc.Get(LocalizationKeys.SettingsMuteLabel);
            }

            if (_muteButtonLabel != null)
            {
                _muteButtonLabel.text = SettingsModalViewState.FormatMuteLabel(isMuted, loc);
            }

            if (_muteButtonImage != null)
            {
                if (_theme != null)
                {
                    Color tint = isMuted ? _theme.DangerTint : _theme.PositiveTint;
                    UiStyleHelper.ApplySpriteOrFallback(
                        _muteButtonImage,
                        _theme.ButtonNeutralTintableSprite,
                        tint,
                        isMuted ? DangerColor : ActiveGreenColor);
                }
                else
                {
                    _muteButtonImage.color = isMuted ? DangerColor : ActiveGreenColor;
                }
            }

            if (_sfxTitleLabel != null)
            {
                _sfxTitleLabel.text = loc.Get(LocalizationKeys.SettingsSfxVolumeLabel);
            }

            if (_sfxValueLabel != null)
            {
                _sfxValueLabel.text = SettingsModalViewState.FormatVolumePercent(_settingsService.SfxVolumePercent);
            }

            if (_musicTitleLabel != null)
            {
                _musicTitleLabel.text = loc.Get(LocalizationKeys.SettingsMusicVolumeLabel);
            }

            if (_musicValueLabel != null)
            {
                _musicValueLabel.text = SettingsModalViewState.FormatVolumePercent(_settingsService.MusicVolumePercent);
            }
        }

        private void HandleLanguageChanged(LanguageCode _)
        {
            Refresh();
        }

        private void ToggleLanguage()
        {
            if (_settingsService == null)
            {
                return;
            }

            LanguageCode next = _settingsService.CurrentLanguage == LanguageCode.PortugueseBr
                ? LanguageCode.English
                : LanguageCode.PortugueseBr;
            _settingsService.SetLanguage(next);
            PlayUiClick();
            Refresh();
        }

        private void ToggleMute()
        {
            if (_settingsService == null)
            {
                return;
            }

            _settingsService.SetMuted(!_settingsService.IsMuted);
            PlayUiClick();
            Refresh();
        }

        private void StepSfxVolume(int delta)
        {
            if (_settingsService == null)
            {
                return;
            }

            int next = SettingsModalViewState.StepVolume(_settingsService.SfxVolumePercent, delta);
            _settingsService.SetSfxVolumePercent(next);
            PlayUiClick();
            Refresh();
        }

        private void StepMusicVolume(int delta)
        {
            if (_settingsService == null)
            {
                return;
            }

            int next = SettingsModalViewState.StepVolume(_settingsService.MusicVolumePercent, delta);
            _settingsService.SetMusicVolumePercent(next);
            PlayUiClick();
            Refresh();
        }

        private void PlayUiClick()
        {
            _audio?.PlaySfx(AudioCueIds.UiClick);
        }

        private void BuildUi()
        {
            _isBuilt = true;

            _canvasRoot = new GameObject("SettingsModalCanvas");
            Canvas canvas = _canvasRoot.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 70;

            CanvasScaler scaler = _canvasRoot.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            _canvasRoot.AddComponent<GraphicRaycaster>();

            BuildTriggerButton(_canvasRoot.transform);
            BuildModal(_canvasRoot.transform);
        }

        private void BuildTriggerButton(Transform parent)
        {
            var go = new GameObject("SettingsTriggerButton");
            go.transform.SetParent(parent, false);

            RectTransform rect = go.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(1f, 0f);
            rect.anchorMax = new Vector2(1f, 0f);
            rect.pivot = new Vector2(1f, 0f);
            rect.anchoredPosition = new Vector2(-28f, 28f);
            rect.sizeDelta = new Vector2(180f, 58f);

            Image bg = go.AddComponent<Image>();
            UiStyleHelper.ApplySpriteOrFallback(
                bg,
                _theme != null ? _theme.ButtonSecondarySprite : null,
                Color.white,
                TriggerBgColor);

            Button button = go.AddComponent<Button>();
            button.targetGraphic = bg;
            UiStyleHelper.ConfigureButtonTransitions(button);
            button.onClick.AddListener(() =>
            {
                PlayUiClick();
                Toggle();
            });

            _triggerLabel = CreateTmp("Label", go.transform, "Config", 24f, TextAlignmentOptions.Center, Color.white);
            StretchFull(_triggerLabel.rectTransform, 8f, 4f);
        }

        private void BuildModal(Transform parent)
        {
            _modalRoot = new GameObject("SettingsModalRoot");
            _modalRoot.transform.SetParent(parent, false);
            RectTransform rootRect = _modalRoot.AddComponent<RectTransform>();
            StretchFull(rootRect, 0f, 0f);

            Image backdropImg = _modalRoot.AddComponent<Image>();
            backdropImg.color = _theme != null ? _theme.BackdropColor : BackdropColor;
            Button backdropBtn = _modalRoot.AddComponent<Button>();
            backdropBtn.targetGraphic = backdropImg;
            backdropBtn.transition = Selectable.Transition.None;
            backdropBtn.onClick.AddListener(Close);

            var cardGo = new GameObject("SettingsCard");
            cardGo.transform.SetParent(_modalRoot.transform, false);
            RectTransform cardRect = cardGo.AddComponent<RectTransform>();
            cardRect.anchorMin = new Vector2(0.08f, 0.24f);
            cardRect.anchorMax = new Vector2(0.92f, 0.78f);
            cardRect.offsetMin = Vector2.zero;
            cardRect.offsetMax = Vector2.zero;

            Image cardBg = cardGo.AddComponent<Image>();
            UiStyleHelper.ApplySpriteOrFallback(
                cardBg,
                _theme != null ? _theme.ModalPanelSprite : null,
                _theme != null ? _theme.ModalTint : Color.white,
                CardBgColor);

            VerticalLayoutGroup layout = cardGo.AddComponent<VerticalLayoutGroup>();
            layout.padding = new RectOffset(28, 28, 28, 28);
            layout.spacing = 18f;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;

            BuildHeaderRow(cardGo.transform);
            BuildSingleActionRow(
                cardGo.transform,
                "LanguageRow",
                _theme != null ? _theme.ButtonSecondarySprite : null,
                Color.white,
                ActionColor,
                ToggleLanguage,
                out _languageTitleLabel,
                out _languageButtonLabel);
            Image muteImg = BuildSingleActionRow(
                cardGo.transform,
                "MuteRow",
                _theme != null ? _theme.ButtonNeutralTintableSprite : null,
                _theme != null ? _theme.PositiveTint : Color.white,
                ActiveGreenColor,
                ToggleMute,
                out _muteTitleLabel,
                out _muteButtonLabel);
            _muteButtonImage = muteImg;
            BuildVolumeRow(cardGo.transform, "SfxRow", () => StepSfxVolume(-10), () => StepSfxVolume(10), out _sfxTitleLabel, out _sfxValueLabel);
            BuildVolumeRow(cardGo.transform, "MusicRow", () => StepMusicVolume(-10), () => StepMusicVolume(10), out _musicTitleLabel, out _musicValueLabel);

            _modalRoot.SetActive(false);
        }

        private void BuildHeaderRow(Transform parent)
        {
            RectTransform row = CreateLayoutContainer("HeaderRow", parent, 68f);
            HorizontalLayoutGroup layout = row.gameObject.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = 12f;
            layout.childAlignment = TextAnchor.MiddleLeft;
            layout.childControlWidth = false;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = true;

            Color titleColor = _theme != null ? _theme.TextOnDark : Color.white;
            _titleLabel = CreateTmp("Title", row, "Configura\u00e7\u00f5es", 34f, TextAlignmentOptions.MidlineLeft, titleColor);
            _titleLabel.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            UiStyleHelper.CreateCloseButton(row, _theme, DangerColor, 64f, 28f, () =>
            {
                PlayUiClick();
                Close();
            });
        }

        private Image BuildSingleActionRow(
            Transform parent,
            string name,
            Sprite buttonSprite,
            Color spriteTint,
            Color fallbackColor,
            Action onClick,
            out TextMeshProUGUI titleLabel,
            out TextMeshProUGUI buttonLabel)
        {
            RectTransform row = CreateRowContainer(name, parent);
            Color rowTitleColor = _theme != null ? _theme.TextOnLight : Color.white;
            titleLabel = CreateTmp("RowTitle", row, string.Empty, 26f, TextAlignmentOptions.MidlineLeft, rowTitleColor);
            titleLabel.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            Button btn = CreateActionButton(row, "ActionButton", string.Empty, buttonSprite, spriteTint, fallbackColor, 240f, 24f, onClick);
            buttonLabel = btn.GetComponentInChildren<TextMeshProUGUI>();
            return btn.GetComponent<Image>();
        }

        private void BuildVolumeRow(
            Transform parent,
            string name,
            Action onDecrease,
            Action onIncrease,
            out TextMeshProUGUI titleLabel,
            out TextMeshProUGUI valueLabel)
        {
            RectTransform row = CreateRowContainer(name, parent);
            Color rowTitleColor = _theme != null ? _theme.TextOnLight : Color.white;
            titleLabel = CreateTmp("RowTitle", row, string.Empty, 26f, TextAlignmentOptions.MidlineLeft, rowTitleColor);
            titleLabel.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            Sprite sqSprite = _theme != null ? _theme.ButtonSquareSecondarySprite : null;
            CreateActionButton(row, "MinusButton", "-", sqSprite, Color.white, ActionColor, 64f, 28f, onDecrease);
            Color valColor = _theme != null ? _theme.TextOnLight : new Color(0.95f, 0.85f, 0.45f, 1f);
            valueLabel = CreateTmp("VolumeValue", row, "100%", 26f, TextAlignmentOptions.Center, valColor);
            valueLabel.gameObject.AddComponent<LayoutElement>().preferredWidth = 100f;
            CreateActionButton(row, "PlusButton", "+", sqSprite, Color.white, ActionColor, 64f, 28f, onIncrease);
        }

        private RectTransform CreateRowContainer(string name, Transform parent)
        {
            RectTransform row = CreateLayoutContainer(name, parent, 84f);
            Image bg = row.gameObject.AddComponent<Image>();
            UiStyleHelper.ApplySpriteOrFallback(
                bg,
                _theme != null ? _theme.CardNormalSprite : null,
                Color.white,
                RowBgColor);

            HorizontalLayoutGroup layout = row.gameObject.AddComponent<HorizontalLayoutGroup>();
            layout.padding = new RectOffset(20, 20, 12, 12);
            layout.spacing = 12f;
            layout.childAlignment = TextAnchor.MiddleLeft;
            layout.childControlWidth = false;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = true;
            return row;
        }

        private static RectTransform CreateLayoutContainer(string name, Transform parent, float preferredHeight)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rect = go.AddComponent<RectTransform>();
            LayoutElement layout = go.AddComponent<LayoutElement>();
            layout.preferredHeight = preferredHeight;
            layout.minHeight = preferredHeight;
            return rect;
        }

        private Button CreateActionButton(
            Transform parent,
            string name,
            string label,
            Sprite sprite,
            Color spriteTint,
            Color fallbackColor,
            float preferredWidth,
            float fontSize,
            Action onClick)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.AddComponent<RectTransform>();
            LayoutElement layout = go.AddComponent<LayoutElement>();
            layout.preferredWidth = preferredWidth;
            layout.minWidth = preferredWidth;

            Image bg = go.AddComponent<Image>();
            UiStyleHelper.ApplySpriteOrFallback(bg, sprite, spriteTint, fallbackColor);

            Button button = go.AddComponent<Button>();
            button.targetGraphic = bg;
            UiStyleHelper.ConfigureButtonTransitions(button);
            button.onClick.AddListener(() => onClick?.Invoke());

            TextMeshProUGUI tmp = CreateTmp("Label", go.transform, label, fontSize, TextAlignmentOptions.Center, Color.white);
            StretchFull(tmp.rectTransform, 6f, 4f);
            return button;
        }

        private TextMeshProUGUI CreateTmp(
            string name,
            Transform parent,
            string text,
            float fontSize,
            TextAlignmentOptions alignment,
            Color color)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
            UiStyleHelper.ApplyFont(tmp, _theme);

            tmp.text = text ?? string.Empty;
            tmp.fontSize = fontSize;
            tmp.alignment = alignment;
            tmp.color = color;
            tmp.enableAutoSizing = false;
            tmp.overflowMode = TextOverflowModes.Ellipsis;
            return tmp;
        }

        private static void StretchFull(RectTransform rect, float horizontalPad, float verticalPad)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = new Vector2(horizontalPad, verticalPad);
            rect.offsetMax = new Vector2(-horizontalPad, -verticalPad);
        }
    }
}

