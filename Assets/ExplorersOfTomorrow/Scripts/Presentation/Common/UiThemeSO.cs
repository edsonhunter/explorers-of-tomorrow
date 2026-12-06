using TMPro;
using UnityEngine;

namespace ExplorersOfTomorrow.Presentation.Common
{
    /// <summary>
    /// ScriptableObject holding sprites, font, and contrast-tuned semantic colors for runtime-built uGUI panels.
    /// </summary>
    [CreateAssetMenu(fileName = "UiTheme", menuName = "Explorers of Tomorrow/UI Theme")]
    public sealed class UiThemeSO : ScriptableObject
    {
        [Header("Typography")]
        [SerializeField] private TMP_FontAsset _font = null;

        [Header("Panels & Cards")]
        [SerializeField] private Sprite _modalPanelSprite = null;
        [SerializeField] private Sprite _sectionPanelSprite = null;
        [SerializeField] private Sprite _insetPanelSprite = null;
        [SerializeField] private Sprite _cardNormalSprite = null;
        [SerializeField] private Sprite _cardSelectedSprite = null;
        [SerializeField] private Sprite _hudPillSprite = null;

        [Header("Buttons & Icons")]
        [SerializeField] private Sprite _buttonPrimarySprite = null;
        [SerializeField] private Sprite _buttonSecondarySprite = null;
        [SerializeField] private Sprite _buttonHighlightSprite = null;
        [SerializeField] private Sprite _buttonNeutralTintableSprite = null;
        [SerializeField] private Sprite _buttonSquareTintableSprite = null;
        [SerializeField] private Sprite _buttonSquareSecondarySprite = null;
        [SerializeField] private Sprite _closeIconSprite = null;

        [Header("Bars, Pips & Radar")]
        [SerializeField] private Sprite _progressTrackSprite = null;
        [SerializeField] private Sprite _progressFillSprite = null;
        [SerializeField] private Sprite _pipEmptySprite = null;
        [SerializeField] private Sprite _pipFilledSprite = null;
        [SerializeField] private Sprite _radarBeaconSprite = null;

        [Header("Surface Tints")]
        [SerializeField] private Color _backdropColor = new Color(0.04f, 0.05f, 0.07f, 0.76f);
        [SerializeField] private Color _modalTint = Color.white;
        [SerializeField] private Color _hudPillTint = new Color(0.92f, 0.88f, 0.84f, 0.96f);
        [SerializeField] private Color _insetTint = new Color(0.76f, 0.68f, 0.60f, 1f);
        [SerializeField] private Color _cardSelectedTint = new Color(1.00f, 0.90f, 0.62f, 1f);
        [SerializeField] private Color _tabInactiveTint = new Color(0.82f, 0.78f, 0.74f, 1f);
        [SerializeField] private Color _positiveTint = new Color(0.24f, 0.60f, 0.36f, 1f);
        [SerializeField] private Color _dangerTint = new Color(0.78f, 0.26f, 0.23f, 1f);
        [SerializeField] private Color _disabledTint = new Color(0.56f, 0.53f, 0.49f, 1f);

        [Header("Text & Silhouette Colors")]
        [SerializeField] private Color _textOnDark = new Color(1.00f, 0.97f, 0.92f, 1f);
        [SerializeField] private Color _mutedTextOnDark = new Color(0.89f, 0.84f, 0.75f, 1f);
        [SerializeField] private Color _accentGoldOnDark = new Color(1.00f, 0.88f, 0.49f, 1f);
        [SerializeField] private Color _textOnLight = new Color(0.18f, 0.11f, 0.05f, 1f);
        [SerializeField] private Color _mutedTextOnLight = new Color(0.37f, 0.27f, 0.19f, 1f);
        [SerializeField] private Color _accentGreenOnLight = new Color(0.12f, 0.42f, 0.23f, 1f);
        [SerializeField] private Color _accentAmberOnLight = new Color(0.60f, 0.35f, 0.07f, 1f);
        [SerializeField] private Color _silhouetteOnLightTint = new Color(0.20f, 0.16f, 0.12f, 0.85f);
        [SerializeField] private Color _silhouetteOnDarkTint = new Color(0.12f, 0.10f, 0.08f, 0.90f);

        public TMP_FontAsset Font => _font;

        public Sprite ModalPanelSprite => _modalPanelSprite;
        public Sprite SectionPanelSprite => _sectionPanelSprite;
        public Sprite InsetPanelSprite => _insetPanelSprite;
        public Sprite CardNormalSprite => _cardNormalSprite;
        public Sprite CardSelectedSprite => _cardSelectedSprite;
        public Sprite HudPillSprite => _hudPillSprite;

        public Sprite ButtonPrimarySprite => _buttonPrimarySprite;
        public Sprite ButtonSecondarySprite => _buttonSecondarySprite;
        public Sprite ButtonHighlightSprite => _buttonHighlightSprite;
        public Sprite ButtonNeutralTintableSprite => _buttonNeutralTintableSprite;
        public Sprite ButtonSquareTintableSprite => _buttonSquareTintableSprite;
        public Sprite ButtonSquareSecondarySprite => _buttonSquareSecondarySprite;
        public Sprite CloseIconSprite => _closeIconSprite;

        public Sprite ProgressTrackSprite => _progressTrackSprite;
        public Sprite ProgressFillSprite => _progressFillSprite;
        public Sprite PipEmptySprite => _pipEmptySprite;
        public Sprite PipFilledSprite => _pipFilledSprite;
        public Sprite RadarBeaconSprite => _radarBeaconSprite;

        public Color BackdropColor => _backdropColor;
        public Color ModalTint => _modalTint;
        public Color HudPillTint => _hudPillTint;
        public Color InsetTint => _insetTint;
        public Color CardSelectedTint => _cardSelectedTint;
        public Color TabInactiveTint => _tabInactiveTint;
        public Color PositiveTint => _positiveTint;
        public Color DangerTint => _dangerTint;
        public Color DisabledTint => _disabledTint;

        public Color TextOnDark => _textOnDark;
        public Color MutedTextOnDark => _mutedTextOnDark;
        public Color AccentGoldOnDark => _accentGoldOnDark;
        public Color TextOnLight => _textOnLight;
        public Color MutedTextOnLight => _mutedTextOnLight;
        public Color AccentGreenOnLight => _accentGreenOnLight;
        public Color AccentAmberOnLight => _accentAmberOnLight;
        public Color SilhouetteOnLightTint => _silhouetteOnLightTint;
        public Color SilhouetteOnDarkTint => _silhouetteOnDarkTint;
    }
}

