using System.Collections.Generic;
using ExplorersOfTomorrow.Application.Dtos;
using ExplorersOfTomorrow.Application.Services;
using ExplorersOfTomorrow.Domain.Board;
using NUnit.Framework;

namespace ExplorersOfTomorrow.Tests.EditMode.Application
{
    [TestFixture]
    public sealed class MapSelectionServiceTests
    {
        private static MapDataDto CreateMap(string id, string name, int prizeCount)
        {
            var tiles = new List<TileDataDto>();
            for (int i = 0; i < prizeCount; i++)
            {
                tiles.Add(new TileDataDto { X = i, Y = 0, TileType = (int)TileType.Prize });
            }

            return new MapDataDto
            {
                MapId = id,
                DisplayName = name,
                Width = 4,
                Height = 4,
                Tiles = tiles
            };
        }

        [Test]
        public void GetAvailableMaps_OrdersBuiltInFirstAndMarksCompleted()
        {
            var repo = new InMemoryMapRepository(
                builtInMaps: new[]
                {
                    CreateMap("site_02_canyon", "Canyon", 4),
                    CreateMap("site_01_camp", "Base Camp", 3)
                });
            repo.SaveMap(CreateMap("zebra_site", "Zebra Dig", 1));
            repo.SaveMap(CreateMap("alpha_site", "Alpha Dig", 2));

            var profile = new PlayerProfileService(new FakeProgressRepository());
            profile.Load();
            profile.MarkMapCompleted("site_01_camp");
            profile.MarkMapCompleted("alpha_site");

            var service = new MapSelectionService(repo, profile);
            IReadOnlyList<MapCatalogEntry> maps = service.GetAvailableMaps();

            Assert.AreEqual(4, maps.Count);
            Assert.AreEqual("site_01_camp", maps[0].MapId);
            Assert.IsTrue(maps[0].IsBuiltIn);
            Assert.IsTrue(maps[0].IsCompleted);

            Assert.AreEqual("site_02_canyon", maps[1].MapId);
            Assert.IsTrue(maps[1].IsBuiltIn);
            Assert.IsFalse(maps[1].IsCompleted);

            Assert.AreEqual("alpha_site", maps[2].MapId);
            Assert.IsFalse(maps[2].IsBuiltIn);
            Assert.IsTrue(maps[2].IsCompleted);

            Assert.AreEqual("zebra_site", maps[3].MapId);
            Assert.IsFalse(maps[3].IsBuiltIn);
            Assert.IsFalse(maps[3].IsCompleted);
        }

        [Test]
        public void ResolveInitialSelectedMapId_AndDeleteCustomMap_BehaveAsExpected()
        {
            var repo = new InMemoryMapRepository(
                builtInMaps: new[]
                {
                    CreateMap("site_01_camp", "Base Camp", 3),
                    CreateMap("site_02_canyon", "Canyon", 4)
                });
            repo.SaveMap(CreateMap("custom_1", "Custom One", 1));

            var profile = new PlayerProfileService(new FakeProgressRepository());
            profile.Load();
            profile.MarkMapCompleted("site_01_camp");

            var service = new MapSelectionService(repo, profile);

            Assert.AreEqual("custom_1", service.ResolveInitialSelectedMapId("CUSTOM_1"));
            Assert.AreEqual("site_02_canyon", service.ResolveInitialSelectedMapId("missing-id"));

            profile.MarkMapCompleted("site_02_canyon");
            Assert.AreEqual("site_01_camp", service.ResolveInitialSelectedMapId(null));

            Assert.IsFalse(service.DeleteCustomMap("   "));
            Assert.IsFalse(service.DeleteCustomMap("site_01_camp"));
            Assert.IsTrue(service.DeleteCustomMap("custom_1"));
            Assert.AreEqual(2, service.GetAvailableMaps().Count);

            var emptyRepo = new InMemoryMapRepository();
            var emptyService = new MapSelectionService(emptyRepo, profile);
            Assert.AreEqual(string.Empty, emptyService.ResolveInitialSelectedMapId("anything"));
        }
    }
}

