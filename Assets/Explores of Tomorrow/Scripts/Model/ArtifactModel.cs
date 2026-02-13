using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Serialization;
using Explores_of_Tomorrow.Domain;
using Explores_of_Tomorrow.Domain.Interfaces;

namespace Explores_of_Tomorrow.Scripts.Model
{
    [Serializable]
    public class ArtifactModel
    {
        public int Id;
        public string Name;
        public ArtifactType Type;
        public string Desc;
    }

    [Serializable]
    public class ArtifactJsonContainer
    {
        public List<ArtifactModel> Artifacts = new List<ArtifactModel>();
    }

    public static class ArtifactSaveLoad
    {
        public static ArtifactJsonContainer CreateArtifactContainer(List<Artifact> artifacts)
        {
            var artifactModels = artifacts.Select(CreateArtifact).ToList();

            return new ArtifactJsonContainer
            {
                Artifacts =  artifactModels
            };
        }

        public static ArtifactModel CreateArtifact(Artifact artifact)
        {
            return new ArtifactModel()
            {
                Id = artifact.Id,
                Name = artifact.Name,
                Type = artifact.Type,
                Desc = artifact.Description
            };
        }
    }
}