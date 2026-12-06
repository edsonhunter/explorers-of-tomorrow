using System;
using System.Collections.Generic;
using ExplorersOfTomorrow.Application.Localization;
using ExplorersOfTomorrow.Application.Ports;
using ExplorersOfTomorrow.Application.Services;
using ExplorersOfTomorrow.Domain.Artifacts;
using ExplorersOfTomorrow.Infrastructure.Catalog;
using ExplorersOfTomorrow.Presentation.Common;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ExplorersOfTomorrow.Presentation.Journal
{
    /// <summary>
    /// Responsive uGUI Field Journal overlay with category tabs, artifact silhouettes, curiosities, and set completion showcase.
    /// </summary>
    public sealed class FieldJournalView : MonoBehaviour
    {
        public enum JournalTriggerPlacement
        {
            TopCenter = 0,
            TopRight = 1
        }

        private static readonly Color TriggerBgColor = new Color(0.20f, 0.25f, 0.32f, 0.94f);
        private static readonly Color BackdropColor = new Color(0.04f, 0.05f, 0.07f, 0.78f);
        private static readonly Color CardBgColor = new Color(0.14f, 0.12f, 0.10f, 0.98f);
        private static readonly Color PanelBgColor = new Color(0.19f, 0.16f, 0.13f, 0.96f);
        private static readonly Color TabActiveColor = new Color(0.76f, 0.56f, 0.22f, 1f);
        private static readonly Color TabInactiveColor = new Color(0.25f, 0.22f, 0.19f, 1f);
        private static readonly Color CardSelectedColor = new Color(0.42f, 0.33f, 0.18f, 1f);
        private static readonly Color CardNormalColor = new Color(0.22f, 0.19f, 0.16f, 1f);
        private static readonly Color SilhouetteTint = new Color(0.08f, 0.08f, 0.10f, 0.88f);
        private static readonly Color CompleteBarColor = new Color(0.90f, 0.72f, 0.20f, 1f);
        private static readonly Color ProgressBarColor = new Color(0.24f, 0.68f, 0.45f, 1f);
        private static readonly Color DangerColor = new Color(0.66f, 0.22f, 0.22f, 1f);

        private readonly JournalViewState _state = new JournalViewState();
        private readonly Dictionary<JournalFilterTab, Image> _tabBackgrounds = new Dictionary<JournalFilterTab, Image>();
        private readonly Dictionary<JournalFilterTab, TextMeshProUGUI> _tabLabels = new Dictionary<JournalFilterTab, TextMeshProUGUI>();

        private JournalService _journalService;
        private IArtifactVisualCatalog _visualCatalog;
        private IArtifactVisualCatalog _fallbackVisuals;
        private ILocalizationService _localization;
        private IAudioService _audio;
        private Func<bool> _canOpenCheck;
        private UiThemeSO _theme;
        private bool _isBuilt;

        private GameObject _canvasRoot;
        private TextMeshProUGUI _triggerLabel;
        private GameObject _modalRoot;
        private TextMeshProUGUI _titleLabel;
        private TextMeshProUGUI _overallProgressLabel;

        private GameObject _setBannerRoot;
        private Image _setShowcaseImage;
        private TextMeshProUGUI _setShowcasePlaceholder;
        private TextMeshProUGUI _setHeadingLabel;
        private TextMeshProUGUI _setProgressLabel;
        private RectTransform _setProgressFillRect;
        private Image _setProgressFillImage;

        private RectTransform _gridContent;
        private TextMeshProUGUI _emptyCategoryLabel;

        private Image _detailImage;
        private TextMeshProUGUI _detailPlaceholder;
        private TextMeshProUGUI _detailTitle;
        private TextMeshProUGUI _detailStatus;
        private TextMeshProUGUI _detailSetLabel;
        private TextMeshProUGUI _detailDescription;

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
                return;
            }

            if (UnityEngine.Input.GetKeyDown(KeyCode.J))
            {
                if (_state.IsOpen || _canOpenCheck == null || _canOpenCheck())
                {
                    Toggle();
                }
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
            JournalService journalService,
            IArtifactVisualCatalog visualCatalog,
            IArtifactVisualCatalog fallbackVisuals = null,
            JournalTriggerPlacement placement = JournalTriggerPlacement.TopRight,
            Func<bool> canOpenCheck = null,
            ILocalizationService localization = null,
            IAudioService audio = null,
            UiThemeSO uiTheme = null)
        {
            if (_localization != null)
            {
                _localization.LanguageChanged -= HandleLanguageChanged;
            }

            _journalService = journalService;
            _visualCatalog = visualCatalog;
            _fallbackVisuals = fallbackVisuals;
            _canOpenCheck = canOpenCheck;
            _localization = localization ?? InMemoryLocalizationService.DefaultPortuguese;
            _audio = audio;
            _theme = UiThemeRegistry.Resolve(uiTheme);

            _localization.LanguageChanged += HandleLanguageChanged;

            if (!_isBuilt)
            {
                BuildUi(placement);
            }

            Refresh();
        }

        private void HandleLanguageChanged(LanguageCode _)
        {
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
            JournalSummary summary = _journalService != null ? _journalService.GetOverallSummary() : null;
            if (_triggerLabel != null)
            {
                _triggerLabel.text = JournalViewState.FormatTriggerLabel(summary, loc);
            }

            if (_modalRoot != null)
            {
                _modalRoot.SetActive(_state.IsOpen);
            }

            if (!_state.IsOpen)
            {
                return;
            }

            if (_titleLabel != null)
            {
                _titleLabel.text = loc.Get(LocalizationKeys.JournalTitle);
            }

            if (_setHeadingLabel != null)
            {
                _setHeadingLabel.text = loc.Get(LocalizationKeys.JournalSetHeading);
            }

            if (_emptyCategoryLabel != null)
            {
                _emptyCategoryLabel.text = loc.Get(LocalizationKeys.JournalEmptyCategory);
            }

            if (_overallProgressLabel != null)
            {
                _overallProgressLabel.text = JournalViewState.FormatOverallProgress(summary, loc);
            }

            RefreshTabs();
            RefreshSetBanner();
            RefreshGrid();
            RefreshDetailPanel();
        }

        private void SelectTab(JournalFilterTab tab)
        {
            _audio?.PlaySfx(AudioCueIds.UiClick);
            _state.SelectTab(tab);
            Refresh();
        }

        private void SelectArtifact(string artifactId)
        {
            _audio?.PlaySfx(AudioCueIds.UiClick);
            _state.SelectArtifact(artifactId);
            Refresh();
        }

        private void BuildUi(JournalTriggerPlacement placement)
        {
            _isBuilt = true;

            _canvasRoot = new GameObject("FieldJournalCanvas");
            Canvas canvas = _canvasRoot.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 60;

            CanvasScaler scaler = _canvasRoot.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            _canvasRoot.AddComponent<GraphicRaycaster>();

            BuildTriggerButton(_canvasRoot.transform, placement);
            BuildModal(_canvasRoot.transform);
        }

        private void BuildTriggerButton(Transform parent, JournalTriggerPlacement placement)
        {
            var go = new GameObject("JournalTriggerButton");
            go.transform.SetParent(parent, false);

            RectTransform rect = go.AddComponent<RectTransform>();
            if (placement == JournalTriggerPlacement.TopCenter)
            {
                rect.anchorMin = new Vector2(0.5f, 1f);
                rect.anchorMax = new Vector2(0.5f, 1f);
                rect.pivot = new Vector2(0.5f, 1f);
                rect.anchoredPosition = new Vector2(0f, -28f);
            }
            else
            {
                rect.anchorMin = new Vector2(1f, 1f);
                rect.anchorMax = new Vector2(1f, 1f);
                rect.pivot = new Vector2(1f, 1f);
                rect.anchoredPosition = new Vector2(-28f, -28f);
            }

            rect.sizeDelta = new Vector2(230f, 64f);

            Image bg = go.AddComponent<Image>();
            UiStyleHelper.ApplySpriteOrFallback(
                bg,
                _theme != null ? _theme.ButtonPrimarySprite : null,
                Color.white,
                TriggerBgColor);

            Button button = go.AddComponent<Button>();
            button.targetGraphic = bg;
            UiStyleHelper.ConfigureButtonTransitions(button);
            button.onClick.AddListener(() =>
            {
                _audio?.PlaySfx(AudioCueIds.UiClick);
                Toggle();
            });

            Color triggerTextColor = _theme != null ? _theme.TextOnDark : Color.white;
            _triggerLabel = CreateTextChild(go.transform, "Label", "Di\u00e1rio", 26f, TextAlignmentOptions.Center, triggerTextColor);
            StretchFull(_triggerLabel.rectTransform, 10f, 6f);
        }

        private void BuildModal(Transform parent)
        {
            _modalRoot = new GameObject("JournalModalRoot");
            _modalRoot.transform.SetParent(parent, false);
            RectTransform modalRootRect = _modalRoot.AddComponent<RectTransform>();
            StretchFull(modalRootRect, 0f, 0f);

            Image backdropImage = _modalRoot.AddComponent<Image>();
            backdropImage.color = _theme != null ? _theme.BackdropColor : BackdropColor;
            Button backdropButton = _modalRoot.AddComponent<Button>();
            backdropButton.targetGraphic = backdropImage;
            backdropButton.transition = Selectable.Transition.None;
            backdropButton.onClick.AddListener(Close);

            var cardGo = new GameObject("JournalCard");
            cardGo.transform.SetParent(_modalRoot.transform, false);
            RectTransform cardRect = cardGo.AddComponent<RectTransform>();
            cardRect.anchorMin = new Vector2(0.06f, 0.07f);
            cardRect.anchorMax = new Vector2(0.94f, 0.93f);
            cardRect.offsetMin = Vector2.zero;
            cardRect.offsetMax = Vector2.zero;

            Image cardBg = cardGo.AddComponent<Image>();
            UiStyleHelper.ApplySpriteOrFallback(
                cardBg,
                _theme != null ? _theme.ModalPanelSprite : null,
                _theme != null ? _theme.ModalTint : Color.white,
                CardBgColor);

            VerticalLayoutGroup cardLayout = cardGo.AddComponent<VerticalLayoutGroup>();
            cardLayout.padding = new RectOffset(28, 28, 28, 28);
            cardLayout.spacing = 18f;
            cardLayout.childControlWidth = true;
            cardLayout.childControlHeight = true;
            cardLayout.childForceExpandWidth = true;
            cardLayout.childForceExpandHeight = false;

            BuildHeaderRow(cardGo.transform);
            BuildTabsRow(cardGo.transform);
            BuildSetBanner(cardGo.transform);
            BuildScrollGrid(cardGo.transform);
            BuildDetailPanel(cardGo.transform);

            _modalRoot.SetActive(false);
        }

        private void BuildHeaderRow(Transform parent)
        {
            RectTransform row = CreateLayoutContainer("HeaderRow", parent, 72f, false);
            HorizontalLayoutGroup layout = row.gameObject.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = 16f;
            layout.childAlignment = TextAnchor.MiddleLeft;
            layout.childControlWidth = false;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = true;

            Color titleColor = _theme != null ? _theme.TextOnDark : Color.white;
            Color overallColor = _theme != null ? _theme.AccentGoldOnDark : new Color(0.94f, 0.85f, 0.56f, 1f);
            _titleLabel = CreateTmp("TitleLabel", row, "Di\u00e1rio de Campo", 38f, TextAlignmentOptions.MidlineLeft, titleColor);
            LayoutElement titleLayout = _titleLabel.gameObject.AddComponent<LayoutElement>();
            titleLayout.flexibleWidth = 1f;

            _overallProgressLabel = CreateTmp(
                "OverallProgressLabel",
                row,
                "Descobertos: 0/0 (0%)",
                24f,
                TextAlignmentOptions.MidlineRight,
                overallColor);
            LayoutElement progressLayout = _overallProgressLabel.gameObject.AddComponent<LayoutElement>();
            progressLayout.preferredWidth = 280f;

            UiStyleHelper.CreateCloseButton(row, _theme, DangerColor, 64f, 28f, () =>
            {
                _audio?.PlaySfx(AudioCueIds.UiClick);
                Close();
            });
        }

        private void BuildTabsRow(Transform parent)
        {
            RectTransform row = CreateLayoutContainer("TabsRow", parent, 62f, false);
            HorizontalLayoutGroup layout = row.gameObject.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = 12f;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = true;

            CreateTabButton(row, JournalFilterTab.All);
            CreateTabButton(row, JournalFilterTab.Bones);
            CreateTabButton(row, JournalFilterTab.Pottery);
            CreateTabButton(row, JournalFilterTab.Relics);
        }

        private void CreateTabButton(Transform parent, JournalFilterTab tab)
        {
            Button button = CreateActionButton(
                parent,
                tab + "TabButton",
                JournalViewState.GetTabLabel(tab, _localization),
                TabInactiveColor,
                0f,
                24f,
                () => SelectTab(tab));

            _tabBackgrounds[tab] = button.GetComponent<Image>();
            _tabLabels[tab] = button.GetComponentInChildren<TextMeshProUGUI>();
        }

        private void BuildSetBanner(Transform parent)
        {
            RectTransform banner = CreatePanelContainer(
                "SetBanner",
                parent,
                _theme != null ? _theme.SectionPanelSprite : null,
                Color.white,
                PanelBgColor,
                150f,
                false);
            _setBannerRoot = banner.gameObject;

            HorizontalLayoutGroup layout = banner.gameObject.AddComponent<HorizontalLayoutGroup>();
            layout.padding = new RectOffset(18, 18, 14, 14);
            layout.spacing = 18f;
            layout.childAlignment = TextAnchor.MiddleLeft;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;

            RectTransform artFrame = CreatePanelContainer(
                "SetArtworkFrame",
                banner,
                _theme != null ? _theme.InsetPanelSprite : null,
                _theme != null ? _theme.InsetTint : Color.white,
                new Color(0.11f, 0.10f, 0.09f, 1f),
                120f,
                false);
            LayoutElement artLayout = artFrame.gameObject.GetComponent<LayoutElement>();
            artLayout.preferredWidth = 120f;
            artLayout.minWidth = 120f;

            var artImgGo = new GameObject("SetArtwork");
            artImgGo.transform.SetParent(artFrame, false);
            RectTransform artImgRect = artImgGo.AddComponent<RectTransform>();
            StretchFull(artImgRect, 8f, 8f);
            _setShowcaseImage = artImgGo.AddComponent<Image>();
            _setShowcaseImage.preserveAspect = true;

            Color setPhColor = _theme != null ? _theme.MutedTextOnDark : new Color(0.75f, 0.72f, 0.65f, 1f);
            _setShowcasePlaceholder = CreateTextChild(artFrame, "SetPlaceholder", "?", 40f, TextAlignmentOptions.Center, setPhColor);
            StretchFull(_setShowcasePlaceholder.rectTransform, 4f, 4f);

            RectTransform infoCol = CreateLayoutContainer("SetInfoColumn", banner, 120f, true);
            LayoutElement infoLayout = infoCol.GetComponent<LayoutElement>();
            infoLayout.flexibleWidth = 1f;

            VerticalLayoutGroup infoVBox = infoCol.gameObject.AddComponent<VerticalLayoutGroup>();
            infoVBox.spacing = 10f;
            infoVBox.childAlignment = TextAnchor.MiddleLeft;
            infoVBox.childControlWidth = true;
            infoVBox.childControlHeight = true;
            infoVBox.childForceExpandWidth = true;
            infoVBox.childForceExpandHeight = false;

            Color headingColor = _theme != null ? _theme.MutedTextOnLight : new Color(0.76f, 0.73f, 0.66f, 1f);
            Color progressTextColor = _theme != null ? _theme.TextOnLight : Color.white;
            _setHeadingLabel = CreateTmp("SetHeading", infoCol, "Cole\u00e7\u00e3o em Destaque", 20f, TextAlignmentOptions.MidlineLeft, headingColor);
            _setProgressLabel = CreateTmp("SetProgressLabel", infoCol, "Tiranossauro Rex: 0/4", 28f, TextAlignmentOptions.MidlineLeft, progressTextColor);

            RectTransform barTrack = CreatePanelContainer(
                "ProgressTrack",
                infoCol,
                _theme != null ? _theme.ProgressTrackSprite : null,
                Color.white,
                new Color(0.10f, 0.09f, 0.08f, 1f),
                22f,
                false);
            var fillGo = new GameObject("ProgressFill");
            fillGo.transform.SetParent(barTrack, false);
            _setProgressFillRect = fillGo.AddComponent<RectTransform>();
            _setProgressFillRect.anchorMin = Vector2.zero;
            _setProgressFillRect.anchorMax = new Vector2(0f, 1f);
            _setProgressFillRect.offsetMin = Vector2.zero;
            _setProgressFillRect.offsetMax = Vector2.zero;
            _setProgressFillImage = fillGo.AddComponent<Image>();
            UiStyleHelper.ApplySpriteOrFallback(
                _setProgressFillImage,
                _theme != null ? _theme.ProgressFillSprite : null,
                ProgressBarColor,
                ProgressBarColor);
            _setProgressFillImage.enabled = false;
        }

        private void BuildScrollGrid(Transform parent)
        {
            RectTransform scrollPanel = CreatePanelContainer(
                "ArtifactScrollPanel",
                parent,
                _theme != null ? _theme.InsetPanelSprite : null,
                _theme != null ? _theme.InsetTint : Color.white,
                new Color(0.11f, 0.10f, 0.09f, 0.96f),
                0f,
                true);
            ScrollRect scrollRect = scrollPanel.gameObject.AddComponent<ScrollRect>();
            scrollRect.horizontal = false;
            scrollRect.vertical = true;
            scrollRect.movementType = ScrollRect.MovementType.Clamped;
            scrollRect.scrollSensitivity = 32f;

            var viewportGo = new GameObject("Viewport");
            viewportGo.transform.SetParent(scrollPanel, false);
            RectTransform viewportRect = viewportGo.AddComponent<RectTransform>();
            StretchFull(viewportRect, 14f, 14f);
            viewportGo.AddComponent<RectMask2D>();

            var contentGo = new GameObject("GridContent");
            contentGo.transform.SetParent(viewportGo.transform, false);
            _gridContent = contentGo.AddComponent<RectTransform>();
            _gridContent.anchorMin = new Vector2(0f, 1f);
            _gridContent.anchorMax = new Vector2(1f, 1f);
            _gridContent.pivot = new Vector2(0.5f, 1f);
            _gridContent.anchoredPosition = Vector2.zero;
            _gridContent.sizeDelta = Vector2.zero;

            GridLayoutGroup grid = contentGo.AddComponent<GridLayoutGroup>();
            grid.cellSize = new Vector2(210f, 230f);
            grid.spacing = new Vector2(16f, 16f);
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = 3;
            grid.childAlignment = TextAnchor.UpperCenter;
            grid.padding = new RectOffset(8, 8, 8, 8);

            ContentSizeFitter fitter = contentGo.AddComponent<ContentSizeFitter>();
            fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            scrollRect.viewport = viewportRect;
            scrollRect.content = _gridContent;

            Color emptyColor = _theme != null ? _theme.MutedTextOnDark : new Color(0.75f, 0.72f, 0.66f, 1f);
            _emptyCategoryLabel = CreateTextChild(
                scrollPanel,
                "EmptyCategoryLabel",
                "Nenhum artefato nesta categoria ainda.",
                26f,
                TextAlignmentOptions.Center,
                emptyColor);
            StretchFull(_emptyCategoryLabel.rectTransform, 24f, 24f);
            _emptyCategoryLabel.gameObject.SetActive(false);
        }

        private void BuildDetailPanel(Transform parent)
        {
            RectTransform panel = CreatePanelContainer(
                "DetailPanel",
                parent,
                _theme != null ? _theme.SectionPanelSprite : null,
                Color.white,
                PanelBgColor,
                260f,
                false);
            HorizontalLayoutGroup layout = panel.gameObject.AddComponent<HorizontalLayoutGroup>();
            layout.padding = new RectOffset(18, 18, 18, 18);
            layout.spacing = 20f;
            layout.childAlignment = TextAnchor.MiddleLeft;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = true;

            RectTransform previewFrame = CreatePanelContainer(
                "DetailPreviewFrame",
                panel,
                _theme != null ? _theme.InsetPanelSprite : null,
                _theme != null ? _theme.InsetTint : Color.white,
                new Color(0.11f, 0.10f, 0.09f, 1f),
                200f,
                false);
            LayoutElement previewLayout = previewFrame.GetComponent<LayoutElement>();
            previewLayout.preferredWidth = 200f;
            previewLayout.minWidth = 200f;

            var previewGo = new GameObject("DetailImage");
            previewGo.transform.SetParent(previewFrame, false);
            RectTransform previewRect = previewGo.AddComponent<RectTransform>();
            StretchFull(previewRect, 14f, 14f);
            _detailImage = previewGo.AddComponent<Image>();
            _detailImage.preserveAspect = true;

            Color detailPhColor = _theme != null ? _theme.MutedTextOnDark : new Color(0.75f, 0.72f, 0.65f, 1f);
            _detailPlaceholder = CreateTextChild(previewFrame, "DetailPlaceholder", "?", 64f, TextAlignmentOptions.Center, detailPhColor);
            StretchFull(_detailPlaceholder.rectTransform, 8f, 8f);

            RectTransform textCol = CreateLayoutContainer("DetailTextColumn", panel, 0f, true);
            LayoutElement textLayout = textCol.GetComponent<LayoutElement>();
            textLayout.flexibleWidth = 1f;

            VerticalLayoutGroup textVBox = textCol.gameObject.AddComponent<VerticalLayoutGroup>();
            textVBox.spacing = 8f;
            textVBox.childAlignment = TextAnchor.UpperLeft;
            textVBox.childControlWidth = true;
            textVBox.childControlHeight = true;
            textVBox.childForceExpandWidth = true;
            textVBox.childForceExpandHeight = false;

            Color dTitleColor = _theme != null ? _theme.TextOnLight : Color.white;
            Color dStatusColor = _theme != null ? _theme.AccentAmberOnLight : new Color(0.94f, 0.85f, 0.56f, 1f);
            Color dSetColor = _theme != null ? _theme.AccentGreenOnLight : new Color(0.62f, 0.86f, 0.68f, 1f);
            Color dDescColor = _theme != null ? _theme.TextOnLight : new Color(0.92f, 0.90f, 0.86f, 1f);

            _detailTitle = CreateTmp("DetailTitle", textCol, "???", 32f, TextAlignmentOptions.TopLeft, dTitleColor);
            _detailStatus = CreateTmp("DetailStatus", textCol, string.Empty, 22f, TextAlignmentOptions.TopLeft, dStatusColor);
            _detailSetLabel = CreateTmp("DetailSet", textCol, string.Empty, 20f, TextAlignmentOptions.TopLeft, dSetColor);
            _detailDescription = CreateTmp("DetailDescription", textCol, string.Empty, 24f, TextAlignmentOptions.TopLeft, dDescColor);
            _detailDescription.textWrappingMode = TextWrappingModes.Normal;
            _detailDescription.overflowMode = TextOverflowModes.Overflow;
            LayoutElement descLayout = _detailDescription.gameObject.AddComponent<LayoutElement>();
            descLayout.flexibleHeight = 1f;
        }

        private void RefreshTabs()
        {
            ILocalizationService loc = _localization ?? InMemoryLocalizationService.DefaultPortuguese;
            foreach (KeyValuePair<JournalFilterTab, Image> pair in _tabBackgrounds)
            {
                bool active = pair.Key == _state.ActiveTab;
                if (pair.Value != null)
                {
                    if (_theme != null)
                    {
                        UiStyleHelper.ApplySpriteOrFallback(
                            pair.Value,
                            active ? _theme.ButtonHighlightSprite : _theme.ButtonPrimarySprite,
                            active ? Color.white : _theme.TabInactiveTint,
                            active ? TabActiveColor : TabInactiveColor);
                    }
                    else
                    {
                        pair.Value.color = active ? TabActiveColor : TabInactiveColor;
                    }
                }

                if (_tabLabels.TryGetValue(pair.Key, out TextMeshProUGUI label) && label != null)
                {
                    label.text = JournalViewState.GetTabLabel(pair.Key, loc);
                    label.color = _theme != null
                        ? (active ? _theme.TextOnLight : _theme.MutedTextOnDark)
                        : Color.white;
                }
            }
        }

        private void RefreshSetBanner()
        {
            if (_setBannerRoot == null)
            {
                return;
            }

            ILocalizationService loc = _localization ?? InMemoryLocalizationService.DefaultPortuguese;
            IReadOnlyList<JournalSetProgress> sets = _journalService != null
                ? _journalService.GetAllSetProgress()
                : Array.Empty<JournalSetProgress>();

            if (sets.Count == 0)
            {
                _setBannerRoot.SetActive(false);
                return;
            }

            _setBannerRoot.SetActive(true);
            JournalSetProgress primary = sets[0];
            string displayName = ResolveSetDisplayName(primary.SetId);

            if (_setProgressLabel != null)
            {
                _setProgressLabel.text = JournalViewState.FormatSetProgress(primary, displayName, loc);
            }

            float ratio = primary.TotalCount > 0
                ? Mathf.Clamp01((float)primary.DiscoveredCount / primary.TotalCount)
                : 0f;

            if (_setProgressFillRect != null)
            {
                _setProgressFillRect.anchorMax = new Vector2(ratio, 1f);
            }

            if (_setProgressFillImage != null)
            {
                _setProgressFillImage.enabled = ratio > 0.001f;
                _setProgressFillImage.color = primary.IsComplete ? CompleteBarColor : ProgressBarColor;
            }

            Sprite setSprite = ResolveSetCompletedSprite(primary.SetId);
            Color silTint = _theme != null ? _theme.SilhouetteOnDarkTint : SilhouetteTint;
            ApplyArtwork(_setShowcaseImage, _setShowcasePlaceholder, setSprite, primary.IsComplete, silTint);
        }

        private void RefreshGrid()
        {
            if (_gridContent == null)
            {
                return;
            }

            for (int i = _gridContent.childCount - 1; i >= 0; i--)
            {
                Destroy(_gridContent.GetChild(i).gameObject);
            }

            IReadOnlyList<JournalCatalogEntry> entries = _state.GetVisibleEntries(_journalService);
            JournalCatalogEntry selectedEntry = _state.GetSelectedEntry(_journalService);

            if (_emptyCategoryLabel != null)
            {
                _emptyCategoryLabel.gameObject.SetActive(entries.Count == 0);
            }

            for (int i = 0; i < entries.Count; i++)
            {
                JournalCatalogEntry entry = entries[i];
                bool isSelected = selectedEntry != null &&
                    string.Equals(entry.Definition.Id, selectedEntry.Definition.Id, StringComparison.Ordinal);

                CreateGridCard(entry, isSelected);
            }
        }

        private void CreateGridCard(JournalCatalogEntry entry, bool isSelected)
        {
            var cardGo = new GameObject("ArtifactCard_" + entry.Definition.Id);
            cardGo.transform.SetParent(_gridContent, false);

            Image cardBg = cardGo.AddComponent<Image>();
            Sprite cardSprite = _theme != null
                ? (isSelected ? _theme.CardSelectedSprite : _theme.CardNormalSprite)
                : null;
            Color cardTint = _theme != null
                ? (isSelected ? _theme.CardSelectedTint : Color.white)
                : Color.white;
            UiStyleHelper.ApplySpriteOrFallback(cardBg, cardSprite, cardTint, isSelected ? CardSelectedColor : CardNormalColor);

            Button button = cardGo.AddComponent<Button>();
            button.targetGraphic = cardBg;
            UiStyleHelper.ConfigureButtonTransitions(button);
            string artifactId = entry.Definition.Id;
            button.onClick.AddListener(() => SelectArtifact(artifactId));

            VerticalLayoutGroup layout = cardGo.AddComponent<VerticalLayoutGroup>();
            layout.padding = new RectOffset(12, 12, 12, 12);
            layout.spacing = 6f;
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;

            var iconContainer = new GameObject("IconContainer");
            iconContainer.transform.SetParent(cardGo.transform, false);
            iconContainer.AddComponent<RectTransform>();
            LayoutElement iconLayout = iconContainer.AddComponent<LayoutElement>();
            iconLayout.preferredHeight = 115f;
            iconLayout.flexibleHeight = 1f;

            var imgGo = new GameObject("Icon");
            imgGo.transform.SetParent(iconContainer.transform, false);
            RectTransform imgRect = imgGo.AddComponent<RectTransform>();
            StretchFull(imgRect, 4f, 4f);
            Image iconImage = imgGo.AddComponent<Image>();
            iconImage.preserveAspect = true;

            Color cardPhColor = _theme != null ? _theme.MutedTextOnLight : Color.white;
            TextMeshProUGUI placeholder = CreateTextChild(iconContainer.transform, "Placeholder", "?", 48f, TextAlignmentOptions.Center, cardPhColor);
            StretchFull(placeholder.rectTransform, 0f, 0f);

            Sprite sprite = ResolveArtifactSprite(entry.Definition);
            Color silTint = _theme != null ? _theme.SilhouetteOnLightTint : SilhouetteTint;
            ApplyArtwork(iconImage, placeholder, sprite, entry.IsDiscovered, silTint);

            ILocalizationService loc = _localization ?? InMemoryLocalizationService.DefaultPortuguese;
            Color cardTitleColor = _theme != null ? _theme.TextOnLight : Color.white;
            TextMeshProUGUI titleLabel = CreateTmp(
                "Title",
                cardGo.transform,
                JournalViewState.FormatEntryTitle(entry, loc),
                22f,
                TextAlignmentOptions.Center,
                cardTitleColor);
            LayoutElement titleLayout = titleLabel.gameObject.AddComponent<LayoutElement>();
            titleLayout.preferredHeight = 32f;

            string badgeText = entry.IsDiscovered ? $"x{entry.DiscoveryCount}" : loc.Get(LocalizationKeys.JournalLockedBadge);
            Color badgeColor = _theme != null
                ? (entry.IsDiscovered ? _theme.AccentGreenOnLight : _theme.MutedTextOnLight)
                : (entry.IsDiscovered ? new Color(0.62f, 0.86f, 0.68f, 1f) : new Color(0.65f, 0.62f, 0.58f, 1f));

            TextMeshProUGUI badgeLabel = CreateTmp("CountBadge", cardGo.transform, badgeText, 18f, TextAlignmentOptions.Center, badgeColor);
            LayoutElement badgeLayout = badgeLabel.gameObject.AddComponent<LayoutElement>();
            badgeLayout.preferredHeight = 24f;
        }

        private void RefreshDetailPanel()
        {
            ILocalizationService loc = _localization ?? InMemoryLocalizationService.DefaultPortuguese;
            Color detailSilTint = _theme != null ? _theme.SilhouetteOnDarkTint : SilhouetteTint;
            JournalCatalogEntry entry = _state.GetSelectedEntry(_journalService);
            if (entry == null)
            {
                ApplyArtwork(_detailImage, _detailPlaceholder, null, false, detailSilTint);
                if (_detailTitle != null)
                {
                    _detailTitle.text = loc.Get(LocalizationKeys.JournalNoItemSelected);
                }

                if (_detailStatus != null)
                {
                    _detailStatus.text = string.Empty;
                }

                if (_detailSetLabel != null)
                {
                    _detailSetLabel.gameObject.SetActive(false);
                }

                if (_detailDescription != null)
                {
                    _detailDescription.text = string.Empty;
                }

                return;
            }

            Sprite sprite = ResolveArtifactSprite(entry.Definition);
            ApplyArtwork(_detailImage, _detailPlaceholder, sprite, entry.IsDiscovered, detailSilTint);

            if (_detailTitle != null)
            {
                _detailTitle.text = JournalViewState.FormatEntryTitle(entry, loc);
            }

            if (_detailStatus != null)
            {
                _detailStatus.text = JournalViewState.FormatDiscoveryCount(entry, loc);
            }

            if (_detailSetLabel != null)
            {
                bool hasSet = !string.IsNullOrWhiteSpace(entry.Definition.SetId);
                _detailSetLabel.gameObject.SetActive(hasSet);
                if (hasSet)
                {
                    _detailSetLabel.text = loc.Format(LocalizationKeys.JournalCollectionFormat, ResolveSetDisplayName(entry.Definition.SetId));
                }
            }

            if (_detailDescription != null)
            {
                _detailDescription.text = JournalViewState.FormatEntryDescription(entry, loc);
            }
        }

        private Sprite ResolveArtifactSprite(ArtifactDefinition artifact)
        {
            if (artifact == null)
            {
                return null;
            }

            if (_visualCatalog != null &&
                _visualCatalog.TryGetSprite(artifact.Id, out Sprite sprite) &&
                sprite != null)
            {
                return sprite;
            }

            if (_fallbackVisuals != null &&
                _fallbackVisuals.TryGetSprite(artifact.Id, out Sprite fallback) &&
                fallback != null)
            {
                return fallback;
            }

            return null;
        }

        private Sprite ResolveSetCompletedSprite(string setId)
        {
            if (string.IsNullOrWhiteSpace(setId))
            {
                return null;
            }

            if (_visualCatalog != null &&
                _visualCatalog.TryGetSetCompletedSprite(setId, out Sprite sprite) &&
                sprite != null)
            {
                return sprite;
            }

            if (_fallbackVisuals != null &&
                _fallbackVisuals.TryGetSetCompletedSprite(setId, out Sprite fallback) &&
                fallback != null)
            {
                return fallback;
            }

            return null;
        }

        private string ResolveSetDisplayName(string setId)
        {
            if (string.IsNullOrWhiteSpace(setId))
            {
                return string.Empty;
            }

            if (_visualCatalog != null &&
                _visualCatalog.TryGetSetDisplayName(setId, out string name) &&
                !string.IsNullOrWhiteSpace(name))
            {
                return name;
            }

            if (_fallbackVisuals != null &&
                _fallbackVisuals.TryGetSetDisplayName(setId, out string fallbackName) &&
                !string.IsNullOrWhiteSpace(fallbackName))
            {
                return fallbackName;
            }

            return setId.Trim();
        }

        private static void ApplyArtwork(Image image, TextMeshProUGUI placeholder, Sprite sprite, bool isUnlocked, Color silhouetteTint)
        {
            if (image != null)
            {
                bool hasSprite = sprite != null;
                image.enabled = hasSprite;
                image.sprite = sprite;
                image.color = isUnlocked ? Color.white : silhouetteTint;
            }

            if (placeholder != null)
            {
                placeholder.gameObject.SetActive(sprite == null);
            }
        }

        private static RectTransform CreateLayoutContainer(string name, Transform parent, float preferredHeight, bool flexibleHeight)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rect = go.AddComponent<RectTransform>();

            LayoutElement layout = go.AddComponent<LayoutElement>();
            if (preferredHeight > 0f)
            {
                layout.preferredHeight = preferredHeight;
                layout.minHeight = preferredHeight;
            }

            if (flexibleHeight)
            {
                layout.flexibleHeight = 1f;
            }

            return rect;
        }

        private static RectTransform CreatePanelContainer(
            string name,
            Transform parent,
            Sprite sprite,
            Color spriteTint,
            Color fallbackColor,
            float preferredHeight,
            bool flexibleHeight)
        {
            RectTransform rect = CreateLayoutContainer(name, parent, preferredHeight, flexibleHeight);
            Image image = rect.gameObject.AddComponent<Image>();
            UiStyleHelper.ApplySpriteOrFallback(image, sprite, spriteTint, fallbackColor);
            return rect;
        }

        private Button CreateActionButton(
            Transform parent,
            string name,
            string label,
            Color bgColor,
            float preferredWidth,
            float fontSize,
            Action onClick)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);

            if (preferredWidth > 0f)
            {
                LayoutElement layout = go.AddComponent<LayoutElement>();
                layout.preferredWidth = preferredWidth;
                layout.minWidth = preferredWidth;
            }

            Image bg = go.AddComponent<Image>();
            UiStyleHelper.ApplySpriteOrFallback(
                bg,
                _theme != null ? _theme.ButtonPrimarySprite : null,
                Color.white,
                bgColor);

            Button button = go.AddComponent<Button>();
            button.targetGraphic = bg;
            UiStyleHelper.ConfigureButtonTransitions(button);
            button.onClick.AddListener(() => onClick?.Invoke());

            TextMeshProUGUI tmp = CreateTextChild(go.transform, "Label", label, fontSize, TextAlignmentOptions.Center, Color.white);
            StretchFull(tmp.rectTransform, 6f, 4f);
            return button;
        }

        private TextMeshProUGUI CreateTextChild(
            Transform parent,
            string name,
            string text,
            float fontSize,
            TextAlignmentOptions alignment,
            Color color)
        {
            return CreateTmp(name, parent, text, fontSize, alignment, color);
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
