using System;
using System.IO;
using ExplorersOfTomorrow.Application.Dtos;
using ExplorersOfTomorrow.Application.Ports;
using ExplorersOfTomorrow.Application.Services;
using ExplorersOfTomorrow.Domain.Artifacts;
using ExplorersOfTomorrow.Domain.Board;
using ExplorersOfTomorrow.Domain.Grid;
using ExplorersOfTomorrow.Infrastructure.Audio;
using ExplorersOfTomorrow.Infrastructure.Bootstrap;
using ExplorersOfTomorrow.Infrastructure.Catalog;
using ExplorersOfTomorrow.Infrastructure.Navigation;
using ExplorersOfTomorrow.Infrastructure.Persistence;
using NUnit.Framework;

namespace ExplorersOfTomorrow.Tests.EditMode.Infrastructure
{
    [TestFixture]
    public sealed class CatalogAndBootstrapTests
    {
        private string _tempDir;

        [SetUp]
        public void SetUp()
        {
            _tempDir = Path.Combine(Path.GetTempPath(), "EoT_BootTests_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_tempDir);
            GameCompositionRoot.ResetForTests();
        }

        [TearDown]
        public void TearDown()
        {
            GameCompositionRoot.ResetForTests();
            if (!string.IsNullOrEmpty(_tempDir) && Directory.Exists(_tempDir))
            {
                Directory.Delete(_tempDir, recursive: true);
            }
        }

        [Test]
        public void DefaultArtifactCatalog_ProvidesFiveUniqueEntriesAndValidSet()
        {
            var catalog = new DefaultArtifactCatalog();

            Assert.AreEqual(5, catalog.GetAll().Count);
            Assert.AreEqual(4, catalog.GetBySet("trex").Count);
            Assert.IsTrue(catalog.TryGetById("trex-skull", out ArtifactDefinition skull));
            Assert.AreEqual(ArtifactType.Bone, skull.Type);
            Assert.IsTrue(catalog.TryGetById("relic-gem", out ArtifactDefinition gem));
            Assert.GreaterOrEqual(gem.MinGemReward, 1);
            Assert.IsFalse(catalog.TryGetById("non-existent", out _));
            Assert.IsTrue(catalog.TryGetSetDisplayName("trex", out string trexName));
            Assert.AreEqual("Tiranossauro Rex", trexName);
            Assert.IsFalse(catalog.TryGetSetDisplayName("unknown-set", out _));
            Assert.IsFalse(catalog.TryGetSetCompletedSprite("trex", out _));
        }

        [Test]
        public void UnitySceneLoader_MapsAllSceneIdsAndRejectsUnknown()
        {
            Assert.AreEqual("Loader", UnitySceneLoader.GetSceneName(SceneId.Loader));
            Assert.AreEqual("Home", UnitySceneLoader.GetSceneName(SceneId.Home));
            Assert.AreEqual("MapSelection", UnitySceneLoader.GetSceneName(SceneId.MapSelection));
            Assert.AreEqual("GamePlay", UnitySceneLoader.GetSceneName(SceneId.GamePlay));
            Assert.AreEqual("CreateMap", UnitySceneLoader.GetSceneName(SceneId.CreateMap));
            Assert.Throws<ArgumentOutOfRangeException>(() => UnitySceneLoader.GetSceneName((SceneId)999));
        }

        [Test]
        public void GameCompositionRoot_EndToEndEditSavePlayDigPersistsAcrossSessions()
        {
            var serializer = new ReflectionTestJsonSerializer();
            string mapsDir = Path.Combine(_tempDir, "Maps");
            string progressPath = Path.Combine(_tempDir, "player_progress.json");

            var catalog = new DefaultArtifactCatalog();
            Assert.IsTrue(catalog.TryGetById("trex-femur", out ArtifactDefinition femur));

            GameCompositionRoot root1 = GameCompositionRoot.CreateCustom(
                new JsonFileMapRepository(mapsDir, serializer),
                catalog,
                catalog,
                new JsonPlayerProgressRepository(progressPath, serializer),
                new UnitySceneLoader(),
                new NullAudioService(),
                new SystemRandomProvider(123));

            root1.MapEditor.NewBlankMap(2, 1, "site-alpha", "Alpha Site");
            root1.MapEditor.PaintTile(new GridCoord(0, 0), TileType.Prize, digLayers: 1, explicitArtifact: femur);
            root1.MapEditor.SetExplicitSpawn(new GridCoord(0, 0));
            Assert.IsTrue(root1.MapEditor.Validate().IsValid);

            root1.MapRepository.SaveMap(root1.MapEditor.ExportDto());

            Assert.IsTrue(root1.MapRepository.TryLoadMap("site-alpha", out MapDataDto loadedMap));
            Assert.IsTrue(root1.BoardSession.StartSession(loadedMap));

            ExcavationOutcome outcome = root1.BoardSession.TryDigCurrentTile();
            Assert.IsTrue(outcome.StartedDig);
            Assert.IsTrue(outcome.IsMapCompleted);
            Assert.AreEqual("trex-femur", outcome.Reward.Artifact.Id);

            // Second root simulates restarting the application from disk files.
            GameCompositionRoot root2 = GameCompositionRoot.CreateCustom(
                new JsonFileMapRepository(mapsDir, serializer),
                catalog,
                catalog,
                new JsonPlayerProgressRepository(progressPath, serializer),
                new UnitySceneLoader(),
                new NullAudioService(),
                new SystemRandomProvider(123));

            Assert.IsTrue(root2.PlayerProfile.HasCompletedMap("site-alpha"));
            Assert.AreEqual(1, root2.PlayerProfile.Player.Inventory.BonesCount);
            Assert.IsTrue(root2.PlayerProfile.Player.Journal.HasDiscovered("trex-femur"));
            Assert.AreEqual(1, root2.Journal.GetSetProgress("trex").DiscoveredCount);
        }
    }
}

