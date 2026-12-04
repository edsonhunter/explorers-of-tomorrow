using System;
using System.Collections.Generic;
using ExplorersOfTomorrow.Application.Localization;
using ExplorersOfTomorrow.Application.Services;
using ExplorersOfTomorrow.Domain.Artifacts;

namespace ExplorersOfTomorrow.Presentation.Journal
{
    /// <summary>
    /// Pure C# presentation model managing Field Journal tab selection, artifact selection, and localized formatting.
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

        public static string GetTabLabel(JournalFilterTab tab, ILocalizationService localization = null)
        {
            ILocalizationService loc = localization ?? InMemoryLocalizationService.DefaultPortuguese;
            switch (tab)
            {
                case JournalFilterTab.Bones:
                    return loc.Get(LocalizationKeys.JournalTabBones);
                case JournalFilterTab.Pottery:
                    return loc.Get(LocalizationKeys.JournalTabPottery);
                case JournalFilterTab.Relics:
                    return loc.Get(LocalizationKeys.JournalTabRelics);
                default:
                    return loc.Get(LocalizationKeys.JournalTabAll);
            }
        }

        public static string FormatTriggerLabel(JournalSummary summary, ILocalizationService localization = null)
        {
            ILocalizationService loc = localization ?? InMemoryLocalizationService.DefaultPortuguese;
            return summary == null
                ? loc.Get(LocalizationKeys.JournalTriggerDefault)
                : loc.Format(LocalizationKeys.JournalTriggerFormat, summary.DiscoveredCount, summary.TotalCount);
        }

        public static string FormatOverallProgress(JournalSummary summary, ILocalizationService localization = null)
        {
            ILocalizationService loc = localization ?? InMemoryLocalizationService.DefaultPortuguese;
            return summary == null
                ? loc.Format(LocalizationKeys.JournalOverallProgressFormat, 0, 0, 0)
                : loc.Format(LocalizationKeys.JournalOverallProgressFormat, summary.DiscoveredCount, summary.TotalCount, summary.CompletionPercent);
        }

        public static string FormatEntryTitle(JournalCatalogEntry entry, ILocalizationService localization = null)
        {
            if (entry == null)
            {
                return string.Empty;
            }

            ILocalizationService loc = localization ?? InMemoryLocalizationService.DefaultPortuguese;
            return entry.IsDiscovered ? entry.Definition.Name : loc.Get(LocalizationKeys.JournalUnknownTitle);
        }

        public static string FormatEntryDescription(JournalCatalogEntry entry, ILocalizationService localization = null)
        {
            if (entry == null)
            {
                return string.Empty;
            }

            ILocalizationService loc = localization ?? InMemoryLocalizationService.DefaultPortuguese;
            return entry.IsDiscovered
                ? entry.Definition.Description
                : loc.Get(LocalizationKeys.JournalUnknownDescription);
        }

        public static string FormatDiscoveryCount(JournalCatalogEntry entry, ILocalizationService localization = null)
        {
            if (entry == null)
            {
                return string.Empty;
            }

            ILocalizationService loc = localization ?? InMemoryLocalizationService.DefaultPortuguese;
            return entry.IsDiscovered
                ? loc.Format(LocalizationKeys.JournalDiscoveredCountFormat, entry.DiscoveryCount)
                : loc.Get(LocalizationKeys.JournalUnknownStatus);
        }

        public static string FormatSetProgress(
            JournalSetProgress progress,
            string displayName,
            ILocalizationService localization = null)
        {
            if (progress == null)
            {
                return string.Empty;
            }

            ILocalizationService loc = localization ?? InMemoryLocalizationService.DefaultPortuguese;
            string resolvedName = string.IsNullOrWhiteSpace(displayName) ? progress.SetId : displayName.Trim();
            return progress.IsComplete
                ? loc.Format(LocalizationKeys.JournalSetProgressCompleteFormat, resolvedName, progress.DiscoveredCount, progress.TotalCount)
                : loc.Format(LocalizationKeys.JournalSetProgressFormat, resolvedName, progress.DiscoveredCount, progress.TotalCount);
        }
    }
}
