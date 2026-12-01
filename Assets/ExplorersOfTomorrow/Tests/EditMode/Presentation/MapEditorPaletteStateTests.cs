using System;
using System.Collections.Generic;
using ExplorersOfTomorrow.Domain.Artifacts;
using ExplorersOfTomorrow.Domain.Board;
using ExplorersOfTomorrow.Presentation.MapEditor;
using NUnit.Framework;

namespace ExplorersOfTomorrow.Tests.EditMode.Presentation
{
    [TestFixture]
    public sealed class MapEditorPaletteStateTests
    {
        [Test]
        public void InitialState_DefaultsToNormalTileAndRandomArtifact()
        {
            var palette = new MapEditorPaletteState();

            Assert.AreEqual(TileType.Normal, palette.SelectedTileType);
            Assert.IsFalse(palette.IsSpawnToolSelected);
            Assert.IsNull(palette.SelectedArtifact);
            Assert.AreEqual("Artifact: Random", palette.GetSelectedArtifactLabel());
        }

        [Test]
        public void SelectTools_TogglesSpawnAndRejectsTileTypeNone()
        {
            var palette = new MapEditorPaletteState();

            Assert.Throws<ArgumentException>(() => palette.SelectTileTool(TileType.None));

            palette.SelectSpawnTool();
            Assert.IsTrue(palette.IsSpawnToolSelected);

            palette.SelectTileTool(TileType.Prize);
            Assert.IsFalse(palette.IsSpawnToolSelected);
            Assert.AreEqual(TileType.Prize, palette.SelectedTileType);
        }

        [Test]
        public void CycleArtifact_StepsThroughCatalogAndWrapsBackToRandom()
        {
            var palette = new MapEditorPaletteState();
            var catalog = new List<ArtifactDefinition>
            {
                new ArtifactDefinition("bone-1", ArtifactType.Bone, "Femur", "Desc"),
                new ArtifactDefinition("gem-1", ArtifactType.Relic, "Gema", "Desc", minGemReward: 5, maxGemReward: 10)
            };

            palette.CycleArtifact(catalog);
            Assert.AreEqual("bone-1", palette.SelectedArtifact.Id);
            Assert.AreEqual("Artifact: Femur", palette.GetSelectedArtifactLabel());

            palette.CycleArtifact(catalog);
            Assert.AreEqual("gem-1", palette.SelectedArtifact.Id);

            palette.CycleArtifact(catalog);
            Assert.IsNull(palette.SelectedArtifact);
            Assert.AreEqual("Artifact: Random", palette.GetSelectedArtifactLabel());
        }
    }
}

