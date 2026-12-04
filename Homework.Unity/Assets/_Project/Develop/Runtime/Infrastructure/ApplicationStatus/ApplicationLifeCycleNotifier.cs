using System;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Infrastructure.ApplicationStatus
{
    public class ApplicationLifeCycleNotifier : MonoBehaviour, IApplicationLifeCycleListener
    {
        public event Action<bool> AplicationPaused;
        public event Action<bool> AplicationFocusChanged;
        public event Action AplicationQuit;

        private void OnApplicationPause(bool pause)
            => AplicationPaused?.Invoke(pause);

        private void OnApplicationFocus(bool focus)
            => AplicationFocusChanged?.Invoke(focus);

        private void OnApplicationQuit()
            => AplicationQuit?.Invoke();
    }
}
