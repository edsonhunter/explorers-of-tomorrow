using System.Collections.Generic;
using ExplorersOfTomorrow.Application.Dtos;
using ExplorersOfTomorrow.Application.Rewards;
using ExplorersOfTomorrow.Application.Services;
using ExplorersOfTomorrow.Domain.Artifacts;
using ExplorersOfTomorrow.Domain.Board;
using ExplorersOfTomorrow.Domain.Grid;
using NUnit.Framework;

namespace ExplorersOfTomorrow.Tests.EditMode.Application
{
    [TestFixture]
    public sealed class BoardSessionServiceTests
    {
        private static FakeArtifactCatalog CreateCatalog()
        {
            return new FakeArtifactCatalog(new[]
            {
                new ArtifactDefinition("bone-1", ArtifactType.Bone, "Femur", "Leg bone", "trex"),
                new ArtifactDefinition("bone-2", ArtifactType.Bone, "Skull", "Head bone", "trex"),
                new ArtifactDefinition("gem-1", ArtifactType.Relic, "Ruby", "Red gem", minGemReward: 10, maxGemReward: 10)
            });
        }

        private static BoardSessionService CreateSession(
            FakeArtifactCatalog catalog,
            FakeProgressRepository progressRepo,
            int seed = 42)
        {
            var random = new SystemRandomProvider(seed);
            var profile = new PlayerProfileService(progressRepo);
            profile.Load();
            var dispatcher = ArtifactRewardDispatcher.CreateDefault(random);
            return new BoardSessionService(catalog, dispatcher, profile, random);
        }

        [Test]
        public void StartSession_WithMorePrizeTilesThanCatalogSize_DoesNotCrashAndFillsAllPrizes()
        {
            var catalog = CreateCatalog();
            var progressRepo = new FakeProgressRepository();
            BoardSessionService session = CreateSession(catalog, progressRepo);

            var dto = new MapDataDto { MapId = "many-prizes", Width = 3, Height = 3 };
            for (int x = 0; x < 3; x++)
            {
                for (int y = 0; y < 3; y++)
                {
                    dto.Tiles.Add(new TileDataDto { X = x, Y = y, TileType = (int)TileType.Prize });
                }
            }

            Assert.IsTrue(session.StartSession(dto));
            Assert.AreEqual(9, session.TotalArtifacts);
            Assert.AreEqual(0, session.FoundArtifacts);
        }

        [Test]
        public void StartSession_WithZeroDigOrPrizeTiles_FallsBackToNormalWalkableSpawn()
        {
            var catalog = CreateCatalog();
            var progressRepo = new FakeProgressRepository();
            BoardSessionService session = CreateSession(catalog, progressRepo);

            var dto = new MapDataDto { MapId = "normal-only", Width = 2, Height = 2 };
            dto.Tiles.Add(new TileDataDto { X = 0, Y = 0, TileType = (int)TileType.Wall });
            dto.Tiles.Add(new TileDataDto { X = 1, Y = 0, TileType = (int)TileType.Normal });
            dto.Tiles.Add(new TileDataDto { X = 0, Y = 1, TileType = (int)TileType.Wall });
            dto.Tiles.Add(new TileDataDto { X = 1, Y = 1, TileType = (int)TileType.Wall });

            Assert.IsTrue(session.StartSession(dto));
            Assert.AreEqual(new GridCoord(1, 0), session.Player.Position);
        }

        [Test]
        public void MoveAndDig_AllowsEdgeZeroAndRecordsJournalAndCompletesMap()
        {
            var catalog = CreateCatalog();
            var progressRepo = new FakeProgressRepository();
            BoardSessionService session = CreateSession(catalog, progressRepo);

            var dto = new MapDataDto
            {
                MapId = "level-1",
                Width = 3,
                Height = 2,
                HasExplicitSpawn = true,
                SpawnX = 1,
                SpawnY = 0,
                Tiles = new List<TileDataDto>
                {
                    new TileDataDto { X = 0, Y = 0, TileType = (int)TileType.Prize, ArtifactId = "bone-1" },
                    new TileDataDto { X = 1, Y = 0, TileType = (int)TileType.Normal },
                    new TileDataDto { X = 2, Y = 0, TileType = (int)TileType.Wall },
                    new TileDataDto { X = 0, Y = 1, TileType = (int)TileType.Dig },
                    new TileDataDto { X = 1, Y = 1, TileType = (int)TileType.Normal },
                    new TileDataDto { X = 2, Y = 1, TileType = (int)TileType.Normal }
                }
            };

            Assert.IsTrue(session.StartSession(dto));

            // Blocked by wall to the right.
            MoveOutcome blocked = session.TryMove(GridDirection.Right);
            Assert.IsFalse(blocked.Moved);

            // Can move into column 0 and row 0.
            MoveOutcome movedLeft = session.TryMove(GridDirection.Left);
            Assert.IsTrue(movedLeft.Moved);
            Assert.AreEqual(new GridCoord(0, 0), movedLeft.TargetCoord);

            // Busy until movement finishes.
            Assert.IsFalse(session.TryDigCurrentTile().StartedDig);
            session.CompletePlayerAction();

            // Dig explicit artifact.
            ExcavationOutcome dig = session.TryDigCurrentTile();
            Assert.IsTrue(dig.StartedDig);
            Assert.IsTrue(dig.DigResult.FoundArtifact);
            Assert.AreEqual("bone-1", dig.DigResult.UnearthedArtifact.Id);
            Assert.IsTrue(dig.IsMapCompleted);
            Assert.AreEqual(1, progressRepo.SaveCount);
            Assert.IsTrue(session.Player.Journal.HasDiscovered("bone-1"));

            // Cannot dig again while busy or after completion.
            Assert.IsFalse(session.TryDigCurrentTile().StartedDig);
            session.CompletePlayerAction();
            Assert.IsFalse(session.TryDigCurrentTile().StartedDig);
        }

        [Test]
        public void TryDigCurrentTile_EmptyDigTile_StillLocksPlayerUntilActionCompletes()
        {
            var catalog = CreateCatalog();
            var progressRepo = new FakeProgressRepository();
            BoardSessionService session = CreateSession(catalog, progressRepo);

            var dto = new MapDataDto
            {
                MapId = "empty-dig",
                Width = 1,
                Height = 1,
                HasExplicitSpawn = true,
                SpawnX = 0,
                SpawnY = 0,
                Tiles = new List<TileDataDto>
                {
                    new TileDataDto { X = 0, Y = 0, TileType = (int)TileType.Dig }
                }
            };

            Assert.IsTrue(session.StartSession(dto));
            ExcavationOutcome first = session.TryDigCurrentTile();
            Assert.IsTrue(first.StartedDig);
            Assert.IsTrue(session.Player.IsBusy);
            Assert.IsFalse(session.TryDigCurrentTile().StartedDig);

            session.CompletePlayerAction();
            Assert.IsFalse(session.Player.IsBusy);
            Assert.IsFalse(session.TryDigCurrentTile().StartedDig);
        }
    }
}

