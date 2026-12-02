namespace ExplorersOfTomorrow.Application.Ports
{
    /// <summary>
    /// Abstraction for transitioning between game scenes.
    /// </summary>
    public interface ISceneLoader
    {
        void LoadScene(SceneId sceneId);
    }
}

