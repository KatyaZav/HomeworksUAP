using Assets._Project.Develop.Runtime.App.Navigation;
using System;
using UnityEngine;
using VContainer.Unity;

namespace Assets._Project.Develop.Runtime.App.Bootstrap
{
    public sealed class AppBootstrap : IStartable
    {
        private const int TARGET_FRAME_RATE = 60;

        private readonly GameNavigation _navigation;

        public AppBootstrap(GameNavigation navigation)
        {
            _navigation = navigation;
        }

        public void Start()
        {
            SetupApp();

            _navigation.OpenMainMenu();
        }

        private void SetupApp()
        {
            Application.targetFrameRate = TARGET_FRAME_RATE;
            QualitySettings.vSyncCount = 0;
        }
    }
}
