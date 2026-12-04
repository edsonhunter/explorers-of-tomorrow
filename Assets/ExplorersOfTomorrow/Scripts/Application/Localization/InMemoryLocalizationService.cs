using System;
using System.Collections.Generic;
using System.Globalization;

namespace ExplorersOfTomorrow.Application.Localization
{
    /// <summary>
    /// Built-in bilingual localization service supporting Portuguese (BR) and English.
    /// </summary>
    public sealed class InMemoryLocalizationService : ILocalizationService
    {
        public static readonly ILocalizationService DefaultPortuguese =
            new InMemoryLocalizationService(LanguageCode.PortugueseBr);

        private readonly Dictionary<string, string> _ptBr = BuildPortuguese();
        private readonly Dictionary<string, string> _en = BuildEnglish();

        public LanguageCode CurrentLanguage { get; private set; }
        public event Action<LanguageCode> LanguageChanged;

        public InMemoryLocalizationService(LanguageCode initialLanguage = LanguageCode.PortugueseBr)
        {
            CurrentLanguage = Enum.IsDefined(typeof(LanguageCode), initialLanguage)
                ? initialLanguage
                : LanguageCode.PortugueseBr;
        }

        public void SetLanguage(LanguageCode language)
        {
            if (!Enum.IsDefined(typeof(LanguageCode), language) || CurrentLanguage == language)
            {
                return;
            }

            CurrentLanguage = language;
            LanguageChanged?.Invoke(CurrentLanguage);
        }

        public string Get(string key)
        {
            if (string.IsNullOrEmpty(key))
            {
                return string.Empty;
            }

            Dictionary<string, string> active = CurrentLanguage == LanguageCode.English ? _en : _ptBr;
            if (active.TryGetValue(key, out string localized))
            {
                return localized;
            }

            return _ptBr.TryGetValue(key, out string fallback) ? fallback : key;
        }

        public string Format(string key, params object[] args)
        {
            string pattern = Get(key);
            if (args == null || args.Length == 0)
            {
                return pattern;
            }

            try
            {
                return string.Format(CultureInfo.InvariantCulture, pattern, args);
            }
            catch (FormatException)
            {
                return pattern;
            }
        }

