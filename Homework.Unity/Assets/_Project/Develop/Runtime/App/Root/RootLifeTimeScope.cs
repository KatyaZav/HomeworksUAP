using Assets._Project.Develop.Runtime.App.Navigation;
using Assets._Project.Develop.Runtime.Infrastructure.SceneManagement;
using VContainer;
using VContainer.Unity;

namespace Assets._Project.Develop.Runtime.App.Root
{
    public class RootLifeTimeScope : LifetimeScope
    {
        protected override void Configure(IContainerBuilder builder)
        {
            builder.Register<ISceneLoader, BuildInSceneLoader>(Lifetime.Singleton);
            builder.Register<GameNavigation>(Lifetime.Singleton);
        }
    }
}
