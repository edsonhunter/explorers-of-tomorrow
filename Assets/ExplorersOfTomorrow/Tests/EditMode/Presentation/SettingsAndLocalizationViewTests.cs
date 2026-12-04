using ExplorersOfTomorrow.Application.Dtos;
using ExplorersOfTomorrow.Application.Localization;
using ExplorersOfTomorrow.Application.Services;
using ExplorersOfTomorrow.Domain.Board;
using ExplorersOfTomorrow.Domain.Player;
using ExplorersOfTomorrow.Presentation.Gameplay;
using ExplorersOfTomorrow.Presentation.Journal;
using ExplorersOfTomorrow.Presentation.Navigation;
using ExplorersOfTomorrow.Presentation.Settings;
using ExplorersOfTomorrow.Presentation.Shop;
using NUnit.Framework;

namespace ExplorersOfTomorrow.Tests.EditMode.Presentation
{
    [TestFixture]
    public sealed class SettingsAndLocalizationViewTests
    {
        [Test]
        public void SettingsModalViewState_ManagesOpenTransitionsVolumeSteppingAndLabels()
        {
            var state = new SettingsModalViewState();
            Assert.IsFalse(state.IsOpen);
            Assert.IsTrue(state.Open());
            Assert.IsFalse(state.Open());
            Assert.IsFalse(state.Toggle());
            Assert.IsTrue(state.Toggle());
            Assert.IsTrue(state.Close());

            Assert.AreEqual(0, SettingsModalViewState.StepVolume(5, -10));
            Assert.AreEqual(100, SettingsModalViewState.StepVolume(95, 10));
            Assert.AreEqual(60, SettingsModalViewState.StepVolume(50, 10));
            Assert.AreEqual("60%", SettingsModalViewState.FormatVolumePercent(60));

            var en = new InMemoryLocalizationService(LanguageCode.English);
            Assert.AreEqual("English", SettingsModalViewState.FormatLanguageValue(LanguageCode.English, en));
            Assert.AreEqual("Muted", SettingsModalViewState.FormatMuteLabel(true, en));
            Assert.AreEqual("Active", SettingsModalViewState.FormatMuteLabel(false, en));
        }

        [Test]
        public void EnglishLocalization_TranslatesJournalMapSelectionProximityAndShopFormatters()
        {
            var en = new InMemoryLocalizationService(LanguageCode.English);

            Assert.AreEqual("Fossils", JournalViewState.GetTabLabel(JournalFilterTab.Bones, en));
            Assert.AreEqual("Discovered: 1/4 (25%)", JournalViewState.FormatOverallProgress(new JournalSummary(1, 4), en));

            var mapEntry = new MapCatalogEntry(new MapSummaryDto("site_01_camp", "Base Camp", 8, 8, 3, true), isCompleted: true);
            Assert.AreEqual("Campaign \u2022 Completed", MapSelectionViewState.FormatMapBadge(mapEntry, en));
            Assert.AreEqual("8x8 \u2022 3 treasures", MapSelectionViewState.FormatMapMeta(mapEntry, en));
            Assert.AreEqual("Selected: Base Camp", MapSelectionViewState.FormatSelectedFooter(mapEntry, en));

            Assert.AreEqual("All found!", ProximityHudViewState.FormatLabel(ProximityReading.NoSignal(), 0, en));
            Assert.AreEqual("Sonar: No signal", ProximityHudViewState.FormatLabel(ProximityReading.NoSignal(), 2, en));

            var def = new UpgradeDefinition(UpgradeType.BootsSpeed, "Boots", "Speed", new[] { 20 });
            var item = new UpgradeItemViewModel(def, 0, 1, 20, true, "Speed: 100%", "Speed: 118%");
            Assert.AreEqual("Shop (40)", CampShopViewState.FormatTriggerLabel(40, en));
            Assert.AreEqual("Gems: 40", CampShopViewState.FormatBalanceLabel(40, en));
            Assert.AreEqual("Lv. 0/1", CampShopViewState.FormatLevelLabel(item, en));
            Assert.AreEqual("20 Gems", CampShopViewState.FormatBuyButtonLabel(item, en));
        }
    }
}

