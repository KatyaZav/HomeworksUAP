using _Project.Develop.Runtime.Utils.Reactive;
using Assets._Project.Develop.Runtime.Gameplay.Features.Health;
using Assets._Project.Develop.Runtime.Gameplay.Features.Timer;
using System;
using System.Collections.Generic;
using VContainer;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.Moles
{
    public class MoleFabric 
    {
        private readonly IObjectResolver _resolver;

        private List<Mole> _moles;

        public MoleFabric(IObjectResolver resolver)
        {
            _resolver = resolver;
        }

        public Mole CreateMole()
        {
            int healthVarible = 1;
            int timerVarible = 4;

            ReactiveVariable<int> healthReactive = new ReactiveVariable<int>(healthVarible);
            HealthService health = new HealthService(healthReactive);

            TimerService timer = _resolver.Resolve<TimerService>();
            timer.SetTime(timerVarible);

            Mole mole = new Mole(health, timer);
            return mole;
        }
    }
}
