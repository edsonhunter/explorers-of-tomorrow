using System.Collections.Generic;

namespace Explores_of_Tomorrow.Domain.Interfaces
{
    public interface IInventory
    {
        IList<IArtifact> ArtifactsCollected { get; }
        
        int BonesCount { get; }
        int GemsBalance { get; }

        void AddBones(int amount);
        void AddGems(int amount);
        void SpentGems(int amount);
    }
}