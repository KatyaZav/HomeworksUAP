using Assets._Project.Develop.Runtime.Gameplay.Features.Holes;
using Assets._Project.Develop.Runtime.Gameplay.Features.Moles;
using Assets._Project.Develop.Runtime.Gameplay.Features.Timer;
using System.Collections.Generic;
using VContainer;
using VContainer.Unity;
using Assets._Project.Develop.Runtime.Gameplay.Features.Input;

namespace _Project.Develop.Runtime.Assets._Project.Develop.Runtime.App.Gameplay
{
    public class GameplayLifeTimeScope : LifetimeScope
    {
        protected override void Configure(IContainerBuilder builder)
        {
            builder.Register<MoleFabric>(Lifetime.Singleton);
            builder.Register<MoleGeneratorSystem>(Lifetime.Singleton);
            builder.Register<TimerService>(Lifetime.Transient);

            builder.RegisterEntryPoint<GameplayBootstrap>();

            InitializeHolesSystems(builder);

            builder.Register<InputButtonPressedService>(Lifetime.Singleton);
            builder.Register<TouchingSystem>(Lifetime.Singleton);
        }

        private void InitializeHolesSystems(IContainerBuilder builder)
        {
            builder.Register<HolesHolder>(Lifetime.Singleton).WithParameter(
                new List<Hole>()
                {
                    new Hole(1),
                    new Hole(2),
                    new Hole(3),
                    new Hole(4),
                    new Hole(5),
                    new Hole(6),
                    new Hole(7),
                    new Hole(8),
                    new Hole(9),
                });
        }
    }
}
