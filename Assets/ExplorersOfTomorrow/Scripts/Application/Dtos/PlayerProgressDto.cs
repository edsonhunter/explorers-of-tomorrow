using System;
using System.Collections.Generic;

namespace ExplorersOfTomorrow.Application.Dtos
{
    /// <summary>
    /// Versioned JSON-serializable player progression save document.
    /// </summary>
    [Serializable]
    public sealed class PlayerProgressDto
    {
        public const int CurrentSchemaVersion = 1;

        public int SchemaVersion = CurrentSchemaVersion;
        public int GemsBalance;
        public int BonesCount;
        public List<JournalEntryDto> DiscoveredArtifacts = new List<JournalEntryDto>();
        public List<string> CompletedMapIds = new List<string>();
        public List<UpgradeLevelDto> UpgradeLevels = new List<UpgradeLevelDto>();
        public int LanguageCode;
        public bool HasAudioSettings;
        public bool AudioMuted;
        public int SfxVolumePercent = 100;
        public int MusicVolumePercent = 70;
    }
}

