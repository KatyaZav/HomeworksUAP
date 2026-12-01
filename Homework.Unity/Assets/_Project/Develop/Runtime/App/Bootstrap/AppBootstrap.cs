using System;
using UnityEngine;
using VContainer.Unity;

namespace Assets._Project.Develop.Runtime.App.Bootstrap
{
    public sealed class AppBootstrap : IStartable
    {
        private const int TARGET_FRAME_RATE = 60;

        public void Start()
        {
            SetupApp();
            Debug.Log("Приложение запущено");
        }

        private void SetupApp()
        {
            Application.targetFrameRate = TARGET_FRAME_RATE;
            QualitySettings.vSyncCount = 0;
        }
    }
}
