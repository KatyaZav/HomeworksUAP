using UnityEngine;
using VContainer.Unity;
using UnityEngine.InputSystem;
using System;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.Input
{
    public class InputButtonPressedService : ITickable
    {
        public event Action<Key> KeyPressed;

        public void Tick()
        {
            if (Keyboard.current == null) return;

        }
    }
}
