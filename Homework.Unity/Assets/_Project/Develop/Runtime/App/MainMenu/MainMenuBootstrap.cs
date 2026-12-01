using UnityEngine;
using VContainer.Unity;

namespace _Project.Develop.Runtime.Assets._Project.Develop.Runtime.App.MainMenu
{
    public sealed class MainMenuBootstrap : IStartable
    {
        public void Start()
        {
            Debug.Log("MainMenu is opened");
        }
    }
}
