using _Project.Develop.Runtime.App.Navigation;
using _Project.Develop.Runtime.Infrastructure.ConfigsService;
using _Project.Develop.Runtime.Infrastructure.ConfigsService.ConfigLoader;
using _Project.Develop.Runtime.Meta.Features.Economy;
using Assets._Project.Develop.Runtime.App.Navigation;
using Assets._Project.Develop.Runtime.Infrastructure.ApplicationStatus;
using Assets._Project.Develop.Runtime.Infrastructure.SceneManagement;
using Assets._Project.Develop.Runtime.Meta.Features.Progress;
using Assets._Project.Develop.Runtime.Utils;
using System;
using System.Collections.Generic;
using VContainer;
using VContainer.Unity;

namespace Assets._Project.Develop.Runtime.App.Root
{
    public class RootLifeTimeScope : LifetimeScope
    {
        protected override void Configure(IContainerBuilder builder)
        {
            InstallSceneLoading(builder);
            InstallNavigation(builder);
            InstallConfigs(builder);
            InstallMeta(builder);
            InstallApplicationStatus(builder);
            InstallCoroutinePerformer(builder);
        }

        private void InstallCoroutinePerformer(IContainerBuilder builder)
        {
            builder.RegisterComponentOnNewGameObject<CoroutinePerformer>(Lifetime.Singleton)
                .DontDestroyOnLoad()
                .As<ICoroutinePerformer>();
        }

        private void InstallApplicationStatus(IContainerBuilder builder)
        {
            builder.RegisterComponentOnNewGameObject<ApplicationLifeCycleNotifier>(Lifetime.Singleton)
                .DontDestroyOnLoad()
                .As<IApplicationLifeCycleListener>();
        }

        private void InstallMeta(IContainerBuilder builder)
        {
            builder.Register<WalletService>(Lifetime.Singleton);
            builder.Register<PlayerProgressService>(Lifetime.Singleton);
        }

        private void InstallConfigs(IContainerBuilder builder)
        {
            builder.Register<ConfigsProviderService>(Lifetime.Singleton);

            builder.Register<IConfigLoader, ResourcesConfigLoader>(Lifetime.Singleton)
                .WithParameter<IReadOnlyDictionary<Type, string>>(
                new Dictionary<Type, string>
                {
                    [typeof(GameNavigationConfig)] = "Configs/GameNavigationConfig",
                });
        }

        private void InstallNavigation(IContainerBuilder builder)
        {
            builder.Register<GameNavigation>(Lifetime.Singleton);
        }

        private void InstallSceneLoading(IContainerBuilder builder)
        {
            builder.Register<ISceneLoader, BuildInSceneLoader>(Lifetime.Singleton);
        }
    }
}
