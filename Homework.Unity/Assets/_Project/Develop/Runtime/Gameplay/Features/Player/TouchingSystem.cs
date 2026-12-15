using Assets._Project.Develop.Runtime.Gameplay.Features.Input;
using System;
using VContainer.Unity;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.Holes
{
    public class TouchingSystem : IDisposable, IInitializable
    {
        private readonly InputButtonPressedService _inputButtonPressedService;
        private HolesHolder _holesHolder;

        private int _damage = 1;

        public TouchingSystem(InputButtonPressedService inputButtonPressedService, 
            HolesHolder holesHolder)
        {
            _inputButtonPressedService = inputButtonPressedService;
            _holesHolder = holesHolder;
        }

        public void Initialize()
        {
            _inputButtonPressedService.KeyPressed += OnKeyPressed;
        }

        public void Dispose()
        {
            _inputButtonPressedService.KeyPressed -= OnKeyPressed;
        }

        private void OnKeyPressed(int key)
        {
            if (key < 1 || key > 9)
                throw new ArgumentException("Wrong key getted");

            _holesHolder.TouchedHoleWithID(key, _damage);
        }
    }
}
