using System;
using System.Collections.Generic;
using Explores_of_Tomorrow.Domain.Interfaces;
using Explores_of_Tomorrow.Scripts.Model;
using Explores_of_Tomorrow.Service.Interface;
using Explores_of_Tomorrow.Utils;
using UnityEngine;

namespace Explores_of_Tomorrow.Service.Artifact
{
    public class ArtifactService : IArtifactService
    {
        public IList<IArtifact> Artifacts { get; private set; }

        public void StartService()
        {
            InitializeArtifacts();
            LoadArtifacts();
        }

        private void InitializeArtifacts()
        {
            SerializationUtil.Save("artifacts",ArtifactSaveLoad.CreateArtifactContainer(
                new List<Domain.Artifact>
                {
                    new Domain.Artifact(
                        0,
                        ArtifactType.Bone,
                        "Femur",
                        "Você sabia que um Tiranossauro pode correr 40km por hora?"),
                    new Domain.Artifact(
                        1,
                        ArtifactType.Bone,
                        "Cranio",
                        "A potencia da mordida de um Tiranossauro é de 12.800lbs. A maior de todo o reino animal"),
                    new Domain.Artifact(
                        2,
                        ArtifactType.Bone,
                        "Pelvis",
                        "Para sustentas o enorme corpo seus ossos precisavam ser bem fortes."),
                    new Domain.Artifact(
                        3,
                        ArtifactType.Bone,
                        "Cauda",
                        "A cauda servia para equilibrio desse enorme animal."),
                    new Domain.Artifact(
                        0,
                        ArtifactType.Relic,
                        "Gema",
                        "Essa pedra preciosa deve valer alguma coisa"),
                }));
        }

        private void LoadArtifacts()
        {
            ArtifactJsonContainer artifactJsonContainer = SerializationUtil.Load<ArtifactJsonContainer>("artifacts");
            Artifacts = new List<IArtifact>();
            foreach (var artifactModel in artifactJsonContainer.Artifacts)
            {
                Artifacts.Add(new Domain.Artifact(artifactModel.Id, artifactModel.Type, artifactModel.Name, artifactModel.Desc));
            }
        }
    }
}