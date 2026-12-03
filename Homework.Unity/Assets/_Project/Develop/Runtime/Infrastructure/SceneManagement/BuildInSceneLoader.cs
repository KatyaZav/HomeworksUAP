using UnityEngine.SceneManagement;

namespace Assets._Project.Develop.Runtime.Infrastructure.SceneManagement
{
    public sealed class BuildInSceneLoader : ISceneLoader
    {
        public void Load(string sceneKey)
        {
            SceneManager.LoadScene(sceneKey);
        }
    }
}
