using System;
using System.Collections;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.Timer
{
    public class TimerService 
    {
        public event Action Finished;

        private MonoBehaviour _root;
        private int _time;

        private Coroutine _coroutine;

        public TimerService(MonoBehaviour root, int time)
        {
            _root = root;
            _time = time;
        }

        public void StartTimer()
            => _coroutine = _root.StartCoroutine(Timer());

        public void StopTimer()
        {
            if (_coroutine != null)
                _root.StopCoroutine(_coroutine);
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
