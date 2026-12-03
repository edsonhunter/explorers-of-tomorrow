using ExplorersOfTomorrow.Application.Services;
using ExplorersOfTomorrow.Domain.Artifacts;
using ExplorersOfTomorrow.Domain.Board;
using ExplorersOfTomorrow.Domain.Grid;
using ExplorersOfTomorrow.Domain.Player;
using ExplorersOfTomorrow.Presentation.Gameplay;
using ExplorersOfTomorrow.Presentation.Shop;
using NUnit.Framework;

namespace ExplorersOfTomorrow.Tests.EditMode.Presentation
{
    [TestFixture]
    public sealed class ProximityAndShopViewStateTests
    {
        [Test]
        public void ProximityHudViewState_FormatsAllHeatLevelsAndDoneState()
        {
            Assert.AreEqual("Tudo encontrado!", ProximityHudViewState.FormatLabel(ProximityReading.NoSignal(), remainingArtifacts: 0));
            Assert.AreEqual("Radar: Sem sinal", ProximityHudViewState.FormatLabel(ProximityReading.NoSignal(), remainingArtifacts: 2));

            var grid = new BoardGrid(8, 8);
            Tile target = grid.GetTile(new GridCoord(5, 0));
            target.SetType(TileType.Prize, 1);
            target.BuryArtifact(new ArtifactDefinition("a", ArtifactType.Bone, "Bone", "Desc"));

            Assert.AreEqual("Radar: Frio (5m)", ProximityHudViewState.FormatLabel(ProximityReading.Evaluate(grid, new GridCoord(0, 0), 6), 1));
            Assert.AreEqual("Radar: Morno (2m)", ProximityHudViewState.FormatLabel(ProximityReading.Evaluate(grid, new GridCoord(3, 0), 6), 1));
            Assert.AreEqual("Radar: Quente! (1m)", ProximityHudViewState.FormatLabel(ProximityReading.Evaluate(grid, new GridCoord(4, 0), 6), 1));
            Assert.AreEqual("Radar: AQUI! Escave!", ProximityHudViewState.FormatLabel(ProximityReading.Evaluate(grid, new GridCoord(5, 0), 6), 1));

            Assert.AreEqual(0f, ProximityHudViewState.GetPulseFrequency(ProximityHeat.None));
            Assert.Greater(ProximityHudViewState.GetPulseFrequency(ProximityHeat.OnTarget), ProximityHudViewState.GetPulseFrequency(ProximityHeat.Hot));
            Assert.AreEqual(1.0f, ProximityHudViewState.GetNormalizedStrength(ProximityHeat.OnTarget));
        }

        [Test]
        public void CampShopViewState_TracksModalStateAndFormatsItemText()
        {
            var state = new CampShopViewState();
            Assert.IsFalse(state.IsOpen);
            Assert.IsTrue(state.Open());
            Assert.IsFalse(state.Open());
            Assert.IsFalse(state.Toggle());
            Assert.IsTrue(state.Toggle());

            state.SetStatus("Erro", isError: true);
            Assert.AreEqual("Erro", state.StatusMessage);
            Assert.IsTrue(state.IsStatusError);
            state.ClearStatus();
            Assert.AreEqual(string.Empty, state.StatusMessage);

            var def = new UpgradeDefinition(UpgradeType.PickaxePower, "Picareta", "Desc", new[] { 30, 75 });
            var upgradeable = new UpgradeItemViewModel(def, currentLevel: 0, maxLevel: 2, nextCost: 30, canAfford: true, "1 camada/golpe", "2 camadas/golpe");
            var maxed = new UpgradeItemViewModel(def, currentLevel: 2, maxLevel: 2, nextCost: -1, canAfford: false, "3 camadas/golpe", string.Empty);

            Assert.AreEqual("Loja (45)", CampShopViewState.FormatTriggerLabel(45));
            Assert.AreEqual("Gemas: 45", CampShopViewState.FormatBalanceLabel(45));
            Assert.AreEqual("Nv. 0/2", CampShopViewState.FormatLevelLabel(upgradeable));
            Assert.AreEqual("1 camada/golpe \u2192 2 camadas/golpe", CampShopViewState.FormatEffectTransition(upgradeable));
            Assert.AreEqual("30 Gemas", CampShopViewState.FormatBuyButtonLabel(upgradeable));
            Assert.AreEqual("3 camadas/golpe", CampShopViewState.FormatEffectTransition(maxed));
            Assert.AreEqual("M\u00e1ximo", CampShopViewState.FormatBuyButtonLabel(maxed));
        }
    }
}

