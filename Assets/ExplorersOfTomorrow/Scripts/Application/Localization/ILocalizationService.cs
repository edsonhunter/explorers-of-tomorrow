using System;

namespace ExplorersOfTomorrow.Application.Localization
{
    /// <summary>
    /// Abstraction for localized UI string lookup and runtime language switching.
    /// </summary>
    public interface ILocalizationService
    {
        LanguageCode CurrentLanguage { get; }
        event Action<LanguageCode> LanguageChanged;
        void SetLanguage(LanguageCode language);
        string Get(string key);
        string Format(string key, params object[] args);
    }
}

