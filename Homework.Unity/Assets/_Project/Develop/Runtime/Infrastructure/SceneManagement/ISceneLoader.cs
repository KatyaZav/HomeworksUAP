using UnityEngine;

namespace Assets._Project.Develop.Runtime.Infrastructure.SceneManagement
{
    public interface ISceneLoader 
    {
        void Load(string sceneKey);
    }
}
