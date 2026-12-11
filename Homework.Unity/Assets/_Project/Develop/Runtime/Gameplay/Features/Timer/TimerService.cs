using Assets._Project.Develop.Runtime.Utils;
using System;
using System.Collections;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.Timer
{
    public class TimerService : IDisposable
    {
        public event Action Finished;

        private ICoroutinePerformer _performer;
        private int _time;

        private Coroutine _coroutine;

        public TimerService(ICoroutinePerformer root)
        {
            _performer = root;
        }

        public void Dispose()
        {
            Stop();
        }

        public void Start()
        {
            if (_time == 0)
                throw new System.ArgumentException("Not set time to timer");

            _coroutine = _performer.StartPerform(Timer());
        }

        public void Stop()
        {
            if (_coroutine != null)
                _performer.StopPerform(_coroutine);
        }

        public void SetTime(int time) => _time = time;

        private IEnumerator Timer()
        {
            float currentTime = _time;

            while (currentTime> 0)
            {
                currentTime -= Time.deltaTime;
                yield return null;
            }

            Finished?.Invoke();
        }
    }
}
