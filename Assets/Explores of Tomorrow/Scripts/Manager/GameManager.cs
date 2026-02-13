using System;
using System.Collections.Generic;
using Explores_of_Tomorrow.Domain.Interfaces;
using Explores_of_Tomorrow.Service.Artifact;
using Explores_of_Tomorrow.Service.Interface;
using Explores_of_Tomorrow.Utils;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Explores_of_Tomorrow.Scripts.Manager
{
    public class GameManager : MonoBehaviour
    {
        private IArtifactService ArtifactService { get; set; }
        private IPlayerService PlayerService { get; set; }
        
        private void Awake()
        {
            ArtifactService = new ArtifactService();
            ArtifactService.StartService();
            
            PlayerService = new PlayerService();
            PlayerService.StartService();
            
            DontDestroyOnLoad(this);
        }

        private void Start()
        {
            SceneManager.LoadScene("Home");
        }

        public IPlayer GetPlayer()
        {
            return PlayerService.Player;
        }

        public IList<IArtifact> LoadArtifacts()
        {
            return ArtifactService.Artifacts;
        }
    }
}