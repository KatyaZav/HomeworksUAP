using Assets._Project.Develop.Runtime.Infrastructure.SceneManagement;

namespace Assets._Project.Develop.Runtime.App.Navigation
{
    public sealed class GameNavigation
    {
        private const string MAIN_MENU_SCENE = "MainMenu";
        private const string GAMEPLAY_SCENE = "Gameplay";

        private readonly ISceneLoader _sceneLoader;

        public GameNavigation(ISceneLoader sceneLoader)
        {
            _sceneLoader = sceneLoader;
        }

        public void OpenMainMenu() => _sceneLoader.Load(MAIN_MENU_SCENE);
        public void OpenGameplay() => _sceneLoader.Load(GAMEPLAY_SCENE);
    }
}
