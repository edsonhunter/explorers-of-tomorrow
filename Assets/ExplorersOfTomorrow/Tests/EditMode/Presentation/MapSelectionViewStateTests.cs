using System.Collections.Generic;
using ExplorersOfTomorrow.Application.Dtos;
using ExplorersOfTomorrow.Application.Services;
using ExplorersOfTomorrow.Presentation.Navigation;
using ExplorersOfTomorrow.Tests.EditMode.Application;
using NUnit.Framework;

namespace ExplorersOfTomorrow.Tests.EditMode.Presentation
{
    [TestFixture]
    public sealed class MapSelectionViewStateTests
    {
        private static MapCatalogEntry CreateEntry(
            string id,
            string displayName,
            int width,
            int height,
            int prizes,
            bool isBuiltIn,
            bool isCompleted)
        {
            return new MapCatalogEntry(
                new MapSummaryDto(id, displayName, width, height, prizes, isBuiltIn),
                isCompleted);
        }

        [Test]
        public void FiltersAndReconciliation_PreserveOrFallbackCleanly()
        {
            var maps = new List<MapCatalogEntry>
            {
                CreateEntry("site_01_camp", "Acampamento Base", 8, 8, 3, true, true),
                CreateEntry("site_02_canyon", "C\u00e2nion dos F\u00f3sseis", 10, 10, 4, true, false),
                CreateEntry("custom_dig", "Meu S\u00edtio", 12, 12, 1, false, false)
            };

            var state = new MapSelectionViewState();
            Assert.AreEqual(MapListFilter.All, state.ActiveFilter);
            Assert.AreEqual(3, state.GetVisibleMaps(maps).Count);

            MapCatalogEntry initial = state.ReconcileSelection(maps);
            Assert.AreEqual("site_01_camp", initial.MapId);

            state.SelectMap("custom_dig");
            state.SelectFilter(MapListFilter.Custom);
            IReadOnlyList<MapCatalogEntry> customOnly = state.GetVisibleMaps(maps);
            Assert.AreEqual(1, customOnly.Count);
            Assert.AreEqual("custom_dig", state.ReconcileSelection(maps).MapId);

            state.SelectFilter(MapListFilter.Campaign);
            IReadOnlyList<MapCatalogEntry> campaignOnly = state.GetVisibleMaps(maps);
            Assert.AreEqual(2, campaignOnly.Count);
            Assert.AreEqual("site_01_camp", state.ReconcileSelection(maps).MapId);

            // Simulate empty custom list after deletion.
            state.SelectFilter(MapListFilter.Custom);
            MapCatalogEntry emptySelection = state.ReconcileSelection(new[] { maps[0], maps[1] });
            Assert.IsNull(emptySelection);
            Assert.AreEqual(string.Empty, state.SelectedMapId);
        }

        [Test]
        public void ReconcileSelection_WithService_ResolvesFirstIncompleteCampaignOnAllFilter()
        {
            var repo = new InMemoryMapRepository(new[]
            {
                new MapDataDto { MapId = "site_01_camp", DisplayName = "Base", Width = 8, Height = 8 },
                new MapDataDto { MapId = "site_02_canyon", DisplayName = "Canyon", Width = 10, Height = 10 }
            });
            var profile = new PlayerProfileService(new FakeProgressRepository());
            profile.Load();
            profile.MarkMapCompleted("site_01_camp");

            var service = new MapSelectionService(repo, profile);
            IReadOnlyList<MapCatalogEntry> allMaps = service.GetAvailableMaps();

            var state = new MapSelectionViewState();
            MapCatalogEntry selected = state.ReconcileSelection(allMaps, service);

            Assert.NotNull(selected);
            Assert.AreEqual("site_02_canyon", selected.MapId);
        }

        [Test]
        public void FormattingHelpers_ProduceExpectedStrings()
        {
            var maps = new List<MapCatalogEntry>
            {
                CreateEntry("site_01_camp", "Acampamento Base", 8, 8, 3, true, true),
                CreateEntry("site_02_canyon", "C\u00e2nion", 10, 10, 1, true, false),
                CreateEntry("custom_dig", "Meu S\u00edtio", 16, 16, 2, false, false)
            };

            Assert.AreEqual("Todos", MapSelectionViewState.GetFilterLabel(MapListFilter.All));
            Assert.AreEqual("Campanha", MapSelectionViewState.GetFilterLabel(MapListFilter.Campaign));
            Assert.AreEqual("Meus Mapas", MapSelectionViewState.GetFilterLabel(MapListFilter.Custom));
            Assert.AreEqual("Campanha: 1/2", MapSelectionViewState.FormatCampaignProgress(maps));
            Assert.AreEqual("8x8 \u2022 3 tesouros", MapSelectionViewState.FormatMapMeta(maps[0]));
            Assert.AreEqual("10x10 \u2022 1 tesouro", MapSelectionViewState.FormatMapMeta(maps[1]));
            Assert.AreEqual("Campanha \u2022 Conclu\u00eddo", MapSelectionViewState.FormatMapBadge(maps[0]));
            Assert.AreEqual("Custom", MapSelectionViewState.FormatMapBadge(maps[2]));
            Assert.AreEqual("Selecionado: Acampamento Base", MapSelectionViewState.FormatSelectedFooter(maps[0]));
            Assert.AreEqual("Nenhum mapa dispon\u00edvel", MapSelectionViewState.FormatSelectedFooter(null));
        }
    }
}

