using System;
using System.Collections.Generic;
using System.IO;
using ExplorersOfTomorrow.Application.Dtos;
using ExplorersOfTomorrow.Application.Services;
using ExplorersOfTomorrow.Domain.Board;
using ExplorersOfTomorrow.Domain.Grid;
using ExplorersOfTomorrow.Infrastructure.Catalog;
using NUnit.Framework;

namespace ExplorersOfTomorrow.Tests.EditMode.Infrastructure
{
    [TestFixture]
    public sealed class CampaignMapsValidationTests
    {
        private static string ResolveMapsDirectory()
        {
            string current = Directory.GetCurrentDirectory();
            for (int i = 0; i < 6 && !string.IsNullOrEmpty(current); i++)
            {
                string candidate = Path.Combine(current, "Assets", "ExplorersOfTomorrow", "Data", "Maps");
                if (Directory.Exists(candidate))
                {
                    return candidate;
                }

                current = Directory.GetParent(current)?.FullName;
            }

            string fromBase = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "ExplorersOfTomorrow", "Data", "Maps");
            if (Directory.Exists(fromBase))
            {
                return fromBase;
            }

            string repoFallback = @"d:\Trabalho\Projetos\Unity\explorers-of-tomorrow\Assets\ExplorersOfTomorrow\Data\Maps";
            if (Directory.Exists(repoFallback))
            {
                return repoFallback;
            }

            throw new DirectoryNotFoundException("Could not locate Assets/ExplorersOfTomorrow/Data/Maps.");
        }

        [Test]
        public void StarterCampaignMaps_AreReachableValidAndCoverFullTrexSetAndGem()
        {
            string mapsDir = ResolveMapsDirectory();
            string[] fileNames = { "site_01_camp.json", "site_02_canyon.json", "site_03_ruins.json" };

            var serializer = new ReflectionTestJsonSerializer();
            var catalog = new DefaultArtifactCatalog();
            var foundArtifacts = new HashSet<string>(StringComparer.Ordinal);

            for (int i = 0; i < fileNames.Length; i++)
            {
                string fullPath = Path.Combine(mapsDir, fileNames[i]);
                Assert.IsTrue(File.Exists(fullPath), $"Missing campaign map file: {fullPath}");

                string json = File.ReadAllText(fullPath);
                MapDataDto dto = serializer.FromJson<MapDataDto>(json);
                Assert.IsNotNull(dto, $"Failed to deserialize {fileNames[i]}");
                Assert.IsFalse(string.IsNullOrWhiteSpace(dto.MapId));
                Assert.IsFalse(string.IsNullOrWhiteSpace(dto.DisplayName));

                BoardGrid grid = MapMapper.ToBoardGrid(dto, catalog);
                GridCoord? explicitSpawn = dto.HasExplicitSpawn
                    ? (GridCoord?)new GridCoord(dto.SpawnX, dto.SpawnY)
                    : null;

                MapValidationResult validation = grid.Validate(explicitSpawn);
                Assert.IsTrue(validation.IsValid, $"{fileNames[i]} failed validation.");
                Assert.AreEqual(0, validation.Issues.Count);
                Assert.GreaterOrEqual(grid.TotalBuriedArtifacts, 3, $"{fileNames[i]} should have at least 3 buried prizes.");

                if (dto.Tiles != null)
                {
                    for (int t = 0; t < dto.Tiles.Count; t++)
                    {
                        if (!string.IsNullOrWhiteSpace(dto.Tiles[t].ArtifactId))
                        {
                            foundArtifacts.Add(dto.Tiles[t].ArtifactId.Trim());
                        }
                    }
                }
            }

            Assert.IsTrue(foundArtifacts.Contains("trex-femur"));
            Assert.IsTrue(foundArtifacts.Contains("trex-skull"));
            Assert.IsTrue(foundArtifacts.Contains("trex-pelvis"));
            Assert.IsTrue(foundArtifacts.Contains("trex-tail"));
            Assert.IsTrue(foundArtifacts.Contains("relic-gem"));
        }
    }
}
