using System.Collections.Generic;
using ExplorersOfTomorrow.Application.Dtos;
using ExplorersOfTomorrow.Application.MapEditor;
using ExplorersOfTomorrow.Application.Services;
using ExplorersOfTomorrow.Domain.Artifacts;
using ExplorersOfTomorrow.Domain.Board;
using ExplorersOfTomorrow.Domain.Grid;
using NUnit.Framework;

namespace ExplorersOfTomorrow.Tests.EditMode.Application
{
    [TestFixture]
    public sealed class JournalAndEditorTests
    {
        [Test]
        public void PlayerProfileService_AndJournalService_PersistAndTrackSetCompletion()
        {
            var catalog = new FakeArtifactCatalog(new[]
            {
                new ArtifactDefinition("trex-femur", ArtifactType.Bone, "Femur", "Leg bone", "trex"),
                new ArtifactDefinition("trex-skull", ArtifactType.Bone, "Skull", "Head bone", "trex"),
                new ArtifactDefinition("gem-amber", ArtifactType.Relic, "Amber", "Resin", "gems", 5, 10)
            });

            var repo = new FakeProgressRepository();
            var profile = new PlayerProfileService(repo);
            profile.Load();
            profile.Player.Inventory.AddGems(40);
            profile.MarkMapCompleted("level-1");

            var journalService = new JournalService(catalog, profile);
            Assert.IsTrue(journalService.RecordAndSaveDiscovery("trex-femur"));

            JournalSetProgress partialSet = journalService.GetSetProgress("trex");
            Assert.AreEqual(1, partialSet.DiscoveredCount);
            Assert.AreEqual(2, partialSet.TotalCount);
            Assert.IsFalse(partialSet.IsComplete);

            Assert.IsTrue(journalService.RecordAndSaveDiscovery("trex-skull"));
            JournalSetProgress fullSet = journalService.GetSetProgress("trex");
            Assert.IsTrue(fullSet.IsComplete);
            Assert.AreEqual(2, journalService.GetEntriesByType(ArtifactType.Bone).Count);

            // Reload from repository snapshot and verify persistence.
            var reloadedProfile = new PlayerProfileService(repo);
            reloadedProfile.Load();
            Assert.AreEqual(40, reloadedProfile.Player.Inventory.GemsBalance);
            Assert.IsTrue(reloadedProfile.HasCompletedMap("level-1"));
            Assert.IsTrue(reloadedProfile.Player.Journal.HasDiscovered("trex-femur"));
            Assert.IsTrue(reloadedProfile.Player.Journal.HasDiscovered("trex-skull"));
        }

        [Test]
        public void JournalService_GetOverallSummary_AndGetAllSetProgress_TrackProgressAccurately()
        {
            var catalog = new FakeArtifactCatalog(new[]
            {
                new ArtifactDefinition("trex-femur", ArtifactType.Bone, "Femur", "Leg bone", "trex"),
                new ArtifactDefinition("trex-skull", ArtifactType.Bone, "Skull", "Head bone", "trex"),
                new ArtifactDefinition("relic-gem", ArtifactType.Relic, "Gem", "Shiny stone", string.Empty, 1, 5),
                new ArtifactDefinition("pot-bowl", ArtifactType.Pottery, "Bowl", "Clay bowl", "ceramic")
            });

            var profile = new PlayerProfileService(new FakeProgressRepository());
            profile.Load();
            var journalService = new JournalService(catalog, profile);

            JournalSummary initialSummary = journalService.GetOverallSummary();
            Assert.AreEqual(0, initialSummary.DiscoveredCount);
            Assert.AreEqual(4, initialSummary.TotalCount);
            Assert.AreEqual(0, initialSummary.CompletionPercent);
            Assert.IsFalse(initialSummary.IsComplete);

            IReadOnlyList<JournalSetProgress> setsBefore = journalService.GetAllSetProgress();
            Assert.AreEqual(2, setsBefore.Count);
            Assert.AreEqual("trex", setsBefore[0].SetId);
            Assert.AreEqual(0, setsBefore[0].DiscoveredCount);
            Assert.AreEqual(2, setsBefore[0].TotalCount);
            Assert.AreEqual("ceramic", setsBefore[1].SetId);

            journalService.RecordAndSaveDiscovery("trex-femur");
            journalService.RecordAndSaveDiscovery("relic-gem");

            JournalSummary midSummary = journalService.GetOverallSummary();
            Assert.AreEqual(2, midSummary.DiscoveredCount);
            Assert.AreEqual(4, midSummary.TotalCount);
            Assert.AreEqual(50, midSummary.CompletionPercent);
            Assert.IsFalse(midSummary.IsComplete);

            journalService.RecordAndSaveDiscovery("trex-skull");
            journalService.RecordAndSaveDiscovery("pot-bowl");

            JournalSummary fullSummary = journalService.GetOverallSummary();
            Assert.AreEqual(4, fullSummary.DiscoveredCount);
            Assert.AreEqual(100, fullSummary.CompletionPercent);
            Assert.IsTrue(fullSummary.IsComplete);

            IReadOnlyList<JournalSetProgress> setsAfter = journalService.GetAllSetProgress();
            Assert.IsTrue(setsAfter[0].IsComplete);
            Assert.IsTrue(setsAfter[1].IsComplete);
        }

        [Test]
        public void MapEditorSession_SupportsUndoRedoNoOpSuppressionAndRoundTrip()
        {
            var catalog = new FakeArtifactCatalog(new[]
            {
                new ArtifactDefinition("trex-femur", ArtifactType.Bone, "Femur", "Leg bone", "trex")
            });

            var editor = new MapEditorSession();
            Assert.IsFalse(editor.LoadMap(null, catalog));

            editor.NewBlankMap(3, 3, "custom-1", "My Dig Site");
            var target = new GridCoord(2, 2);

            Assert.IsTrue(editor.PaintTile(target, TileType.Prize, digLayers: 2, explicitArtifact: catalog.GetAll()[0]));
            // Painting identical values is a no-op and does not pollute undo history.
            Assert.IsFalse(editor.PaintTile(target, TileType.Prize, digLayers: 2, explicitArtifact: catalog.GetAll()[0]));
            Assert.IsTrue(editor.CanUndo);
            Assert.AreEqual(TileType.Prize, editor.Grid.GetTile(target).Type);
            Assert.AreEqual("trex-femur", editor.Grid.GetTile(target).BuriedArtifact.Id);

            Assert.IsTrue(editor.Undo());
            Assert.AreEqual(TileType.Normal, editor.Grid.GetTile(target).Type);
            Assert.IsFalse(editor.Grid.GetTile(target).HasBuriedArtifact);
            Assert.IsTrue(editor.CanRedo);

            Assert.IsTrue(editor.Redo());
            Assert.AreEqual(TileType.Prize, editor.Grid.GetTile(target).Type);
            Assert.AreEqual(2, editor.Grid.GetTile(target).RemainingDigLayers);

            editor.SetExplicitSpawn(new GridCoord(0, 0));
            Assert.IsTrue(editor.Validate().IsValid);

            MapDataDto exported = editor.ExportDto();
            var reloadedEditor = new MapEditorSession();
            Assert.IsTrue(reloadedEditor.LoadMap(exported, catalog));
            Assert.AreEqual("custom-1", reloadedEditor.MapId);
            Assert.AreEqual("My Dig Site", reloadedEditor.DisplayName);
            Assert.AreEqual(new GridCoord(0, 0), reloadedEditor.ExplicitSpawn);
            Assert.AreEqual("trex-femur", reloadedEditor.Grid.GetTile(target).BuriedArtifact.Id);
        }
    }
}

