using ExplorersOfTomorrow.Application.Localization;
using ExplorersOfTomorrow.Domain.Board;
using ExplorersOfTomorrow.Presentation.Common;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ExplorersOfTomorrow.Presentation.Gameplay
{
    /// <summary>
    /// Compact bottom-center gameplay sonar HUD pill displaying nearest buried artifact proximity.
    /// </summary>
    public sealed class ProximityDetectorView : MonoBehaviour
    {
        private static readonly Color PanelBgColor = new Color(0.11f, 0.13f, 0.17f, 0.90f);
        private static readonly Color TrackBgColor = new Color(0.06f, 0.08f, 0.11f, 1f);
        private static readonly Color NoneColor = new Color(0.48f, 0.53f, 0.60f, 1f);
        private static readonly Color ColdColor = new Color(0.24f, 0.72f, 0.92f, 1f);
        private static readonly Color WarmColor = new Color(0.95f, 0.72f, 0.20f, 1f);
        private static readonly Color HotColor = new Color(0.96f, 0.36f, 0.22f, 1f);
        private static readonly Color OnTargetColor = new Color(1.00f, 0.88f, 0.24f, 1f);

        private GameObject _canvasRoot;
        private Image _beaconImage;
        private TextMeshProUGUI _statusLabel;
        private RectTransform _barFillRect;
        private Image _barFillImage;
        private bool _isBuilt;
        private ProximityHeat _currentHeat = ProximityHeat.None;
        private float _pulsePhase;
        private ILocalizationService _localization;
        private ProximityReading _lastReading = ProximityReading.NoSignal();
        private int _lastRemainingArtifacts = 1;
        private UiThemeSO _theme;

        private void Update()
        {
            if (!_isBuilt || _beaconImage == null)
            {
                return;
            }

            float freq = ProximityHudViewState.GetPulseFrequency(_currentHeat);
            if (freq <= 0f)
            {
                _beaconImage.rectTransform.localScale = Vector3.one;
                return;
            }

            _pulsePhase += Time.unscaledDeltaTime * freq * Mathf.PI * 2f;
            float wave = 0.5f + 0.5f * Mathf.Sin(_pulsePhase);
            float scale = 1f + 0.25f * wave;
            _beaconImage.rectTransform.localScale = new Vector3(scale, scale, 1f);

            Color c = GetHeatColor(_currentHeat);
            c.a = 0.65f + 0.35f * wave;
            _beaconImage.color = c;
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

        public void Initialize(ILocalizationService localization = null, UiThemeSO uiTheme = null)
        {
            if (_localization != null)
            {
                _localization.LanguageChanged -= HandleLanguageChanged;
            }

            _localization = localization ?? InMemoryLocalizationService.DefaultPortuguese;
            _theme = UiThemeRegistry.Resolve(uiTheme);
            _localization.LanguageChanged += HandleLanguageChanged;

            if (!_isBuilt)
            {
                BuildUi();
            }

            UpdateReading(ProximityReading.NoSignal(), remainingArtifacts: 1);
        }

        private void HandleLanguageChanged(LanguageCode _)
        {
            UpdateReading(_lastReading, _lastRemainingArtifacts);
        }

        public void UpdateReading(ProximityReading reading, int remainingArtifacts)
        {
            _lastReading = reading ?? ProximityReading.NoSignal();
            _lastRemainingArtifacts = remainingArtifacts;

            if (!_isBuilt)
            {
                BuildUi();
            }

            ProximityHeat effectiveHeat = remainingArtifacts <= 0
                ? ProximityHeat.OnTarget
                : (reading != null ? reading.Heat : ProximityHeat.None);

            _currentHeat = remainingArtifacts <= 0 ? ProximityHeat.None : effectiveHeat;
            Color color = remainingArtifacts <= 0 ? new Color(0.32f, 0.84f, 0.48f, 1f) : GetHeatColor(effectiveHeat);

            if (_statusLabel != null)
            {
                _statusLabel.text = ProximityHudViewState.FormatLabel(reading, remainingArtifacts, _localization);
                Color activeLabelColor = _theme != null ? _theme.TextOnDark : Color.white;
                Color inactiveLabelColor = _theme != null ? _theme.MutedTextOnDark : new Color(0.76f, 0.80f, 0.86f, 1f);
                _statusLabel.color = remainingArtifacts <= 0 || effectiveHeat != ProximityHeat.None
                    ? activeLabelColor
                    : inactiveLabelColor;
            }

            float strength = remainingArtifacts <= 0
                ? 1f
                : ProximityHudViewState.GetNormalizedStrength(effectiveHeat);

            if (_barFillRect != null)
            {
                _barFillRect.anchorMax = new Vector2(strength, 1f);
            }

            if (_barFillImage != null)
            {
                _barFillImage.enabled = strength > 0.001f;
                _barFillImage.color = color;
            }

            if (_beaconImage != null)
            {
                _beaconImage.color = color;
                _beaconImage.rectTransform.localScale = Vector3.one;
            }
        }

        private void BuildUi()
        {
            _isBuilt = true;

            _canvasRoot = new GameObject("ProximityDetectorCanvas");
            Canvas canvas = _canvasRoot.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 50;

            CanvasScaler scaler = _canvasRoot.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            var pillGo = new GameObject("ProximityPill");
            pillGo.transform.SetParent(_canvasRoot.transform, false);
            RectTransform pillRect = pillGo.AddComponent<RectTransform>();
            pillRect.anchorMin = new Vector2(0.5f, 0f);
            pillRect.anchorMax = new Vector2(0.5f, 0f);
            pillRect.pivot = new Vector2(0.5f, 0f);
            pillRect.anchoredPosition = new Vector2(0f, 28f);
            pillRect.sizeDelta = new Vector2(360f, 76f);

            Image pillBg = pillGo.AddComponent<Image>();
            UiStyleHelper.ApplySpriteOrFallback(
                pillBg,
                _theme != null ? _theme.HudPillSprite : null,
                _theme != null ? _theme.HudPillTint : Color.white,
                PanelBgColor);
            pillBg.raycastTarget = false;

            var topRowGo = new GameObject("TopRow");
            topRowGo.transform.SetParent(pillGo.transform, false);
            RectTransform topRect = topRowGo.AddComponent<RectTransform>();
            topRect.anchorMin = new Vector2(0f, 0.28f);
            topRect.anchorMax = new Vector2(1f, 1f);
            topRect.offsetMin = new Vector2(14f, 4f);
            topRect.offsetMax = new Vector2(-14f, -8f);

            HorizontalLayoutGroup hLayout = topRowGo.AddComponent<HorizontalLayoutGroup>();
            hLayout.spacing = 12f;
            hLayout.childAlignment = TextAnchor.MiddleLeft;
            hLayout.childControlWidth = true;
            hLayout.childControlHeight = true;
            hLayout.childForceExpandWidth = false;
            hLayout.childForceExpandHeight = false;

            var beaconGo = new GameObject("Beacon");
            beaconGo.transform.SetParent(topRowGo.transform, false);
            beaconGo.AddComponent<RectTransform>();
            LayoutElement beaconLayout = beaconGo.AddComponent<LayoutElement>();
            beaconLayout.preferredWidth = 24f;
            beaconLayout.preferredHeight = 24f;
            beaconLayout.minWidth = 24f;
            beaconLayout.minHeight = 24f;
            _beaconImage = beaconGo.AddComponent<Image>();
            UiStyleHelper.ApplySpriteOrFallback(
                _beaconImage,
                _theme != null ? _theme.RadarBeaconSprite : null,
                NoneColor,
                NoneColor,
                preserveAspectWhenSimple: true);
            _beaconImage.raycastTarget = false;

            var labelGo = new GameObject("StatusLabel");
            labelGo.transform.SetParent(topRowGo.transform, false);
            LayoutElement labelLayout = labelGo.AddComponent<LayoutElement>();
            labelLayout.flexibleWidth = 1f;
            labelLayout.preferredHeight = 36f;

            _statusLabel = labelGo.AddComponent<TextMeshProUGUI>();
            UiStyleHelper.ApplyFont(_statusLabel, _theme);

            _statusLabel.text = "Radar: Sem sinal";
            _statusLabel.fontSize = 24f;
            _statusLabel.alignment = TextAlignmentOptions.MidlineLeft;
            _statusLabel.color = _theme != null ? _theme.TextOnDark : Color.white;
            _statusLabel.overflowMode = TextOverflowModes.Ellipsis;
            _statusLabel.raycastTarget = false;

            var trackGo = new GameObject("StrengthTrack");
            trackGo.transform.SetParent(pillGo.transform, false);
            RectTransform trackRect = trackGo.AddComponent<RectTransform>();
            trackRect.anchorMin = new Vector2(0f, 0f);
            trackRect.anchorMax = new Vector2(1f, 0.22f);
            trackRect.offsetMin = new Vector2(14f, 8f);
            trackRect.offsetMax = new Vector2(-14f, -2f);
            Image trackBg = trackGo.AddComponent<Image>();
            UiStyleHelper.ApplySpriteOrFallback(
                trackBg,
                _theme != null ? _theme.ProgressTrackSprite : null,
                Color.white,
                TrackBgColor);
            trackBg.raycastTarget = false;

            var fillGo = new GameObject("StrengthFill");
            fillGo.transform.SetParent(trackGo.transform, false);
            _barFillRect = fillGo.AddComponent<RectTransform>();
            _barFillRect.anchorMin = Vector2.zero;
            _barFillRect.anchorMax = new Vector2(0f, 1f);
            _barFillRect.offsetMin = Vector2.zero;
            _barFillRect.offsetMax = Vector2.zero;
            _barFillImage = fillGo.AddComponent<Image>();
            UiStyleHelper.ApplySpriteOrFallback(
                _barFillImage,
                _theme != null ? _theme.ProgressFillSprite : null,
                NoneColor,
                NoneColor);
            _barFillImage.enabled = false;
            _barFillImage.raycastTarget = false;
        }

        private static Color GetHeatColor(ProximityHeat heat)
        {
            switch (heat)
            {
                case ProximityHeat.Cold:
                    return ColdColor;
                case ProximityHeat.Warm:
                    return WarmColor;
                case ProximityHeat.Hot:
                    return HotColor;
                case ProximityHeat.OnTarget:
                    return OnTargetColor;
                default:
                    return NoneColor;
            }
        }
    }
}

