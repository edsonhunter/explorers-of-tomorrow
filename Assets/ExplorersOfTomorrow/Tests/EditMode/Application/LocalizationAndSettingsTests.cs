using System.Collections.Generic;
using ExplorersOfTomorrow.Application.Dtos;
using ExplorersOfTomorrow.Application.Localization;
using ExplorersOfTomorrow.Application.Services;
using ExplorersOfTomorrow.Domain.Player;
using ExplorersOfTomorrow.Infrastructure.Audio;
using NUnit.Framework;

namespace ExplorersOfTomorrow.Tests.EditMode.Application
{
    [TestFixture]
    public sealed class LocalizationAndSettingsTests
    {
        [Test]
        public void InMemoryLocalizationService_TranslatesPtBrAndEnAndFiresLanguageChangedOnChange()
        {
            var loc = new InMemoryLocalizationService();
            Assert.AreEqual(LanguageCode.PortugueseBr, loc.CurrentLanguage);
            Assert.AreEqual("Di\u00e1rio de Campo", loc.Get(LocalizationKeys.JournalTitle));
            Assert.AreEqual("unknown.custom.key", loc.Get("unknown.custom.key"));

            var events = new List<LanguageCode>();
            loc.LanguageChanged += code => events.Add(code);

            // Setting same language does not raise LanguageChanged.
            loc.SetLanguage(LanguageCode.PortugueseBr);
            Assert.AreEqual(0, events.Count);

            loc.SetLanguage(LanguageCode.English);
            Assert.AreEqual(LanguageCode.English, loc.CurrentLanguage);
            Assert.AreEqual(1, events.Count);
            Assert.AreEqual(LanguageCode.English, events[0]);
            Assert.AreEqual("Field Journal", loc.Get(LocalizationKeys.JournalTitle));
            Assert.AreEqual("Campaign: 1/3", loc.Format(LocalizationKeys.MapCampaignProgressFormat, 1, 3));
        }

        [Test]
        public void UserSettingsService_AppliesDefaultsPersistsChangesAndRestoresAcrossReload()
        {
            var repo = new FakeProgressRepository(new PlayerProgressDto
            {
                HasAudioSettings = false,
                SfxVolumePercent = 0,
                MusicVolumePercent = 0
            });
            var profile = new PlayerProfileService(repo);
            profile.Load();

            var loc = new InMemoryLocalizationService();
            var audio = new NullAudioService();
            var settings = new UserSettingsService(profile, loc, audio);
            settings.ApplyLoadedSettings();

            // Legacy saves without explicit audio settings restore healthy defaults.
            Assert.AreEqual(LanguageCode.PortugueseBr, settings.CurrentLanguage);
            Assert.IsFalse(settings.IsMuted);
            Assert.AreEqual(100, settings.SfxVolumePercent);
            Assert.AreEqual(70, settings.MusicVolumePercent);
            Assert.AreEqual(1.0f, audio.SfxVolume, 0.001f);
            Assert.AreEqual(0.7f, audio.MusicVolume, 0.001f);

            settings.SetLanguage(LanguageCode.English);
            settings.SetMuted(true);
            settings.SetSfxVolumePercent(40);
            settings.SetMusicVolumePercent(250); // clamped to 100

            Assert.AreEqual(LanguageCode.English, loc.CurrentLanguage);
            Assert.IsTrue(audio.IsMuted);
            Assert.AreEqual(0.4f, audio.SfxVolume, 0.001f);
            Assert.AreEqual(1.0f, audio.MusicVolume, 0.001f);

            // Simulate reloading save data on next launch.
            var reloadedProfile = new PlayerProfileService(repo);
            reloadedProfile.Load();
            var reloadedLoc = new InMemoryLocalizationService();
            var reloadedAudio = new NullAudioService();
            var reloadedSettings = new UserSettingsService(reloadedProfile, reloadedLoc, reloadedAudio);
            reloadedSettings.ApplyLoadedSettings();

            Assert.AreEqual(LanguageCode.English, reloadedLoc.CurrentLanguage);
            Assert.IsTrue(reloadedAudio.IsMuted);
            Assert.AreEqual(40, reloadedSettings.SfxVolumePercent);
            Assert.AreEqual(100, reloadedSettings.MusicVolumePercent);

            var shop = new CampShopService(reloadedProfile, localization: reloadedLoc);
            Assert.AreEqual("Reinforced Pickaxe", shop.GetCatalog()[0].Definition.Name);
            PurchaseUpgradeOutcome failed = shop.TryPurchase(UpgradeType.PickaxePower);
            Assert.IsFalse(failed.Succeeded);
            Assert.AreEqual("Not enough gems.", failed.FailureReason);
        }
    }
}

