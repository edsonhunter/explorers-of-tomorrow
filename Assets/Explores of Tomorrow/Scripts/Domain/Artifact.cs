using System;
using Explores_of_Tomorrow.Domain.Interfaces;

namespace Explores_of_Tomorrow.Domain
{
    public class Artifact : IArtifact
    {
        public int Id { get; private set; }
        public ArtifactType Type { get; private set; }
        public string Name { get; private set; }
        public string Description { get; private set; }
        public bool Placed { get; private set; }
        
        public Artifact(int id, ArtifactType type, string name, string description)
        {
            Id = id;
            Type = type;
            Name = name;
            Description = description;
        }
        
        public void PlaceArtifact()
        {
            if (Placed)
            {
                throw new InvalidOperationException();
            }
            
            Placed = true;
        }
    }
}