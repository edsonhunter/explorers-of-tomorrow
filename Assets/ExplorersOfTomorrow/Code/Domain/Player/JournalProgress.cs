using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace ExplorersOfTomorrow.Domain.Player
{
    /// <summary>
    /// Tracks unique artifact discoveries and repeat excavation counts for the player's journal.
    /// </summary>
    public sealed class JournalProgress : IReadOnlyJournalProgress
    {
        private readonly Dictionary<string, int> _discoveryCounts = new Dictionary<string, int>(StringComparer.Ordinal);

        public IReadOnlyCollection<string> DiscoveredArtifactIds =>
            new ReadOnlyCollection<string>(new List<string>(_discoveryCounts.Keys));

        public int DiscoveredCount => _discoveryCounts.Count;

        public JournalProgress(IEnumerable<KeyValuePair<string, int>> initialCounts = null)
        {
            if (initialCounts == null)
            {
                return;
            }

            foreach (KeyValuePair<string, int> entry in initialCounts)
            {
                if (string.IsNullOrWhiteSpace(entry.Key))
                {
                    throw new ArgumentException("Discovered artifact id cannot be empty.", nameof(initialCounts));
                }

                if (entry.Value <= 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(initialCounts), entry.Value, "Discovery count must be positive.");
                }

                string normalizedId = entry.Key.Trim();
                if (_discoveryCounts.TryGetValue(normalizedId, out int existing))
                {
                    _discoveryCounts[normalizedId] = existing + entry.Value;
                }
                else
                {
                    _discoveryCounts[normalizedId] = entry.Value;
                }
            }
        }

        public bool RecordDiscovery(string artifactId)
        {
            if (string.IsNullOrWhiteSpace(artifactId))
            {
                throw new ArgumentException("Artifact id cannot be empty.", nameof(artifactId));
            }

            string normalizedId = artifactId.Trim();
            if (_discoveryCounts.TryGetValue(normalizedId, out int count))
            {
                _discoveryCounts[normalizedId] = count + 1;
                return false;
            }

            _discoveryCounts[normalizedId] = 1;
            return true;
        }

        public bool HasDiscovered(string artifactId)
        {
            if (string.IsNullOrWhiteSpace(artifactId))
            {
                return false;
            }

            return _discoveryCounts.ContainsKey(artifactId.Trim());
        }

        public int GetDiscoveryCount(string artifactId)
        {
            if (string.IsNullOrWhiteSpace(artifactId))
            {
                return 0;
            }

            return _discoveryCounts.TryGetValue(artifactId.Trim(), out int count) ? count : 0;
        }

        public IReadOnlyDictionary<string, int> SnapshotCounts()
        {
            return new ReadOnlyDictionary<string, int>(new Dictionary<string, int>(_discoveryCounts, StringComparer.Ordinal));
        }
    }
}