        private static Dictionary<string, string> BuildPortuguese()
        {
            return new Dictionary<string, string>(StringComparer.Ordinal)
            {
                [LocalizationKeys.JournalTriggerDefault] = "Di\u00e1rio",
                [LocalizationKeys.JournalTriggerFormat] = "Di\u00e1rio ({0}/{1})",
                [LocalizationKeys.JournalTitle] = "Di\u00e1rio de Campo",
                [LocalizationKeys.JournalOverallProgressFormat] = "Descobertos: {0}/{1} ({2}%)",
                [LocalizationKeys.JournalSetHeading] = "Cole\u00e7\u00e3o em Destaque",
                [LocalizationKeys.JournalSetProgressFormat] = "{0}: {1}/{2}",
                [LocalizationKeys.JournalSetProgressCompleteFormat] = "{0}: {1}/{2} (Completo!)",
                [LocalizationKeys.JournalTabAll] = "Todos",
                [LocalizationKeys.JournalTabBones] = "F\u00f3sseis",
                [LocalizationKeys.JournalTabPottery] = "Cer\u00e2micas",
                [LocalizationKeys.JournalTabRelics] = "Rel\u00edquias",
                [LocalizationKeys.JournalEmptyCategory] = "Nenhum artefato nesta categoria ainda.",
                [LocalizationKeys.JournalUnknownTitle] = "???",
                [LocalizationKeys.JournalUnknownDescription] = "Escave locais de explora\u00e7\u00e3o para descobrir este artefato.",
                [LocalizationKeys.JournalUnknownStatus] = "Ainda n\u00e3o descoberto",
                [LocalizationKeys.JournalDiscoveredCountFormat] = "Encontrados: {0}",
                [LocalizationKeys.JournalLockedBadge] = "Bloqueado",
                [LocalizationKeys.JournalNoItemSelected] = "Nenhum item selecionado",
                [LocalizationKeys.JournalCollectionFormat] = "Cole\u00e7\u00e3o: {0}",

                [LocalizationKeys.MapPanelTitle] = "Locais de Escava\u00e7\u00e3o",
                [LocalizationKeys.MapFilterAll] = "Todos",
                [LocalizationKeys.MapFilterCampaign] = "Campanha",
                [LocalizationKeys.MapFilterCustom] = "Meus Mapas",
                [LocalizationKeys.MapCampaignProgressFormat] = "Campanha: {0}/{1}",
                [LocalizationKeys.MapPrizeSingular] = "tesouro",
                [LocalizationKeys.MapPrizePlural] = "tesouros",
                [LocalizationKeys.MapMetaFormat] = "{0}x{1} \u2022 {2} {3}",
                [LocalizationKeys.MapKindCampaign] = "Campanha",
                [LocalizationKeys.MapKindCustom] = "Custom",
                [LocalizationKeys.MapBadgeCompletedFormat] = "{0} \u2022 Conclu\u00eddo",
                [LocalizationKeys.MapSelectedFooterFormat] = "Selecionado: {0}",
                [LocalizationKeys.MapNoneAvailableFooter] = "Nenhum mapa dispon\u00edvel",
                [LocalizationKeys.MapEmptyList] = "Nenhum mapa encontrado nesta aba.",
                [LocalizationKeys.MapEditButton] = "Editar",
                [LocalizationKeys.MapDeleteButton] = "Excluir",

                [LocalizationKeys.ProximityAllFound] = "Tudo encontrado!",
                [LocalizationKeys.ProximityNoSignal] = "Radar: Sem sinal",
                [LocalizationKeys.ProximityColdFormat] = "Radar: Frio ({0}m)",
                [LocalizationKeys.ProximityWarmFormat] = "Radar: Morno ({0}m)",
                [LocalizationKeys.ProximityHotFormat] = "Radar: Quente! ({0}m)",
                [LocalizationKeys.ProximityOnTarget] = "Radar: AQUI! Escave!",

                [LocalizationKeys.ShopTriggerFormat] = "Loja ({0})",
                [LocalizationKeys.ShopTitle] = "Loja do Acampamento",
                [LocalizationKeys.ShopBalanceFormat] = "Gemas: {0}",
                [LocalizationKeys.ShopLevelFormat] = "Nv. {0}/{1}",
                [LocalizationKeys.ShopBuyCostFormat] = "{0} Gemas",
                [LocalizationKeys.ShopBuyMax] = "M\u00e1ximo",
                [LocalizationKeys.ShopPurchaseSuccessFormat] = "Melhoria adquirida! N\u00edvel {0} (-{1} gemas).",
                [LocalizationKeys.ShopErrUnavailable] = "Melhoria indispon\u00edvel.",
                [LocalizationKeys.ShopErrMaxLevel] = "N\u00edvel m\u00e1ximo alcan\u00e7ado.",
                [LocalizationKeys.ShopErrInsufficientGems] = "Gemas insuficientes.",
                [LocalizationKeys.UpgradePickaxeName] = "Picareta Refor\u00e7ada",
                [LocalizationKeys.UpgradePickaxeDesc] = "Escava mais camadas de solo a cada golpe.",
                [LocalizationKeys.UpgradeSonarName] = "Radar Arqueol\u00f3gico",
                [LocalizationKeys.UpgradeSonarDesc] = "Aumenta o alcance do detector de artefatos.",
                [LocalizationKeys.UpgradeBootsName] = "Botas de Expedi\u00e7\u00e3o",
                [LocalizationKeys.UpgradeBootsDesc] = "Aumenta a velocidade de explora\u00e7\u00e3o pelo mapa.",
                [LocalizationKeys.EffectPickaxeSingle] = "1 camada/golpe",
                [LocalizationKeys.EffectPickaxePluralFormat] = "{0} camadas/golpe",
                [LocalizationKeys.EffectSonarFormat] = "Alcance: {0} tiles",
                [LocalizationKeys.EffectBootsFormat] = "Velocidade: {0}%",

                [LocalizationKeys.ModalMissingMapTitle] = "Construa um mapa!",
                [LocalizationKeys.ModalMissingMapBody] = "Voc\u00ea precisa de um mapa v\u00e1lido para jogar! V\u00e1 para a cena de cria\u00e7\u00e3o de mapa.",
                [LocalizationKeys.ModalMapCompleteTitle] = "Escava\u00e7\u00e3o Conclu\u00edda!",
                [LocalizationKeys.ModalMapCompleteBodyFormat] = "Voc\u00ea encontrou todos os {0} tesouros deste mapa!",
                [LocalizationKeys.ModalDiscoveryNewFormat] = "{0} (Novo!)",

                [LocalizationKeys.SettingsTrigger] = "Config",
                [LocalizationKeys.SettingsTitle] = "Configura\u00e7\u00f5es",
                [LocalizationKeys.SettingsLanguageLabel] = "Idioma",
                [LocalizationKeys.SettingsLanguagePtBr] = "Portugu\u00eas (BR)",
                [LocalizationKeys.SettingsLanguageEn] = "English",
                [LocalizationKeys.SettingsMuteLabel] = "Som Geral",
                [LocalizationKeys.SettingsMuteOn] = "Silenciado",
                [LocalizationKeys.SettingsMuteOff] = "Ativado",
                [LocalizationKeys.SettingsSfxVolumeLabel] = "Efeitos (SFX)",
                [LocalizationKeys.SettingsMusicVolumeLabel] = "M\u00fasica"
            };
        }

