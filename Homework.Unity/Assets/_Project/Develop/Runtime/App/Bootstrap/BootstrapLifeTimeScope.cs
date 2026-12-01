using Assets._Project.Develop.Runtime.App.Bootstrap;
using VContainer;
using VContainer.Unity;

namespace _Project.Develop.Runtime.Assets._Project.Develop.Runtime.App.Bootstrap
{
    public class BootstrapLifeTimeScope : LifetimeScope
    {
        protected override void Configure(IContainerBuilder builder)
        {
            builder.RegisterEntryPoint<AppBootstrap>();
        }
    }
}
