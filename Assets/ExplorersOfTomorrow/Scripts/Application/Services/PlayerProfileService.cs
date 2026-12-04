using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using ExplorersOfTomorrow.Application.Dtos;
using ExplorersOfTomorrow.Application.Localization;
using ExplorersOfTomorrow.Application.Ports;
using ExplorersOfTomorrow.Domain.Player;

namespace ExplorersOfTomorrow.Application.Services
{
    /// <summary>
    /// Coordinates loading, mutating, and persisting player progression state and user preferences.
    /// </summary>
    public sealed class PlayerProfileService
    {
        private readonly IPlayerProgressRepository _repository;
        private readonly HashSet<string> _completedMapIds = new HashSet<string>(StringComparer.Ordinal);

        public PlayerState Player { get; private set; }
        public UserSettingsSnapshot Settings { get; private set; } = new UserSettingsSnapshot();
        public IReadOnlyCollection<string> CompletedMapIds =>
            new ReadOnlyCollection<string>(new List<string>(_completedMapIds));

        public PlayerProfileService(IPlayerProgressRepository repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            Player = new PlayerState();
        }

        public PlayerState Load()
        {
            PlayerProgressDto dto = _repository.Load() ?? new PlayerProgressDto();

            int initialGems = dto.GemsBalance >= 0 ? dto.GemsBalance : 0;
            int initialBones = dto.BonesCount >= 0 ? dto.BonesCount : 0;
            var inventory = new PlayerInventory(initialGems, initialBones);

            var initialDiscoveries = new List<KeyValuePair<string, int>>();
            if (dto.DiscoveredArtifacts != null)
            {
                for (int i = 0; i < dto.DiscoveredArtifacts.Count; i++)
                {
                    JournalEntryDto entry = dto.DiscoveredArtifacts[i];
                    if (entry != null && !string.IsNullOrWhiteSpace(entry.ArtifactId) && entry.DiscoveryCount > 0)
                    {
                        initialDiscoveries.Add(new KeyValuePair<string, int>(entry.ArtifactId, entry.DiscoveryCount));
                    }
                }
            }

            var journal = new JournalProgress(initialDiscoveries);

            var initialUpgrades = new List<KeyValuePair<UpgradeType, int>>();
            if (dto.UpgradeLevels != null)
            {
                for (int i = 0; i < dto.UpgradeLevels.Count; i++)
                {
                    UpgradeLevelDto upgradeDto = dto.UpgradeLevels[i];
                    if (upgradeDto != null &&
                        Enum.IsDefined(typeof(UpgradeType), upgradeDto.UpgradeType) &&
                        upgradeDto.Level > 0)
                    {
                        initialUpgrades.Add(new KeyValuePair<UpgradeType, int>(
                            (UpgradeType)upgradeDto.UpgradeType,
                            upgradeDto.Level));
                    }
                }
            }

            var upgrades = new ToolUpgrades(initialUpgrades);

            _completedMapIds.Clear();
            if (dto.CompletedMapIds != null)
            {
                for (int i = 0; i < dto.CompletedMapIds.Count; i++)
                {
                    string mapId = dto.CompletedMapIds[i];
                    if (!string.IsNullOrWhiteSpace(mapId))
                    {
                        _completedMapIds.Add(mapId.Trim());
                    }
                }
            }

            LanguageCode language = Enum.IsDefined(typeof(LanguageCode), dto.LanguageCode)
                ? (LanguageCode)dto.LanguageCode
                : LanguageCode.PortugueseBr;

            Settings = dto.HasAudioSettings
                ? new UserSettingsSnapshot(language, dto.AudioMuted, dto.SfxVolumePercent, dto.MusicVolumePercent)
                : new UserSettingsSnapshot(language, audioMuted: false, sfxVolumePercent: 100, musicVolumePercent: 70);

            Player = new PlayerState(inventory, journal, upgrades);
            return Player;
        }

        public void UpdateSettings(UserSettingsSnapshot settings)
        {
            Settings = settings ?? new UserSettingsSnapshot();
        }

        public void Save()
        {
            IReadOnlyDictionary<string, int> counts = Player.Journal.SnapshotCounts();
            var entries = new List<JournalEntryDto>(counts.Count);
            foreach (KeyValuePair<string, int> pair in counts)
            {
                entries.Add(new JournalEntryDto
                {
                    ArtifactId = pair.Key,
                    DiscoveryCount = pair.Value
                });
            }

            IReadOnlyDictionary<UpgradeType, int> upgradeSnapshot = Player.Upgrades.SnapshotLevels();
            var upgradeEntries = new List<UpgradeLevelDto>(upgradeSnapshot.Count);
            foreach (KeyValuePair<UpgradeType, int> pair in upgradeSnapshot)
            {
                if (pair.Value > 0)
                {
                    upgradeEntries.Add(new UpgradeLevelDto
                    {
                        UpgradeType = (int)pair.Key,
                        Level = pair.Value
                    });
                }
            }

            UserSettingsSnapshot settings = Settings ?? new UserSettingsSnapshot();
            var dto = new PlayerProgressDto
            {
                SchemaVersion = PlayerProgressDto.CurrentSchemaVersion,
                GemsBalance = Player.Inventory.GemsBalance,
                BonesCount = Player.Inventory.BonesCount,
                DiscoveredArtifacts = entries,
                CompletedMapIds = new List<string>(_completedMapIds),
                UpgradeLevels = upgradeEntries,
                LanguageCode = (int)settings.Language,
                HasAudioSettings = true,
                AudioMuted = settings.AudioMuted,
                SfxVolumePercent = settings.SfxVolumePercent,
                MusicVolumePercent = settings.MusicVolumePercent
            };

            _repository.Save(dto);
        }

        public bool MarkMapCompleted(string mapId)
        {
            if (string.IsNullOrWhiteSpace(mapId))
            {
                return false;
            }

            return _completedMapIds.Add(mapId.Trim());
        }

        public bool HasCompletedMap(string mapId)
        {
            if (string.IsNullOrWhiteSpace(mapId))
            {
                return false;
            }

            return _completedMapIds.Contains(mapId.Trim());
        }
    }
}

