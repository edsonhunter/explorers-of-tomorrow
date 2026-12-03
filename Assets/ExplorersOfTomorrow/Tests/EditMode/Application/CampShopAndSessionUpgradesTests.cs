using System.Collections.Generic;
using ExplorersOfTomorrow.Application.Dtos;
using ExplorersOfTomorrow.Application.Rewards;
using ExplorersOfTomorrow.Application.Services;
using ExplorersOfTomorrow.Domain.Artifacts;
using ExplorersOfTomorrow.Domain.Board;
using ExplorersOfTomorrow.Domain.Grid;
using ExplorersOfTomorrow.Domain.Player;
using NUnit.Framework;

namespace ExplorersOfTomorrow.Tests.EditMode.Application
{
    [TestFixture]
    public sealed class CampShopAndSessionUpgradesTests
    {
        [Test]
        public void CampShopService_TryPurchase_ValidatesBalancePersistsAndEnforcesCap()
        {
            var repo = new FakeProgressRepository();
            var profile = new PlayerProfileService(repo);
            profile.Load();
            profile.Player.Inventory.AddGems(100);

            var shop = new CampShopService(profile);
            IReadOnlyList<UpgradeItemViewModel> initialCatalog = shop.GetCatalog();
            Assert.AreEqual(3, initialCatalog.Count);
            Assert.AreEqual(0, initialCatalog[0].CurrentLevel);
            Assert.AreEqual(30, initialCatalog[0].NextCost);
            Assert.IsTrue(initialCatalog[0].CanAfford);

            PurchaseUpgradeOutcome pickaxeLv1 = shop.TryPurchase(UpgradeType.PickaxePower);
            Assert.IsTrue(pickaxeLv1.Succeeded);
            Assert.AreEqual(1, pickaxeLv1.NewLevel);
            Assert.AreEqual(30, pickaxeLv1.GemsSpent);
            Assert.AreEqual(70, pickaxeLv1.RemainingGems);

            // Second level costs 75; with 70 gems it must fail cleanly.
            PurchaseUpgradeOutcome insufficient = shop.TryPurchase(UpgradeType.PickaxePower);
            Assert.IsFalse(insufficient.Succeeded);
            Assert.AreEqual(1, insufficient.NewLevel);
            Assert.AreEqual(70, profile.Player.Inventory.GemsBalance);

            // Reload from repository and verify upgrade level persisted cleanly.
            var reloadedProfile = new PlayerProfileService(repo);
            reloadedProfile.Load();
            Assert.AreEqual(1, reloadedProfile.Player.Upgrades.PickaxeLevel);
            Assert.AreEqual(2, reloadedProfile.Player.Upgrades.DigPower);
            Assert.AreEqual(70, reloadedProfile.Player.Inventory.GemsBalance);

            // Buy remaining Pickaxe levels up to cap.
            reloadedProfile.Player.Inventory.AddGems(500);
            var reloadedShop = new CampShopService(reloadedProfile);
            Assert.IsTrue(reloadedShop.TryPurchase(UpgradeType.PickaxePower).Succeeded);
            Assert.IsTrue(reloadedShop.TryPurchase(UpgradeType.PickaxePower).Succeeded);

            PurchaseUpgradeOutcome overCap = reloadedShop.TryPurchase(UpgradeType.PickaxePower);
            Assert.IsFalse(overCap.Succeeded);
            Assert.AreEqual(ToolUpgrades.MaxLevel, reloadedProfile.Player.Upgrades.PickaxeLevel);
        }

        [Test]
        public void BoardSessionService_AppliesPickaxePowerAndSonarRangeUpgrades()
        {
            var catalog = new FakeArtifactCatalog(new[]
            {
                new ArtifactDefinition("trex-femur", ArtifactType.Bone, "Femur", "Desc", "trex")
            });

            var profile = new PlayerProfileService(new FakeProgressRepository());
            profile.Load();
            profile.Player.Inventory.AddGems(200);

            var shop = new CampShopService(profile);
            Assert.IsTrue(shop.TryPurchase(UpgradeType.PickaxePower).Succeeded);
            Assert.IsTrue(shop.TryPurchase(UpgradeType.SonarRange).Succeeded);
            Assert.IsTrue(shop.TryPurchase(UpgradeType.BootsSpeed).Succeeded);

            var session = new BoardSessionService(
                catalog,
                ArtifactRewardDispatcher.CreateDefault(new FixedRandomProvider()),
                profile,
                new FixedRandomProvider());

            var map = new MapDataDto
            {
                MapId = "upgrade-site",
                DisplayName = "Upgrade Site",
                Width = 6,
                Height = 1,
                HasExplicitSpawn = true,
                SpawnX = 0,
                SpawnY = 0,
                Tiles = new List<TileDataDto>
                {
                    new TileDataDto { X = 0, Y = 0, TileType = (int)TileType.Normal },
                    new TileDataDto { X = 1, Y = 0, TileType = (int)TileType.Normal },
                    new TileDataDto { X = 2, Y = 0, TileType = (int)TileType.Normal },
                    new TileDataDto { X = 3, Y = 0, TileType = (int)TileType.Normal },
                    new TileDataDto { X = 4, Y = 0, TileType = (int)TileType.Prize, DigLayers = 2, ArtifactId = "trex-femur" }
                }
            };

            Assert.IsTrue(session.StartSession(map));
            Assert.AreEqual(0.85f, session.GetPlayerMoveDurationMultiplier(), 0.001f);

            // Distance 4 is detected because Sonar Level 1 has range 5.
            ProximityReading startReading = session.GetProximityReading();
            Assert.IsTrue(startReading.HasSignal);
            Assert.AreEqual(4, startReading.NearestDistance);
            Assert.AreEqual(ProximityHeat.Cold, startReading.Heat);

            for (int step = 0; step < 3; step++)
            {
                Assert.IsTrue(session.TryMove(GridDirection.Right).Moved);
                session.CompletePlayerAction();
            }

            Assert.AreEqual(ProximityHeat.Hot, session.GetProximityReading().Heat);

            Assert.IsTrue(session.TryMove(GridDirection.Right).Moved);
            session.CompletePlayerAction();
            Assert.AreEqual(ProximityHeat.OnTarget, session.GetProximityReading().Heat);

            // Pickaxe Lv1 (DigPower = 2) clears 2-layer tile in a single dig!
            ExcavationOutcome dig = session.TryDigCurrentTile();
            Assert.IsTrue(dig.StartedDig);
            Assert.IsTrue(dig.DigResult.IsTileCompleted);
            Assert.IsTrue(dig.DigResult.FoundArtifact);
            Assert.IsTrue(dig.IsMapCompleted);
            Assert.IsFalse(session.GetProximityReading().HasSignal);
        }
    }
}

