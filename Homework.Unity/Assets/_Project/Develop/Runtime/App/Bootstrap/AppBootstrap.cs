using _Project.Develop.Runtime.Infrastructure.ConfigsService;
using Assets._Project.Develop.Runtime.App.Navigation;
using UnityEngine;
using VContainer.Unity;

namespace Assets._Project.Develop.Runtime.App.Bootstrap
{
    public sealed class AppBootstrap : IStartable
    {
        private const int TARGET_FRAME_RATE = 60;

        private readonly GameNavigation _navigation;
        private readonly ConfigsProviderService _configsProviderService;

        public AppBootstrap(GameNavigation navigation,
            ConfigsProviderService configsProviderService)
        {
            _navigation = navigation;
            _configsProviderService = configsProviderService;
        }

        public void Start()
        {
            SetupApp();

            _configsProviderService.Load();

            _navigation.OpenGameplay();
        }

        private void SetupApp()
        {
            Application.targetFrameRate = TARGET_FRAME_RATE;
            QualitySettings.vSyncCount = 0;
        }
    }
}
