using System.Collections.Generic;
using ExplorersOfTomorrow.Application.Services;
using ExplorersOfTomorrow.Domain.Artifacts;
using ExplorersOfTomorrow.Presentation.Journal;
using ExplorersOfTomorrow.Tests.EditMode.Application;
using NUnit.Framework;

namespace ExplorersOfTomorrow.Tests.EditMode.Presentation
{
    [TestFixture]
    public sealed class JournalViewStateTests
    {
        private static JournalService CreateService()
        {
            var catalog = new FakeArtifactCatalog(new[]
            {
                new ArtifactDefinition("trex-femur", ArtifactType.Bone, "Femur", "Fast runner!", "trex"),
                new ArtifactDefinition("trex-skull", ArtifactType.Bone, "Skull", "Strong bite!", "trex"),
                new ArtifactDefinition("relic-gem", ArtifactType.Relic, "Gem", "Valuable gem.", string.Empty, 10, 50)
            });

            var profile = new PlayerProfileService(new FakeProgressRepository());
            profile.Load();
            return new JournalService(catalog, profile);
        }

        [Test]
        public void OpenCloseToggle_TrackVisibilityTransitions()
        {
            var state = new JournalViewState();

            Assert.IsFalse(state.IsOpen);
            Assert.IsFalse(state.Close());
            Assert.IsTrue(state.Open());
            Assert.IsFalse(state.Open());
            Assert.IsTrue(state.IsOpen);
            Assert.IsFalse(state.Toggle());
            Assert.IsFalse(state.IsOpen);
            Assert.IsTrue(state.Toggle());
            Assert.IsTrue(state.IsOpen);
        }

        [Test]
        public void TabsAndSelection_FilterEntriesAndFallbackCleanly()
        {
            JournalService service = CreateService();
            var state = new JournalViewState();

            IReadOnlyList<JournalCatalogEntry> all = state.GetVisibleEntries(service);
            Assert.AreEqual(3, all.Count);
            JournalCatalogEntry firstDefault = state.GetSelectedEntry(service);
            Assert.NotNull(firstDefault);
            Assert.AreEqual("trex-femur", firstDefault.Definition.Id);

            state.SelectArtifact("relic-gem");
            Assert.AreEqual("relic-gem", state.GetSelectedEntry(service).Definition.Id);

            state.SelectTab(JournalFilterTab.Bones);
            IReadOnlyList<JournalCatalogEntry> bones = state.GetVisibleEntries(service);
            Assert.AreEqual(2, bones.Count);
            Assert.AreEqual("trex-femur", state.GetSelectedEntry(service).Definition.Id);

            state.SelectTab(JournalFilterTab.Pottery);
            Assert.AreEqual(0, state.GetVisibleEntries(service).Count);
            Assert.IsNull(state.GetSelectedEntry(service));

            state.SelectTab(JournalFilterTab.Relics);
            IReadOnlyList<JournalCatalogEntry> relics = state.GetVisibleEntries(service);
            Assert.AreEqual(1, relics.Count);
            Assert.AreEqual("relic-gem", state.GetSelectedEntry(service).Definition.Id);
        }

        [Test]
        public void FormattingHelpers_HideUndiscoveredAndExposeDiscoveredCuriosities()
        {
            JournalService service = CreateService();

            IReadOnlyList<JournalCatalogEntry> initialEntries = service.GetAllEntries();
            JournalCatalogEntry locked = initialEntries[0];
            Assert.IsFalse(locked.IsDiscovered);
            Assert.AreEqual("???", JournalViewState.FormatEntryTitle(locked));
            Assert.AreEqual(
                "Escave locais de explora\u00e7\u00e3o para descobrir este artefato.",
                JournalViewState.FormatEntryDescription(locked));
            Assert.AreEqual("Ainda n\u00e3o descoberto", JournalViewState.FormatDiscoveryCount(locked));
            Assert.AreEqual("Di\u00e1rio (0/3)", JournalViewState.FormatTriggerLabel(service.GetOverallSummary()));
            Assert.AreEqual("Descobertos: 0/3 (0%)", JournalViewState.FormatOverallProgress(service.GetOverallSummary()));
            Assert.AreEqual(
                "Tiranossauro Rex: 0/2",
                JournalViewState.FormatSetProgress(service.GetSetProgress("trex"), "Tiranossauro Rex"));

            service.RecordAndSaveDiscovery("trex-femur");
            service.RecordAndSaveDiscovery("trex-femur");
            service.RecordAndSaveDiscovery("trex-skull");

            JournalCatalogEntry unlocked = service.GetAllEntries()[0];
            Assert.IsTrue(unlocked.IsDiscovered);
            Assert.AreEqual("Femur", JournalViewState.FormatEntryTitle(unlocked));
            Assert.AreEqual("Fast runner!", JournalViewState.FormatEntryDescription(unlocked));
            Assert.AreEqual("Encontrados: 2", JournalViewState.FormatDiscoveryCount(unlocked));
            Assert.AreEqual("Di\u00e1rio (2/3)", JournalViewState.FormatTriggerLabel(service.GetOverallSummary()));
            Assert.AreEqual("Descobertos: 2/3 (67%)", JournalViewState.FormatOverallProgress(service.GetOverallSummary()));
            Assert.AreEqual(
                "Tiranossauro Rex: 2/2 (Completo!)",
                JournalViewState.FormatSetProgress(service.GetSetProgress("trex"), "Tiranossauro Rex"));
        }
    }
}

