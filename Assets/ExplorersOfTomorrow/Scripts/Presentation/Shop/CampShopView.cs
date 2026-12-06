using System;
using System.Collections.Generic;
using ExplorersOfTomorrow.Application.Localization;
using ExplorersOfTomorrow.Application.Ports;
using ExplorersOfTomorrow.Application.Services;
using ExplorersOfTomorrow.Domain.Player;
using ExplorersOfTomorrow.Presentation.Common;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ExplorersOfTomorrow.Presentation.Shop
{
    /// <summary>
    /// Responsive uGUI Gem Camp Shop modal allowing players to purchase tool upgrades.
    /// </summary>
    public sealed class CampShopView : MonoBehaviour
    {
        private static readonly Color TriggerBgColor = new Color(0.22f, 0.34f, 0.25f, 0.94f);
        private static readonly Color BackdropColor = new Color(0.04f, 0.05f, 0.07f, 0.78f);
        private static readonly Color CardBgColor = new Color(0.14f, 0.12f, 0.10f, 0.98f);
        private static readonly Color RowBgColor = new Color(0.20f, 0.17f, 0.14f, 1f);
        private static readonly Color BuyEnabledColor = new Color(0.22f, 0.58f, 0.36f, 1f);
        private static readonly Color BuyDisabledColor = new Color(0.28f, 0.26f, 0.24f, 1f);
        private static readonly Color PipFilledColor = new Color(0.92f, 0.74f, 0.22f, 1f);
        private static readonly Color PipEmptyColor = new Color(0.11f, 0.10f, 0.09f, 1f);
        private static readonly Color DangerColor = new Color(0.66f, 0.22f, 0.22f, 1f);

        private readonly CampShopViewState _state = new CampShopViewState();

        private CampShopService _shopService;
        private PlayerProfileService _profileService;
        private ILocalizationService _localization;
        private IAudioService _audio;
        private Func<bool> _canOpenCheck;
        private UiThemeSO _theme;
        private bool _isBuilt;

        private GameObject _canvasRoot;
        private TextMeshProUGUI _triggerLabel;
        private GameObject _modalRoot;
        private TextMeshProUGUI _titleLabel;
        private TextMeshProUGUI _balanceLabel;
        private RectTransform _itemsContainer;
        private TextMeshProUGUI _statusLabel;

        public bool IsOpen => _state.IsOpen;
        public event Action<bool> OpenStateChanged;
        public event Action<PurchaseUpgradeOutcome> UpgradePurchased;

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

            if (UnityEngine.Input.GetKeyDown(KeyCode.B))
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
            CampShopService shopService,
            PlayerProfileService profileService,
            Func<bool> canOpenCheck = null,
            ILocalizationService localization = null,
            IAudioService audio = null,
            UiThemeSO uiTheme = null)
        {
            if (_localization != null)
            {
                _localization.LanguageChanged -= HandleLanguageChanged;
            }

            _shopService = shopService;
            _profileService = profileService;
            _canOpenCheck = canOpenCheck;
            _localization = localization ?? InMemoryLocalizationService.DefaultPortuguese;
            _audio = audio;
            _theme = UiThemeRegistry.Resolve(uiTheme);

            _localization.LanguageChanged += HandleLanguageChanged;

            if (!_isBuilt)
            {
                BuildUi();
            }

            Refresh();
        }

        private void HandleLanguageChanged(LanguageCode _)
        {
            _state.ClearStatus();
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
                _state.ClearStatus();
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
            int balance = _profileService != null && _profileService.Player != null
                ? _profileService.Player.Inventory.GemsBalance
                : 0;

            if (_triggerLabel != null)
            {
                _triggerLabel.text = CampShopViewState.FormatTriggerLabel(balance, loc);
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
                _titleLabel.text = loc.Get(LocalizationKeys.ShopTitle);
            }

            if (_balanceLabel != null)
            {
                _balanceLabel.text = CampShopViewState.FormatBalanceLabel(balance, loc);
            }

            if (_statusLabel != null)
            {
                _statusLabel.text = _state.StatusMessage;
                _statusLabel.color = _state.IsStatusError
                    ? new Color(1f, 0.60f, 0.56f, 1f)
                    : new Color(0.68f, 0.96f, 0.72f, 1f);
            }

            RefreshItems();
        }

        private void HandlePurchaseClick(UpgradeType type)
        {
            if (_shopService == null)
            {
                return;
            }

            ILocalizationService loc = _localization ?? InMemoryLocalizationService.DefaultPortuguese;
            PurchaseUpgradeOutcome outcome = _shopService.TryPurchase(type);
            if (outcome.Succeeded)
            {
                _audio?.PlaySfx(AudioCueIds.UpgradePurchase);
                _state.SetStatus(
                    loc.Format(LocalizationKeys.ShopPurchaseSuccessFormat, outcome.NewLevel, outcome.GemsSpent),
                    isError: false);
                Refresh();
                UpgradePurchased?.Invoke(outcome);
            }
            else
            {
                _audio?.PlaySfx(AudioCueIds.Error);
                _state.SetStatus(outcome.FailureReason, isError: true);
                Refresh();
            }
        }

        private void BuildUi()
        {
            _isBuilt = true;

            _canvasRoot = new GameObject("CampShopCanvas");
            Canvas canvas = _canvasRoot.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 65;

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
            var go = new GameObject("ShopTriggerButton");
            go.transform.SetParent(parent, false);

            RectTransform rect = go.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 1f);
            rect.anchoredPosition = new Vector2(28f, -28f);
            rect.sizeDelta = new Vector2(220f, 64f);

            Image bg = go.AddComponent<Image>();
            UiStyleHelper.ApplySpriteOrFallback(
                bg,
                _theme != null ? _theme.ButtonNeutralTintableSprite : null,
                _theme != null ? _theme.PositiveTint : Color.white,
                TriggerBgColor);

            Button button = go.AddComponent<Button>();
            button.targetGraphic = bg;
            UiStyleHelper.ConfigureButtonTransitions(button);
            button.onClick.AddListener(() =>
            {
                _audio?.PlaySfx(AudioCueIds.UiClick);
                Toggle();
            });

            _triggerLabel = CreateTmp("Label", go.transform, "Loja (0)", 26f, TextAlignmentOptions.Center, Color.white);
            StretchFull(_triggerLabel.rectTransform, 10f, 6f);
        }

        private void BuildModal(Transform parent)
        {
            _modalRoot = new GameObject("ShopModalRoot");
            _modalRoot.transform.SetParent(parent, false);
            RectTransform modalRect = _modalRoot.AddComponent<RectTransform>();
            StretchFull(modalRect, 0f, 0f);

            Image backdropImg = _modalRoot.AddComponent<Image>();
            backdropImg.color = _theme != null ? _theme.BackdropColor : BackdropColor;
            Button backdropBtn = _modalRoot.AddComponent<Button>();
            backdropBtn.targetGraphic = backdropImg;
            backdropBtn.transition = Selectable.Transition.None;
            backdropBtn.onClick.AddListener(Close);

            var cardGo = new GameObject("ShopCard");
            cardGo.transform.SetParent(_modalRoot.transform, false);
            RectTransform cardRect = cardGo.AddComponent<RectTransform>();
            cardRect.anchorMin = new Vector2(0.06f, 0.14f);
            cardRect.anchorMax = new Vector2(0.94f, 0.88f);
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

            RectTransform itemsPanel = CreateLayoutContainer("ItemsContainer", cardGo.transform, 0f, true);
            VerticalLayoutGroup itemsLayout = itemsPanel.gameObject.AddComponent<VerticalLayoutGroup>();
            itemsLayout.spacing = 16f;
            itemsLayout.childControlWidth = true;
            itemsLayout.childControlHeight = true;
            itemsLayout.childForceExpandWidth = true;
            itemsLayout.childForceExpandHeight = false;
            _itemsContainer = itemsPanel;

            RectTransform statusBar = CreateLayoutContainer("StatusBar", cardGo.transform, 48f, false);
            _statusLabel = CreateTmp("StatusLabel", statusBar, string.Empty, 22f, TextAlignmentOptions.Center, Color.white);
            StretchFull(_statusLabel.rectTransform, 8f, 4f);

            _modalRoot.SetActive(false);
        }

        private void BuildHeaderRow(Transform parent)
        {
            RectTransform row = CreateLayoutContainer("HeaderRow", parent, 70f, false);
            HorizontalLayoutGroup layout = row.gameObject.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = 14f;
            layout.childAlignment = TextAnchor.MiddleLeft;
            layout.childControlWidth = false;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = true;

            Color titleColor = _theme != null ? _theme.TextOnDark : Color.white;
            Color balColor = _theme != null ? _theme.AccentGoldOnDark : new Color(0.95f, 0.85f, 0.45f, 1f);
            _titleLabel = CreateTmp("Title", row, "Loja do Acampamento", 34f, TextAlignmentOptions.MidlineLeft, titleColor);
            LayoutElement titleLayout = _titleLabel.gameObject.AddComponent<LayoutElement>();
            titleLayout.flexibleWidth = 1f;

            _balanceLabel = CreateTmp(
                "BalanceLabel",
                row,
                "Gemas: 0",
                26f,
                TextAlignmentOptions.MidlineRight,
                balColor);
            LayoutElement balLayout = _balanceLabel.gameObject.AddComponent<LayoutElement>();
            balLayout.preferredWidth = 190f;

            UiStyleHelper.CreateCloseButton(row, _theme, DangerColor, 64f, 28f, () =>
            {
                _audio?.PlaySfx(AudioCueIds.UiClick);
                Close();
            });
        }

        private void RefreshItems()
        {
            if (_itemsContainer == null)
            {
                return;
            }

            for (int i = _itemsContainer.childCount - 1; i >= 0; i--)
            {
                Destroy(_itemsContainer.GetChild(i).gameObject);
            }

            if (_shopService == null)
            {
                return;
            }

            IReadOnlyList<UpgradeItemViewModel> items = _shopService.GetCatalog();
            for (int i = 0; i < items.Count; i++)
            {
                CreateUpgradeRow(items[i]);
            }
        }

        private void CreateUpgradeRow(UpgradeItemViewModel item)
        {
            var rowGo = new GameObject("UpgradeRow_" + item.Definition.Type);
            rowGo.transform.SetParent(_itemsContainer, false);
            rowGo.AddComponent<RectTransform>();

            LayoutElement rowLayout = rowGo.AddComponent<LayoutElement>();
            rowLayout.preferredHeight = 176f;
            rowLayout.minHeight = 176f;

            Image rowBg = rowGo.AddComponent<Image>();
            UiStyleHelper.ApplySpriteOrFallback(
                rowBg,
                _theme != null ? _theme.CardNormalSprite : null,
                Color.white,
                RowBgColor);

            HorizontalLayoutGroup hLayout = rowGo.AddComponent<HorizontalLayoutGroup>();
            hLayout.padding = new RectOffset(20, 20, 16, 16);
            hLayout.spacing = 16f;
            hLayout.childAlignment = TextAnchor.MiddleLeft;
            hLayout.childControlWidth = true;
            hLayout.childControlHeight = true;
            hLayout.childForceExpandWidth = false;
            hLayout.childForceExpandHeight = true;

            RectTransform infoCol = CreateLayoutContainer("InfoColumn", rowGo.transform, 0f, false);
            infoCol.GetComponent<LayoutElement>().flexibleWidth = 1f;

            VerticalLayoutGroup vLayout = infoCol.gameObject.AddComponent<VerticalLayoutGroup>();
            vLayout.spacing = 6f;
            vLayout.childAlignment = TextAnchor.MiddleLeft;
            vLayout.childControlWidth = true;
            vLayout.childControlHeight = true;
            vLayout.childForceExpandWidth = true;
            vLayout.childForceExpandHeight = false;

            RectTransform topLine = CreateLayoutContainer("TopLine", infoCol, 36f, false);
            HorizontalLayoutGroup topLayout = topLine.gameObject.AddComponent<HorizontalLayoutGroup>();
            topLayout.spacing = 12f;
            topLayout.childAlignment = TextAnchor.MiddleLeft;
            topLayout.childControlWidth = false;
            topLayout.childControlHeight = true;
            topLayout.childForceExpandWidth = false;
            topLayout.childForceExpandHeight = true;

            ILocalizationService loc = _localization ?? InMemoryLocalizationService.DefaultPortuguese;
            Color nameColor = _theme != null ? _theme.TextOnLight : Color.white;
            Color levelColor = _theme != null ? _theme.AccentAmberOnLight : new Color(0.94f, 0.84f, 0.54f, 1f);
            Color descColor = _theme != null ? _theme.MutedTextOnLight : new Color(0.80f, 0.77f, 0.72f, 1f);
            Color effectColor = _theme != null ? _theme.AccentGreenOnLight : new Color(0.62f, 0.88f, 0.66f, 1f);

            TextMeshProUGUI nameTmp = CreateTmp("Name", topLine, item.Definition.Name, 28f, TextAlignmentOptions.MidlineLeft, nameColor);
            nameTmp.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            TextMeshProUGUI levelTmp = CreateTmp(
                "Level",
                topLine,
                CampShopViewState.FormatLevelLabel(item, loc),
                22f,
                TextAlignmentOptions.MidlineRight,
                levelColor);
            levelTmp.gameObject.AddComponent<LayoutElement>().preferredWidth = 110f;

            TextMeshProUGUI descTmp = CreateTmp(
                "Description",
                infoCol,
                item.Definition.Description,
                20f,
                TextAlignmentOptions.MidlineLeft,
                descColor);
            descTmp.gameObject.AddComponent<LayoutElement>().preferredHeight = 28f;

            TextMeshProUGUI effectTmp = CreateTmp(
                "Effect",
                infoCol,
                CampShopViewState.FormatEffectTransition(item),
                22f,
                TextAlignmentOptions.MidlineLeft,
                effectColor);
            effectTmp.gameObject.AddComponent<LayoutElement>().preferredHeight = 30f;

            BuildLevelPips(infoCol, item.CurrentLevel, item.MaxLevel);

            UpgradeType upgradeType = item.Definition.Type;
            Color buyFallback = item.CanAfford ? BuyEnabledColor : BuyDisabledColor;
            Color buyTint = _theme != null ? (item.CanAfford ? _theme.PositiveTint : _theme.DisabledTint) : buyFallback;
            Button buyButton = CreateActionButton(
                rowGo.transform,
                "BuyButton",
                CampShopViewState.FormatBuyButtonLabel(item, loc),
                _theme != null ? _theme.ButtonNeutralTintableSprite : null,
                buyTint,
                buyFallback,
                190f,
                22f,
                () => HandlePurchaseClick(upgradeType));
            buyButton.interactable = item.CanAfford;
        }

        private void BuildLevelPips(Transform parent, int currentLevel, int maxLevel)
        {
            RectTransform pipsRow = CreateLayoutContainer("LevelPips", parent, 18f, false);
            HorizontalLayoutGroup layout = pipsRow.gameObject.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = 8f;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = true;

            for (int i = 0; i < maxLevel; i++)
            {
                bool filled = i < currentLevel;
                var pipGo = new GameObject("Pip_" + i);
                pipGo.transform.SetParent(pipsRow, false);
                pipGo.AddComponent<RectTransform>();
                Image pipImg = pipGo.AddComponent<Image>();
                Sprite pipSprite = _theme != null
                    ? (filled ? _theme.PipFilledSprite : _theme.PipEmptySprite)
                    : null;
                Color pipTint = filled ? PipFilledColor : Color.white;
                Color pipFallback = filled ? PipFilledColor : PipEmptyColor;
                UiStyleHelper.ApplySpriteOrFallback(pipImg, pipSprite, pipTint, pipFallback);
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

            if (preferredWidth > 0f)
            {
                LayoutElement layout = go.AddComponent<LayoutElement>();
                layout.preferredWidth = preferredWidth;
                layout.minWidth = preferredWidth;
            }

            Image bg = go.AddComponent<Image>();
            UiStyleHelper.ApplySpriteOrFallback(bg, sprite, spriteTint, fallbackColor);

            Button button = go.AddComponent<Button>();
            button.targetGraphic = bg;
            UiStyleHelper.ConfigureButtonTransitions(button);
            button.onClick.AddListener(() => onClick?.Invoke());

            TextMeshProUGUI tmp = CreateTmp("Label", go.transform, label, fontSize, TextAlignmentOptions.Center, Color.white);
            StretchFull(tmp.rectTransform, 8f, 4f);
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