        private static Dictionary<string, string> BuildEnglish()
        {
            return new Dictionary<string, string>(StringComparer.Ordinal)
            {
                [LocalizationKeys.JournalTriggerDefault] = "Journal",
                [LocalizationKeys.JournalTriggerFormat] = "Journal ({0}/{1})",
                [LocalizationKeys.JournalTitle] = "Field Journal",
                [LocalizationKeys.JournalOverallProgressFormat] = "Discovered: {0}/{1} ({2}%)",
                [LocalizationKeys.JournalSetHeading] = "Featured Collection",
                [LocalizationKeys.JournalSetProgressFormat] = "{0}: {1}/{2}",
                [LocalizationKeys.JournalSetProgressCompleteFormat] = "{0}: {1}/{2} (Complete!)",
                [LocalizationKeys.JournalTabAll] = "All",
                [LocalizationKeys.JournalTabBones] = "Fossils",
                [LocalizationKeys.JournalTabPottery] = "Pottery",
                [LocalizationKeys.JournalTabRelics] = "Relics",
                [LocalizationKeys.JournalEmptyCategory] = "No artifacts in this category yet.",
                [LocalizationKeys.JournalUnknownTitle] = "???",
                [LocalizationKeys.JournalUnknownDescription] = "Excavate dig sites to discover this artifact.",
                [LocalizationKeys.JournalUnknownStatus] = "Not discovered yet",
                [LocalizationKeys.JournalDiscoveredCountFormat] = "Found: {0}",
                [LocalizationKeys.JournalLockedBadge] = "Locked",
                [LocalizationKeys.JournalNoItemSelected] = "No item selected",
                [LocalizationKeys.JournalCollectionFormat] = "Collection: {0}",

                [LocalizationKeys.MapPanelTitle] = "Dig Sites",
                [LocalizationKeys.MapFilterAll] = "All",
                [LocalizationKeys.MapFilterCampaign] = "Campaign",
                [LocalizationKeys.MapFilterCustom] = "My Maps",
                [LocalizationKeys.MapCampaignProgressFormat] = "Campaign: {0}/{1}",
                [LocalizationKeys.MapPrizeSingular] = "treasure",
                [LocalizationKeys.MapPrizePlural] = "treasures",
                [LocalizationKeys.MapMetaFormat] = "{0}x{1} \u2022 {2} {3}",
                [LocalizationKeys.MapKindCampaign] = "Campaign",
                [LocalizationKeys.MapKindCustom] = "Custom",
                [LocalizationKeys.MapBadgeCompletedFormat] = "{0} \u2022 Completed",
                [LocalizationKeys.MapSelectedFooterFormat] = "Selected: {0}",
                [LocalizationKeys.MapNoneAvailableFooter] = "No maps available",
                [LocalizationKeys.MapEmptyList] = "No maps found in this tab.",
                [LocalizationKeys.MapEditButton] = "Edit",
                [LocalizationKeys.MapDeleteButton] = "Delete",

                [LocalizationKeys.ProximityAllFound] = "All found!",
                [LocalizationKeys.ProximityNoSignal] = "Sonar: No signal",
                [LocalizationKeys.ProximityColdFormat] = "Sonar: Cold ({0}m)",
                [LocalizationKeys.ProximityWarmFormat] = "Sonar: Warm ({0}m)",
                [LocalizationKeys.ProximityHotFormat] = "Sonar: Hot! ({0}m)",
                [LocalizationKeys.ProximityOnTarget] = "Sonar: HERE! Dig!",

                [LocalizationKeys.ShopTriggerFormat] = "Shop ({0})",
                [LocalizationKeys.ShopTitle] = "Camp Shop",
                [LocalizationKeys.ShopBalanceFormat] = "Gems: {0}",
                [LocalizationKeys.ShopLevelFormat] = "Lv. {0}/{1}",
                [LocalizationKeys.ShopBuyCostFormat] = "{0} Gems",
                [LocalizationKeys.ShopBuyMax] = "Maxed",
                [LocalizationKeys.ShopPurchaseSuccessFormat] = "Upgrade purchased! Level {0} (-{1} gems).",
                [LocalizationKeys.ShopErrUnavailable] = "Upgrade unavailable.",
                [LocalizationKeys.ShopErrMaxLevel] = "Max level reached.",
                [LocalizationKeys.ShopErrInsufficientGems] = "Not enough gems.",
                [LocalizationKeys.UpgradePickaxeName] = "Reinforced Pickaxe",
                [LocalizationKeys.UpgradePickaxeDesc] = "Digs more soil layers per swing.",
                [LocalizationKeys.UpgradeSonarName] = "Archaeology Sonar",
                [LocalizationKeys.UpgradeSonarDesc] = "Increases buried artifact detection range.",
                [LocalizationKeys.UpgradeBootsName] = "Expedition Boots",
                [LocalizationKeys.UpgradeBootsDesc] = "Increases exploration movement speed.",
                [LocalizationKeys.EffectPickaxeSingle] = "1 layer/hit",
                [LocalizationKeys.EffectPickaxePluralFormat] = "{0} layers/hit",
                [LocalizationKeys.EffectSonarFormat] = "Range: {0} tiles",
                [LocalizationKeys.EffectBootsFormat] = "Speed: {0}%",

                [LocalizationKeys.ModalMissingMapTitle] = "Build a map!",
                [LocalizationKeys.ModalMissingMapBody] = "You need a valid map to play! Head to the map editor scene.",
                [LocalizationKeys.ModalMapCompleteTitle] = "Excavation Complete!",
                [LocalizationKeys.ModalMapCompleteBodyFormat] = "You found all {0} treasures on this map!",
                [LocalizationKeys.ModalDiscoveryNewFormat] = "{0} (New!)",

                [LocalizationKeys.SettingsTrigger] = "Settings",
                [LocalizationKeys.SettingsTitle] = "Settings",
                [LocalizationKeys.SettingsLanguageLabel] = "Language",
                [LocalizationKeys.SettingsLanguagePtBr] = "Portugu\u00eas (BR)",
                [LocalizationKeys.SettingsLanguageEn] = "English",
                [LocalizationKeys.SettingsMuteLabel] = "Master Audio",
                [LocalizationKeys.SettingsMuteOn] = "Muted",
                [LocalizationKeys.SettingsMuteOff] = "Active",
                [LocalizationKeys.SettingsSfxVolumeLabel] = "Sound Effects",
                [LocalizationKeys.SettingsMusicVolumeLabel] = "Music"
            };
        }
    }
}

