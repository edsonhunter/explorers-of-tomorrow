using System;
using ExplorersOfTomorrow.Application.Ports;
using UnityEngine.SceneManagement;

namespace ExplorersOfTomorrow.Infrastructure.Navigation
{
    /// <summary>
    /// Unity <see cref="SceneManager"/> adapter mapping strongly typed <see cref="SceneId"/> values to scene names.
    /// </summary>
    public sealed class UnitySceneLoader : ISceneLoader
    {
        public static string GetSceneName(SceneId sceneId)
        {
            switch (sceneId)
            {
                case SceneId.Loader:
                    return "Loader";
                case SceneId.Home:
                    return "Home";
                case SceneId.MapSelection:
                    return "MapSelection";
                case SceneId.GamePlay:
                    return "GamePlay";
                case SceneId.CreateMap:
                    return "CreateMap";
                default:
                    throw new ArgumentOutOfRangeException(nameof(sceneId), sceneId, "Unsupported scene id.");
            }
        }

        public void LoadScene(SceneId sceneId)
        {
            SceneManager.LoadScene(GetSceneName(sceneId));
        }
    }
}

