using System;
using UnityEngine.InputSystem;
using VContainer.Unity;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.Input
{
    public class InputButtonPressedService : IDisposable, IInitializable
    {
        public event Action<int> KeyPressed;

        private InputAction _numberAction;

        public void Dispose()
        {
            _numberAction.performed -= OnNumberPressed;
            _numberAction.Disable();
        }

        public void Initialize()
        {
            if (Keyboard.current == null)
                throw new System.InvalidOperationException("Where ara no keaboard");

            _numberAction = new InputAction("NumberKeys", InputActionType.Button);

            for (int i = 1; i <= 9; i++)
            {
                _numberAction.AddBinding($"<Keyboard>/{i}");
            }

            _numberAction.performed += OnNumberPressed;
            _numberAction.Enable();
        }

        private void OnNumberPressed(InputAction.CallbackContext context)
        {
            if (int.TryParse(context.control.name, out int pressedNumber))
            {
                KeyPressed?.Invoke(pressedNumber);
            }
        }

    }
}
