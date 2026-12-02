using System;
using System.Collections.Generic;
using ExplorersOfTomorrow.Application.Services;
using ExplorersOfTomorrow.Domain.Artifacts;

namespace ExplorersOfTomorrow.Presentation.Journal
{
    /// <summary>
    /// Pure C# presentation model managing Field Journal tab selection, artifact selection, and display formatting.
    /// </summary>
    public sealed class JournalViewState
    {
        public JournalFilterTab ActiveTab { get; private set; } = JournalFilterTab.All;
        public string SelectedArtifactId { get; private set; } = string.Empty;
        public bool IsOpen { get; private set; }

        public bool Open()
        {
            if (IsOpen)
            {
                return false;
            }

            IsOpen = true;
            return true;
        }

        public bool Close()
        {
            if (!IsOpen)
            {
                return false;
            }

            IsOpen = false;
            return true;
        }

        public bool Toggle()
        {
            IsOpen = !IsOpen;
            return IsOpen;
        }

        public void SelectTab(JournalFilterTab tab)
        {
            if (ActiveTab == tab)
            {
                return;
            }

            ActiveTab = tab;
            SelectedArtifactId = string.Empty;
        }

        public void SelectArtifact(string artifactId)
        {
            SelectedArtifactId = string.IsNullOrWhiteSpace(artifactId)
                ? string.Empty
                : artifactId.Trim();
        }

        public IReadOnlyList<JournalCatalogEntry> GetVisibleEntries(JournalService journalService)
        {
            if (journalService == null)
            {
                return Array.Empty<JournalCatalogEntry>();
            }

            switch (ActiveTab)
            {
                case JournalFilterTab.Bones:
                    return journalService.GetEntriesByType(ArtifactType.Bone);
                case JournalFilterTab.Pottery:
                    return journalService.GetEntriesByType(ArtifactType.Pottery);
                case JournalFilterTab.Relics:
                    return journalService.GetEntriesByType(ArtifactType.Relic);
                default:
                    return journalService.GetAllEntries();
            }
        }

        public JournalCatalogEntry GetSelectedEntry(JournalService journalService)
        {
            IReadOnlyList<JournalCatalogEntry> visible = GetVisibleEntries(journalService);
            if (visible.Count == 0)
            {
                SelectedArtifactId = string.Empty;
                return null;
            }

            if (!string.IsNullOrEmpty(SelectedArtifactId))
            {
                for (int i = 0; i < visible.Count; i++)
                {
                    if (string.Equals(visible[i].Definition.Id, SelectedArtifactId, StringComparison.Ordinal))
                    {
                        return visible[i];
                    }
                }
            }

            SelectedArtifactId = visible[0].Definition.Id;
            return visible[0];
        }

        public static string GetTabLabel(JournalFilterTab tab)
        {
            switch (tab)
            {
                case JournalFilterTab.Bones:
                    return "F\u00f3sseis";
                case JournalFilterTab.Pottery:
                    return "Cer\u00e2micas";
                case JournalFilterTab.Relics:
                    return "Rel\u00edquias";
                default:
                    return "Todos";
            }
        }

        public static string FormatTriggerLabel(JournalSummary summary)
        {
            return summary == null
                ? "Di\u00e1rio"
                : $"Di\u00e1rio ({summary.DiscoveredCount}/{summary.TotalCount})";
        }

        public static string FormatOverallProgress(JournalSummary summary)
        {
            return summary == null
                ? "Descobertos: 0/0 (0%)"
                : $"Descobertos: {summary.DiscoveredCount}/{summary.TotalCount} ({summary.CompletionPercent}%)";
        }

        public static string FormatEntryTitle(JournalCatalogEntry entry)
        {
            if (entry == null)
            {
                return string.Empty;
            }

            return entry.IsDiscovered ? entry.Definition.Name : "???";
        }

        public static string FormatEntryDescription(JournalCatalogEntry entry)
        {
            if (entry == null)
            {
                return string.Empty;
            }

            return entry.IsDiscovered
                ? entry.Definition.Description
                : "Escave locais de explora\u00e7\u00e3o para descobrir este artefato.";
        }

        public static string FormatDiscoveryCount(JournalCatalogEntry entry)
        {
            if (entry == null)
            {
                return string.Empty;
            }

            return entry.IsDiscovered
                ? $"Encontrados: {entry.DiscoveryCount}"
                : "Ainda n\u00e3o descoberto";
        }

        public static string FormatSetProgress(JournalSetProgress progress, string displayName)
        {
            if (progress == null)
            {
                return string.Empty;
            }

            string resolvedName = string.IsNullOrWhiteSpace(displayName) ? progress.SetId : displayName.Trim();
            return progress.IsComplete
                ? $"{resolvedName}: {progress.DiscoveredCount}/{progress.TotalCount} (Completo!)"
                : $"{resolvedName}: {progress.DiscoveredCount}/{progress.TotalCount}";
        }
    }
}

