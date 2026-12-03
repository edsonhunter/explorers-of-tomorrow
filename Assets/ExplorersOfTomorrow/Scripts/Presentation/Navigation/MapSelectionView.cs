using DG.Tweening;
using ExplorersOfTomorrow.Application.Ports;
using ExplorersOfTomorrow.Infrastructure.Bootstrap;
using ExplorersOfTomorrow.Infrastructure.Catalog;
using ExplorersOfTomorrow.Infrastructure.Persistence;
using ExplorersOfTomorrow.Presentation.Journal;
using ExplorersOfTomorrow.Presentation.Shop;
using UnityEngine;
using UnityEngine.UI;

namespace ExplorersOfTomorrow.Presentation.Navigation
{
    /// <summary>
    /// Controls the Map Selection screen intro sequence, multi-map list UI, and transitions to gameplay or the map editor.
    /// </summary>
    public class MapSelectionView : MonoBehaviour
    {
        [SerializeField] private RectTransform buttonRect = null;
        [SerializeField] private Image fade = null;
        [SerializeField] private Button button = null;
        [SerializeField] private Button _createMapButton = null;
        [SerializeField] private ArtifactCatalogSO _artifactCatalog = null;
        [SerializeField] private CampaignMapCatalogSO _campaignMaps = null;

        private bool _isTransitioning;
        private GameCompositionRoot _root;
        private FieldJournalView _journalView;
        private MapListPanelView _mapListView;
        private CampShopView _campShopView;

        private void Start()
        {
            _root = GameCompositionRoot.Initialize(_artifactCatalog, _campaignMaps);

            _journalView = GetComponent<FieldJournalView>();
            if (_journalView == null)
            {
                _journalView = gameObject.AddComponent<FieldJournalView>();
            }

            _campShopView = GetComponent<CampShopView>();
            if (_campShopView == null)
            {
                _campShopView = gameObject.AddComponent<CampShopView>();
            }

            _journalView.Initialize(
                _root.Journal,
                _root.ArtifactVisuals,
                null,
                FieldJournalView.JournalTriggerPlacement.TopRight,
                () => !_isTransitioning && (_campShopView == null || !_campShopView.IsOpen));

            _campShopView.Initialize(
                _root.CampShop,
                _root.PlayerProfile,
                () => !_isTransitioning && (_journalView == null || !_journalView.IsOpen));

            _mapListView = GetComponent<MapListPanelView>();
            if (_mapListView == null)
            {
                _mapListView = gameObject.AddComponent<MapListPanelView>();
            }

            _mapListView.SelectedMapChanged += HandleSelectedMapChanged;
            _mapListView.EditMapRequested += HandleEditMapRequested;
            _mapListView.DeleteMapRequested += HandleDeleteMapRequested;
            _mapListView.Initialize(_root.MapSelection, _root.SelectedMapId);
            _root.SelectedMapId = _mapListView.SelectedMapId;

            if (button != null)
            {
                button.onClick.RemoveAllListeners();
                button.onClick.AddListener(PlaySelectedMap);
            }

            if (_createMapButton != null)
            {
                _createMapButton.onClick.RemoveAllListeners();
                _createMapButton.onClick.AddListener(OpenMapEditor);
            }

            RefreshPlayButtonInteractable();

            if (fade != null)
            {
                fade.gameObject.SetActive(true);
            }

            if (buttonRect != null)
            {
                buttonRect.anchoredPosition = 50f * Vector2.down;
            }

            Sequence seq = DOTween.Sequence().SetLink(gameObject);
            if (fade != null)
            {
                seq.Append(fade.DOFade(0f, 1f));
            }

            if (buttonRect != null)
            {
                seq.Join(buttonRect.DOAnchorPosY(60f, 1f).SetEase(Ease.OutBack));
            }

            if (_createMapButton != null && _createMapButton.image != null)
            {
                seq.Join(_createMapButton.image.DOFade(1f, 1f));
            }

            seq.OnComplete(() =>
            {
                if (fade != null)
                {
                    fade.gameObject.SetActive(false);
                }
            });
        }

        private void OnDestroy()
        {
            if (_mapListView != null)
            {
                _mapListView.SelectedMapChanged -= HandleSelectedMapChanged;
                _mapListView.EditMapRequested -= HandleEditMapRequested;
                _mapListView.DeleteMapRequested -= HandleDeleteMapRequested;
            }

            if (button != null)
            {
                button.onClick.RemoveListener(PlaySelectedMap);
            }

            if (_createMapButton != null)
            {
                _createMapButton.onClick.RemoveListener(OpenMapEditor);
            }
        }

        private void HandleSelectedMapChanged(string mapId)
        {
            if (_root != null)
            {
                _root.SelectedMapId = mapId;
            }

            RefreshPlayButtonInteractable();
        }

        private void HandleEditMapRequested(string mapId)
        {
            if (_isTransitioning || string.IsNullOrWhiteSpace(mapId) || _root == null)
            {
                return;
            }

            _root.SelectedMapId = mapId;
            _root.LoadSelectedMapInEditorOnOpen = true;
            TransitionToScene(SceneId.CreateMap);
        }

        private void HandleDeleteMapRequested(string mapId)
        {
            if (_isTransitioning || _root == null)
            {
                return;
            }

            if (_root.MapSelection.DeleteCustomMap(mapId) && _mapListView != null)
            {
                _mapListView.Refresh();
                _root.SelectedMapId = _mapListView.SelectedMapId;
                RefreshPlayButtonInteractable();
            }
        }

        private void PlaySelectedMap()
        {
            if (_root != null && _mapListView != null)
            {
                _root.SelectedMapId = _mapListView.SelectedMapId;
            }

            if (_root == null || string.IsNullOrWhiteSpace(_root.SelectedMapId))
            {
                return;
            }

            TransitionToScene(SceneId.GamePlay);
        }

        private void OpenMapEditor()
        {
            if (_root != null)
            {
                _root.LoadSelectedMapInEditorOnOpen = false;
            }

            TransitionToScene(SceneId.CreateMap);
        }

        private void RefreshPlayButtonInteractable()
        {
            if (button == null)
            {
                return;
            }

            bool hasSelection = _mapListView != null && !string.IsNullOrWhiteSpace(_mapListView.SelectedMapId);
            button.interactable = !_isTransitioning && hasSelection;
        }

        private void TransitionToScene(SceneId targetScene)
        {
            if (_isTransitioning)
            {
                return;
            }

            _isTransitioning = true;
            if (_journalView != null)
            {
                _journalView.Close();
            }

            if (_campShopView != null)
            {
                _campShopView.Close();
            }

            if (_mapListView != null)
            {
                _mapListView.SetInteractable(false);
            }

            if (button != null)
            {
                button.interactable = false;
            }

            if (_createMapButton != null)
            {
                _createMapButton.interactable = false;
            }

            if (fade == null)
            {
                GameCompositionRoot.Instance.SceneLoader.LoadScene(targetScene);
                return;
            }

            fade.gameObject.SetActive(true);
            fade.DOFade(1f, 1f)
                .SetLink(gameObject)
                .OnComplete(() => GameCompositionRoot.Instance.SceneLoader.LoadScene(targetScene));
        }
    }
}
