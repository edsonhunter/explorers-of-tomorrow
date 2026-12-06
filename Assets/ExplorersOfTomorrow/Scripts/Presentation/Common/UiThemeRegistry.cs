using UnityEngine;

namespace ExplorersOfTomorrow.Presentation.Common
{
    /// <summary>
    /// Holds the active explicitly serialized <see cref="UiThemeSO"/> without relying on Resources.Load.
    /// </summary>
    public static class UiThemeRegistry
    {
        public static UiThemeSO Current { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStaticState()
        {
            Current = null;
        }

        public static void Register(UiThemeSO theme)
        {
            if (theme != null)
            {
                Current = theme;
            }
        }

        public static UiThemeSO Resolve(UiThemeSO explicitTheme)
        {
            if (explicitTheme != null)
            {
                Current = explicitTheme;
                return explicitTheme;
            }

            return Current;
        }

        public static void ResetForTests()
        {
            Current = null;
        }
    }
}

