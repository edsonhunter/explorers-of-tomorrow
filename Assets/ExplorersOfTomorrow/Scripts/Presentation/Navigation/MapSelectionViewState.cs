using System;
using System.Collections.Generic;
using ExplorersOfTomorrow.Application.Services;

namespace ExplorersOfTomorrow.Presentation.Navigation
{
    /// <summary>
    /// Pure C# presentation model managing map list filtering, selection reconciliation, and label formatting.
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

        public static string GetFilterLabel(MapListFilter filter)
        {
            switch (filter)
            {
                case MapListFilter.Campaign:
                    return "Campanha";
                case MapListFilter.Custom:
                    return "Meus Mapas";
                default:
                    return "Todos";
            }
        }

        public static string FormatCampaignProgress(IReadOnlyList<MapCatalogEntry> allMaps)
        {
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

            return $"Campanha: {completed}/{total}";
        }

        public static string FormatMapMeta(MapCatalogEntry entry)
        {
            if (entry == null)
            {
                return string.Empty;
            }

            string prizeNoun = entry.PrizeCount == 1 ? "tesouro" : "tesouros";
            return $"{entry.Width}x{entry.Height} \u2022 {entry.PrizeCount} {prizeNoun}";
        }

        public static string FormatMapBadge(MapCatalogEntry entry)
        {
            if (entry == null)
            {
                return string.Empty;
            }

            string kind = entry.IsBuiltIn ? "Campanha" : "Custom";
            return entry.IsCompleted ? $"{kind} \u2022 Conclu\u00eddo" : kind;
        }

        public static string FormatSelectedFooter(MapCatalogEntry selected)
        {
            return selected != null
                ? $"Selecionado: {selected.DisplayName}"
                : "Nenhum mapa dispon\u00edvel";
        }
    }
}

