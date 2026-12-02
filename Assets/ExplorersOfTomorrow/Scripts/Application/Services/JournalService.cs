using System;
using System.Collections.Generic;
using ExplorersOfTomorrow.Application.Ports;
using ExplorersOfTomorrow.Domain.Artifacts;
using ExplorersOfTomorrow.Domain.Player;

namespace ExplorersOfTomorrow.Application.Services
{
    /// <summary>
    /// Provides field journal queries and persisted discovery recording.
    /// </summary>
    public sealed class JournalService
    {
        private readonly IArtifactCatalog _catalog;
        private readonly PlayerProfileService _profileService;

        public JournalService(IArtifactCatalog catalog, PlayerProfileService profileService)
        {
            _catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
            _profileService = profileService ?? throw new ArgumentNullException(nameof(profileService));
        }

        public IReadOnlyList<JournalCatalogEntry> GetAllEntries()
        {
            IReadOnlyList<ArtifactDefinition> all = _catalog.GetAll();
            JournalProgress journal = _profileService.Player.Journal;
            var entries = new List<JournalCatalogEntry>(all.Count);

            for (int i = 0; i < all.Count; i++)
            {
                ArtifactDefinition def = all[i];
                int count = journal.GetDiscoveryCount(def.Id);
                entries.Add(new JournalCatalogEntry(def, count > 0, count));
            }

            return entries;
        }

        public IReadOnlyList<JournalCatalogEntry> GetEntriesByType(ArtifactType type)
        {
            IReadOnlyList<ArtifactDefinition> all = _catalog.GetAll();
            JournalProgress journal = _profileService.Player.Journal;
            var entries = new List<JournalCatalogEntry>();

            for (int i = 0; i < all.Count; i++)
            {
                ArtifactDefinition def = all[i];
                if (def.Type != type)
                {
                    continue;
                }

                int count = journal.GetDiscoveryCount(def.Id);
                entries.Add(new JournalCatalogEntry(def, count > 0, count));
            }

            return entries;
        }

        public JournalSetProgress GetSetProgress(string setId)
        {
            if (string.IsNullOrWhiteSpace(setId))
            {
                return new JournalSetProgress(string.Empty, 0, 0);
            }

            string normalizedSetId = setId.Trim();
            IReadOnlyList<ArtifactDefinition> setItems = _catalog.GetBySet(normalizedSetId);
            JournalProgress journal = _profileService.Player.Journal;

            int discovered = 0;
            for (int i = 0; i < setItems.Count; i++)
            {
                if (journal.HasDiscovered(setItems[i].Id))
                {
                    discovered++;
                }
            }

            return new JournalSetProgress(normalizedSetId, discovered, setItems.Count);
        }

        public JournalSummary GetOverallSummary()
        {
            IReadOnlyList<ArtifactDefinition> all = _catalog.GetAll();
            JournalProgress journal = _profileService.Player.Journal;

            int discovered = 0;
            for (int i = 0; i < all.Count; i++)
            {
                if (journal.HasDiscovered(all[i].Id))
                {
                    discovered++;
                }
            }

            return new JournalSummary(discovered, all.Count);
        }

        public IReadOnlyList<JournalSetProgress> GetAllSetProgress()
        {
            IReadOnlyList<ArtifactDefinition> all = _catalog.GetAll();
            var seenSets = new HashSet<string>(StringComparer.Ordinal);
            var sets = new List<JournalSetProgress>();

            for (int i = 0; i < all.Count; i++)
            {
                string rawSetId = all[i].SetId;
                if (string.IsNullOrWhiteSpace(rawSetId))
                {
                    continue;
                }

                string normalizedSetId = rawSetId.Trim();
                if (seenSets.Add(normalizedSetId))
                {
                    sets.Add(GetSetProgress(normalizedSetId));
                }
            }

            return sets;
        }

        public bool RecordAndSaveDiscovery(string artifactId)
        {
            bool isNew = _profileService.Player.Journal.RecordDiscovery(artifactId);
            _profileService.Save();
            return isNew;
        }
    }
}

