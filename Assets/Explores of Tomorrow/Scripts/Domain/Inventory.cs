using System;
using System.Collections.Generic;
using Explores_of_Tomorrow.Domain.Interfaces;
using UnityEngine.XR;

namespace Explores_of_Tomorrow.Domain
{
    public class Inventory : IInventory
    {
        public IList<IArtifact> ArtifactsCollected { get; }
        
        public int BonesCount { get;  private set; }
        public int GemsBalance { get; private set; }

        public void AddBones(int amount)
        {
            if (amount < 0)
            {
                throw new InvalidOperationException();
            }

            BonesCount += amount;
        }

        public void AddGems(int amount)
        {
            if (amount < 0)
            {
                throw new InvalidOperationException();
            }

            GemsBalance += amount;
        }

        public void SpentGems(int amount)
        {
            if (amount > GemsBalance)
            {
                throw new InvalidOperationException();
            }

            GemsBalance -= amount;
        }
    }
}