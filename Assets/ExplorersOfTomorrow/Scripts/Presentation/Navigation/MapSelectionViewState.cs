using System;
using System.Collections.Generic;
using ExplorersOfTomorrow.Application.Localization;
using ExplorersOfTomorrow.Application.Services;

namespace ExplorersOfTomorrow.Presentation.Navigation
{
    /// <summary>
    /// Pure C# presentation model managing map list filtering, selection reconciliation, and localized formatting.
    /// </summary>
    public sealed class MapSelectionViewState
    {
        public MapListFilter ActiveFilter { get; private set; } = MapListFilter.All;
        public string SelectedMapId { get; private set; } = string.Empty;

        public void SelectFilter(MapListFilter filter)
        {
            ActiveFilter = filter;
        }

        public void SelectMap(string mapId)
        {
            SelectedMapId = string.IsNullOrWhiteSpace(mapId)
                ? string.Empty
                : mapId.Trim();
        }

        public IReadOnlyList<MapCatalogEntry> GetVisibleMaps(IReadOnlyList<MapCatalogEntry> allMaps)
        {
            if (allMaps == null || allMaps.Count == 0)
            {
                return Array.Empty<MapCatalogEntry>();
            }

            if (ActiveFilter == MapListFilter.All)
            {
                return allMaps;
            }

            var filtered = new List<MapCatalogEntry>();
            bool wantBuiltIn = ActiveFilter == MapListFilter.Campaign;
            for (int i = 0; i < allMaps.Count; i++)
            {
                MapCatalogEntry entry = allMaps[i];
                if (entry != null && entry.IsBuiltIn == wantBuiltIn)
                {
                    filtered.Add(entry);
                }
            }

            return filtered;
        }

        public MapCatalogEntry ReconcileSelection(
            IReadOnlyList<MapCatalogEntry> allMaps,
            MapSelectionService service = null)
        {
            IReadOnlyList<MapCatalogEntry> visible = GetVisibleMaps(allMaps);
            if (visible.Count == 0)
            {
                SelectedMapId = string.Empty;
                return null;
            }

            if (!string.IsNullOrEmpty(SelectedMapId))
            {
                for (int i = 0; i < visible.Count; i++)
                {
                    if (string.Equals(visible[i].MapId, SelectedMapId, StringComparison.OrdinalIgnoreCase))
                    {
                        SelectedMapId = visible[i].MapId;
                        return visible[i];
                    }
                }
            }

            if (ActiveFilter == MapListFilter.All && service != null)
            {
                string preferred = service.ResolveInitialSelectedMapId(SelectedMapId);
                for (int i = 0; i < visible.Count; i++)
                {
                    if (string.Equals(visible[i].MapId, preferred, StringComparison.OrdinalIgnoreCase))
                    {
                        SelectedMapId = visible[i].MapId;
                        return visible[i];
                    }
                }
            }

            SelectedMapId = visible[0].MapId;
            return visible[0];
        }

        public static string GetFilterLabel(MapListFilter filter, ILocalizationService localization = null)
        {
            ILocalizationService loc = localization ?? InMemoryLocalizationService.DefaultPortuguese;
            switch (filter)
            {
                case MapListFilter.Campaign:
                    return loc.Get(LocalizationKeys.MapFilterCampaign);
                case MapListFilter.Custom:
                    return loc.Get(LocalizationKeys.MapFilterCustom);
                default:
                    return loc.Get(LocalizationKeys.MapFilterAll);
            }
        }

        public static string FormatCampaignProgress(
            IReadOnlyList<MapCatalogEntry> allMaps,
            ILocalizationService localization = null)
        {
            ILocalizationService loc = localization ?? InMemoryLocalizationService.DefaultPortuguese;
            int total = 0;
            int completed = 0;
            if (allMaps != null)
            {
                for (int i = 0; i < allMaps.Count; i++)
                {
                    MapCatalogEntry entry = allMaps[i];
                    if (entry == null || !entry.IsBuiltIn)
                    {
                        continue;
                    }

                    total++;
                    if (entry.IsCompleted)
                    {
                        completed++;
                    }
                }
            }

            return loc.Format(LocalizationKeys.MapCampaignProgressFormat, completed, total);
        }

        public static string FormatMapMeta(MapCatalogEntry entry, ILocalizationService localization = null)
        {
            if (entry == null)
            {
                return string.Empty;
            }

            ILocalizationService loc = localization ?? InMemoryLocalizationService.DefaultPortuguese;
            string prizeNoun = entry.PrizeCount == 1
                ? loc.Get(LocalizationKeys.MapPrizeSingular)
                : loc.Get(LocalizationKeys.MapPrizePlural);
            return loc.Format(LocalizationKeys.MapMetaFormat, entry.Width, entry.Height, entry.PrizeCount, prizeNoun);
        }

        public static string FormatMapBadge(MapCatalogEntry entry, ILocalizationService localization = null)
        {
            if (entry == null)
            {
                return string.Empty;
            }

            ILocalizationService loc = localization ?? InMemoryLocalizationService.DefaultPortuguese;
            string kind = entry.IsBuiltIn
                ? loc.Get(LocalizationKeys.MapKindCampaign)
                : loc.Get(LocalizationKeys.MapKindCustom);
            return entry.IsCompleted
                ? loc.Format(LocalizationKeys.MapBadgeCompletedFormat, kind)
                : kind;
        }

        public static string FormatSelectedFooter(MapCatalogEntry selected, ILocalizationService localization = null)
        {
            ILocalizationService loc = localization ?? InMemoryLocalizationService.DefaultPortuguese;
            return selected != null
                ? loc.Format(LocalizationKeys.MapSelectedFooterFormat, selected.DisplayName)
                : loc.Get(LocalizationKeys.MapNoneAvailableFooter);
        }
    }
}
