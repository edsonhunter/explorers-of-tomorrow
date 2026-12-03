using System;

namespace ExplorersOfTomorrow.Application.Dtos
{
    /// <summary>
    /// Serializable upgrade track level entry stored inside <see cref="PlayerProgressDto"/>.
    /// </summary>
    [Serializable]
    public sealed class UpgradeLevelDto
    {
        public int UpgradeType;
        public int Level;
    }
}

