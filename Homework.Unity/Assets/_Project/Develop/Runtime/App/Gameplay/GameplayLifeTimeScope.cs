using Assets._Project.Develop.Runtime.Gameplay.Features.Holes;
using VContainer;
using VContainer.Unity;

namespace _Project.Develop.Runtime.Assets._Project.Develop.Runtime.App.Gameplay
{
    public class GameplayLifeTimeScope : LifetimeScope
    {
        protected override void Configure(IContainerBuilder builder)
        {
            builder.Register<HolesHolder>(Lifetime.Singleton);
        }
    }
}
