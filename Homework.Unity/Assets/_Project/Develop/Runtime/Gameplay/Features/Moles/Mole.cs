using _Project.Develop.Runtime.Utils.Reactive;
using Assets._Project.Develop.Runtime.Gameplay.Features.Health;
using Assets._Project.Develop.Runtime.Gameplay.Features.Timer;
using System;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.Moles
{
    public class Mole : IDisposable
    {
        public event Action Died;
        public event Action Disappear;

        private HealthService _health;
        private TimerService _timer;

        public Mole(HealthService health, TimerService timer)
        {
            _health = health;
            _timer = timer;

            _timer.Finished += OnDisappear;
            _health.Died += OnDied;
        }

        public IReadOnlyVariable<int> Health => _health.Health;

        public void Dispose()
        {
            _health.Died -= OnDied;
            _timer.Finished -= OnDisappear;

            _timer.StopTimer();
        }

        public void Touched(int health)
            => _health.Remove(health);

        public void Activate()
        {
            _timer.StartTimer();
        }

        private void Destroy()
        {
            _timer.StopTimer();
        }

        private void OnDied()
        {
            Died?.Invoke();
            Destroy();
        }

        private void OnDisappear()
        {
            Disappear?.Invoke();
            Destroy();
        }
    }
}
