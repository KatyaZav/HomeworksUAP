using System;

namespace Assets._Project.Develop.Runtime.Infrastructure.ApplicationStatus
{
    public interface IApplicationLifeCycleListener
    {
        event Action<bool> AplicationPaused;
        event Action<bool> AplicationFocusChanged;
        event Action AplicationQuit;
    }
}
