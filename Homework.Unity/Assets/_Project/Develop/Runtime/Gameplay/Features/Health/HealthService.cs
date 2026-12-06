using _Project.Develop.Runtime.Utils.Reactive;
using System;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.Health
{
    public class HealthService 
    {
        public event Action Died;

        private ReactiveVariable<int> _health;
        private bool _died;

        public HealthService(ReactiveVariable<int> health)
        {
            _health = health;
        }

        public IReadOnlyVariable<int> Health => _health;

        public bool IsEnoughtTo(int health)
            => Health.Value - health >= 0;

        public void Remove(int health)
        {
            if (_died)
                return;

            if (IsEnoughtTo(health))
                _health.Value -= health;
            else 
                _health.Value = 0;
            
            if (Health.Value == 0)
            {
                _died = true;
                Died?.Invoke();
            }
        }
    }
}
