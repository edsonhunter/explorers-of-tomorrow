using System;
using System.Collections.Generic;
using ExplorersOfTomorrow.Application.Localization;
using ExplorersOfTomorrow.Application.Ports;
using ExplorersOfTomorrow.Application.Services;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ExplorersOfTomorrow.Presentation.Navigation
{
    /// <summary>
    /// Responsive uGUI panel listing campaign and custom excavation sites with filtering and custom map actions.
    /// </summary>
    public sealed class MapListPanelView : MonoBehaviour
    {
        private static readonly Color CardBgColor = new Color(0.14f, 0.12f, 0.10f, 0.94f);
        private static readonly Color ListBgColor = new Color(0.11f, 0.10f, 0.09f, 0.96f);
        private static readonly Color RowSelectedColor = new Color(0.42f, 0.33f, 0.18f, 1f);
        private static readonly Color RowNormalColor = new Color(0.21f, 0.18f, 0.15f, 1f);
        private static readonly Color TabActiveColor = new Color(0.76f, 0.56f, 0.22f, 1f);
        private static readonly Color TabInactiveColor = new Color(0.25f, 0.22f, 0.19f, 1f);
        private static readonly Color EditButtonColor = new Color(0.24f, 0.44f, 0.58f, 1f);
        private static readonly Color DeleteButtonColor = new Color(0.64f, 0.22f, 0.22f, 1f);

        private readonly MapSelectionViewState _state = new MapSelectionViewState();
        private readonly Dictionary<MapListFilter, Image> _tabBackgrounds = new Dictionary<MapListFilter, Image>();
        private readonly Dictionary<MapListFilter, TextMeshProUGUI> _tabLabels = new Dictionary<MapListFilter, TextMeshProUGUI>();

        private MapSelectionService _service;
        private ILocalizationService _localization;
        private IAudioService _audio;
        private bool _isBuilt;
        private GameObject _canvasRoot;
        private CanvasGroup _canvasGroup;
        private TextMeshProUGUI _titleLabel;
        private TextMeshProUGUI _campaignProgressLabel;
        private RectTransform _listContent;
        private TextMeshProUGUI _emptyLabel;
        private TextMeshProUGUI _selectedFooterLabel;

        public string SelectedMapId => _state.SelectedMapId;

        public event Action<string> SelectedMapChanged;
        public event Action<string> EditMapRequested;
        public event Action<string> DeleteMapRequested;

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
            MapSelectionService service,
            string initialSelectedMapId,
            ILocalizationService localization = null,
            IAudioService audio = null)
        {
            if (_localization != null)
            {
                _localization.LanguageChanged -= HandleLanguageChanged;
            }

            _service = service;
            _localization = localization ?? InMemoryLocalizationService.DefaultPortuguese;
            _audio = audio;
            _state.SelectMap(initialSelectedMapId);

            _localization.LanguageChanged += HandleLanguageChanged;

            if (!_isBuilt)
            {
                BuildUi();
            }

            Refresh();
        }

        private void HandleLanguageChanged(LanguageCode _)
        {
            Refresh();
        }

        public void SetInteractable(bool interactable)
        {
            if (_canvasGroup != null)
            {
                _canvasGroup.interactable = interactable;
                _canvasGroup.blocksRaycasts = interactable;
            }
        }

        public void Refresh()
        {
            if (!_isBuilt)
            {
                return;
            }

            ILocalizationService loc = _localization ?? InMemoryLocalizationService.DefaultPortuguese;
            IReadOnlyList<MapCatalogEntry> allMaps = _service != null
                ? _service.GetAvailableMaps()
                : Array.Empty<MapCatalogEntry>();

            string previousSelection = _state.SelectedMapId;
            MapCatalogEntry selected = _state.ReconcileSelection(allMaps, _service);

            if (_titleLabel != null)
            {
                _titleLabel.text = loc.Get(LocalizationKeys.MapPanelTitle);
            }

            if (_emptyLabel != null)
            {
                _emptyLabel.text = loc.Get(LocalizationKeys.MapEmptyList);
            }

            if (_campaignProgressLabel != null)
            {
                _campaignProgressLabel.text = MapSelectionViewState.FormatCampaignProgress(allMaps, loc);
            }

            RefreshTabs();
            RefreshRows(allMaps, selected);

            if (_selectedFooterLabel != null)
            {
                _selectedFooterLabel.text = MapSelectionViewState.FormatSelectedFooter(selected, loc);
            }

            if (!string.Equals(previousSelection, _state.SelectedMapId, StringComparison.OrdinalIgnoreCase))
            {
                SelectedMapChanged?.Invoke(_state.SelectedMapId);
            }
        }

        private void SelectFilter(MapListFilter filter)
        {
            _audio?.PlaySfx(AudioCueIds.UiClick);
            _state.SelectFilter(filter);
            Refresh();
        }

        private void SelectMap(string mapId)
        {
            _audio?.PlaySfx(AudioCueIds.UiClick);
            string previous = _state.SelectedMapId;
            _state.SelectMap(mapId);
            Refresh();

            if (!string.Equals(previous, _state.SelectedMapId, StringComparison.OrdinalIgnoreCase))
            {
                SelectedMapChanged?.Invoke(_state.SelectedMapId);
            }
        }

        private void BuildUi()
        {
            _isBuilt = true;

            _canvasRoot = new GameObject("MapSelectionListCanvas");
            Canvas canvas = _canvasRoot.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 40;

            CanvasScaler scaler = _canvasRoot.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            _canvasRoot.AddComponent<GraphicRaycaster>();
            _canvasGroup = _canvasRoot.AddComponent<CanvasGroup>();

            var panelGo = new GameObject("MapSelectionPanel");
            panelGo.transform.SetParent(_canvasRoot.transform, false);
            RectTransform panelRect = panelGo.AddComponent<RectTransform>();
            panelRect.anchorMin = new Vector2(0.06f, 0.17f);
            panelRect.anchorMax = new Vector2(0.94f, 0.87f);
            panelRect.offsetMin = Vector2.zero;
            panelRect.offsetMax = Vector2.zero;

            Image panelBg = panelGo.AddComponent<Image>();
            panelBg.color = CardBgColor;

            VerticalLayoutGroup layout = panelGo.AddComponent<VerticalLayoutGroup>();
            layout.padding = new RectOffset(26, 26, 24, 24);
            layout.spacing = 16f;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;

            BuildHeader(panelGo.transform);
            BuildFilterTabs(panelGo.transform);
            BuildScrollList(panelGo.transform);
            BuildFooter(panelGo.transform);
        }

        private void BuildHeader(Transform parent)
        {
            RectTransform row = CreateLayoutContainer("HeaderRow", parent, 62f, false);
            HorizontalLayoutGroup layout = row.gameObject.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = 12f;
            layout.childAlignment = TextAnchor.MiddleLeft;
            layout.childControlWidth = false;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = true;

            _titleLabel = CreateTmp("Title", row, "Locais de Escava\u00e7\u00e3o", 36f, TextAlignmentOptions.MidlineLeft, Color.white);
            LayoutElement titleLayout = _titleLabel.gameObject.AddComponent<LayoutElement>();
            titleLayout.flexibleWidth = 1f;

            _campaignProgressLabel = CreateTmp(
                "CampaignProgress",
                row,
                "Campanha: 0/0",
                24f,
                TextAlignmentOptions.MidlineRight,
                new Color(0.94f, 0.85f, 0.56f, 1f));
            LayoutElement progressLayout = _campaignProgressLabel.gameObject.AddComponent<LayoutElement>();
            progressLayout.preferredWidth = 220f;
        }

        private void BuildFilterTabs(Transform parent)
        {
            RectTransform row = CreateLayoutContainer("FilterTabsRow", parent, 58f, false);
            HorizontalLayoutGroup layout = row.gameObject.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = 12f;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = true;

            CreateFilterTabButton(row, MapListFilter.All);
            CreateFilterTabButton(row, MapListFilter.Campaign);
            CreateFilterTabButton(row, MapListFilter.Custom);
        }

        private void CreateFilterTabButton(Transform parent, MapListFilter filter)
        {
            Button button = CreateActionButton(
                parent,
                filter + "TabButton",
                MapSelectionViewState.GetFilterLabel(filter, _localization),
                TabInactiveColor,
                0f,
                24f,
                () => SelectFilter(filter));

            _tabBackgrounds[filter] = button.GetComponent<Image>();
            _tabLabels[filter] = button.GetComponentInChildren<TextMeshProUGUI>();
        }

        private void BuildScrollList(Transform parent)
        {
            RectTransform listPanel = CreatePanelContainer("MapScrollPanel", parent, ListBgColor, 0f, true);
            ScrollRect scrollRect = listPanel.gameObject.AddComponent<ScrollRect>();
            scrollRect.horizontal = false;
            scrollRect.vertical = true;
            scrollRect.movementType = ScrollRect.MovementType.Clamped;
            scrollRect.scrollSensitivity = 32f;

            var viewportGo = new GameObject("Viewport");
            viewportGo.transform.SetParent(listPanel, false);
            RectTransform viewportRect = viewportGo.AddComponent<RectTransform>();
            StretchFull(viewportRect, 12f, 12f);
            viewportGo.AddComponent<RectMask2D>();

            var contentGo = new GameObject("ListContent");
            contentGo.transform.SetParent(viewportGo.transform, false);
            _listContent = contentGo.AddComponent<RectTransform>();
            _listContent.anchorMin = new Vector2(0f, 1f);
            _listContent.anchorMax = new Vector2(1f, 1f);
            _listContent.pivot = new Vector2(0.5f, 1f);
            _listContent.anchoredPosition = Vector2.zero;
            _listContent.sizeDelta = Vector2.zero;

            VerticalLayoutGroup vLayout = contentGo.AddComponent<VerticalLayoutGroup>();
            vLayout.spacing = 14f;
            vLayout.padding = new RectOffset(8, 8, 8, 8);
            vLayout.childControlWidth = true;
            vLayout.childControlHeight = true;
            vLayout.childForceExpandWidth = true;
            vLayout.childForceExpandHeight = false;

            ContentSizeFitter fitter = contentGo.AddComponent<ContentSizeFitter>();
            fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            scrollRect.viewport = viewportRect;
            scrollRect.content = _listContent;

            _emptyLabel = CreateTmp(
                "EmptyLabel",
                listPanel,
                "Nenhum mapa encontrado nesta aba.",
                24f,
                TextAlignmentOptions.Center,
                new Color(0.75f, 0.72f, 0.66f, 1f));
            StretchFull(_emptyLabel.rectTransform, 24f, 24f);
            _emptyLabel.gameObject.SetActive(false);
        }

        private void BuildFooter(Transform parent)
        {
            RectTransform footer = CreatePanelContainer("SelectedFooter", parent, new Color(0.19f, 0.16f, 0.13f, 0.96f), 54f, false);
            _selectedFooterLabel = CreateTmp(
                "SelectedFooterLabel",
                footer,
                "Nenhum mapa dispon\u00edvel",
                24f,
                TextAlignmentOptions.Center,
                new Color(0.95f, 0.89f, 0.72f, 1f));
            StretchFull(_selectedFooterLabel.rectTransform, 14f, 6f);
        }

        private void RefreshTabs()
        {
            ILocalizationService loc = _localization ?? InMemoryLocalizationService.DefaultPortuguese;
            foreach (KeyValuePair<MapListFilter, Image> pair in _tabBackgrounds)
            {
                if (pair.Value != null)
                {
                    pair.Value.color = pair.Key == _state.ActiveFilter ? TabActiveColor : TabInactiveColor;
                }

                if (_tabLabels.TryGetValue(pair.Key, out TextMeshProUGUI label) && label != null)
                {
                    label.text = MapSelectionViewState.GetFilterLabel(pair.Key, loc);
                }
            }
        }

        private void RefreshRows(IReadOnlyList<MapCatalogEntry> allMaps, MapCatalogEntry selected)
        {
            if (_listContent == null)
            {
                return;
            }

            for (int i = _listContent.childCount - 1; i >= 0; i--)
            {
                Destroy(_listContent.GetChild(i).gameObject);
            }

            IReadOnlyList<MapCatalogEntry> visible = _state.GetVisibleMaps(allMaps);
            if (_emptyLabel != null)
            {
                _emptyLabel.gameObject.SetActive(visible.Count == 0);
            }

            for (int i = 0; i < visible.Count; i++)
            {
                MapCatalogEntry entry = visible[i];
                bool isSelected = selected != null &&
                    string.Equals(entry.MapId, selected.MapId, StringComparison.OrdinalIgnoreCase);

                CreateMapRow(entry, isSelected);
            }
        }

        private void CreateMapRow(MapCatalogEntry entry, bool isSelected)
        {
            var rowGo = new GameObject("MapRow_" + entry.MapId);
            rowGo.transform.SetParent(_listContent, false);
            rowGo.AddComponent<RectTransform>();

            LayoutElement rowLayout = rowGo.AddComponent<LayoutElement>();
            rowLayout.preferredHeight = 122f;
            rowLayout.minHeight = 122f;

            Image rowBg = rowGo.AddComponent<Image>();
            rowBg.color = isSelected ? RowSelectedColor : RowNormalColor;

            Button rowButton = rowGo.AddComponent<Button>();
            rowButton.targetGraphic = rowBg;
            string mapId = entry.MapId;
            rowButton.onClick.AddListener(() => SelectMap(mapId));

            HorizontalLayoutGroup hLayout = rowGo.AddComponent<HorizontalLayoutGroup>();
            hLayout.padding = new RectOffset(18, 18, 14, 14);
            hLayout.spacing = 12f;
            hLayout.childAlignment = TextAnchor.MiddleLeft;
            hLayout.childControlWidth = true;
            hLayout.childControlHeight = true;
            hLayout.childForceExpandWidth = false;
            hLayout.childForceExpandHeight = true;

            RectTransform infoCol = CreateLayoutContainer("InfoColumn", rowGo.transform, 0f, false);
            LayoutElement infoLayout = infoCol.GetComponent<LayoutElement>();
            infoLayout.flexibleWidth = 1f;

            VerticalLayoutGroup vLayout = infoCol.gameObject.AddComponent<VerticalLayoutGroup>();
            vLayout.spacing = 4f;
            vLayout.childAlignment = TextAnchor.MiddleLeft;
            vLayout.childControlWidth = true;
            vLayout.childControlHeight = true;
            vLayout.childForceExpandWidth = true;
            vLayout.childForceExpandHeight = false;

            TextMeshProUGUI nameLabel = CreateTmp(
                "MapName",
                infoCol,
                entry.DisplayName,
                28f,
                TextAlignmentOptions.MidlineLeft,
                Color.white);
            LayoutElement nameLayout = nameLabel.gameObject.AddComponent<LayoutElement>();
            nameLayout.preferredHeight = 36f;

            ILocalizationService loc = _localization ?? InMemoryLocalizationService.DefaultPortuguese;
            Color badgeColor = entry.IsCompleted
                ? new Color(0.62f, 0.88f, 0.66f, 1f)
                : new Color(0.94f, 0.84f, 0.54f, 1f);
            TextMeshProUGUI badgeLabel = CreateTmp(
                "MapBadge",
                infoCol,
                MapSelectionViewState.FormatMapBadge(entry, loc),
                20f,
                TextAlignmentOptions.MidlineLeft,
                badgeColor);
            LayoutElement badgeLayout = badgeLabel.gameObject.AddComponent<LayoutElement>();
            badgeLayout.preferredHeight = 26f;

            TextMeshProUGUI metaLabel = CreateTmp(
                "MapMeta",
                infoCol,
                MapSelectionViewState.FormatMapMeta(entry, loc),
                20f,
                TextAlignmentOptions.MidlineLeft,
                new Color(0.80f, 0.77f, 0.72f, 1f));
            LayoutElement metaLayout = metaLabel.gameObject.AddComponent<LayoutElement>();
            metaLayout.preferredHeight = 26f;

            if (!entry.IsBuiltIn)
            {
                CreateActionButton(rowGo.transform, "EditButton", loc.Get(LocalizationKeys.MapEditButton), EditButtonColor, 110f, 22f, () => EditMapRequested?.Invoke(mapId));
                CreateActionButton(rowGo.transform, "DeleteButton", loc.Get(LocalizationKeys.MapDeleteButton), DeleteButtonColor, 110f, 22f, () => DeleteMapRequested?.Invoke(mapId));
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

        private static RectTransform CreatePanelContainer(string name, Transform parent, Color bgColor, float preferredHeight, bool flexibleHeight)
        {
            RectTransform rect = CreateLayoutContainer(name, parent, preferredHeight, flexibleHeight);
            Image image = rect.gameObject.AddComponent<Image>();
            image.color = bgColor;
            return rect;
        }

        private static Button CreateActionButton(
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
            go.AddComponent<RectTransform>();

            if (preferredWidth > 0f)
            {
                LayoutElement layout = go.AddComponent<LayoutElement>();
                layout.preferredWidth = preferredWidth;
                layout.minWidth = preferredWidth;
            }

            Image bg = go.AddComponent<Image>();
            bg.color = bgColor;

            Button button = go.AddComponent<Button>();
            button.targetGraphic = bg;
            button.onClick.AddListener(() => onClick?.Invoke());

            TextMeshProUGUI tmp = CreateTmp("Label", go.transform, label, fontSize, TextAlignmentOptions.Center, Color.white);
            StretchFull(tmp.rectTransform, 6f, 4f);
            return button;
        }

        private static TextMeshProUGUI CreateTmp(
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
            if (TMP_Settings.defaultFontAsset != null)
            {
                tmp.font = TMP_Settings.defaultFontAsset;
            }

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

