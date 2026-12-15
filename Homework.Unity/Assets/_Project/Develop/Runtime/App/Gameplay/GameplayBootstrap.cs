using Assets._Project.Develop.Runtime.Gameplay.Features.Holes;
using Assets._Project.Develop.Runtime.Gameplay.Features.Input;
using UnityEngine;
using VContainer.Unity;

namespace _Project.Develop.Runtime.Assets._Project.Develop.Runtime.App.Gameplay
{
    public sealed class GameplayBootstrap : IStartable
    {
        private MoleGeneratorSystem _generator;
        private InputButtonPressedService _buttonPressedService;
        private TouchingSystem _touchingSystem;

        public GameplayBootstrap(MoleGeneratorSystem generator, InputButtonPressedService buttonPressedService, TouchingSystem touchingSystem)
        {
            _generator = generator;
            _buttonPressedService = buttonPressedService;
            _touchingSystem = touchingSystem;
        }

        public void Start()
        {
            Debug.Log("Gameplay opened");

            _generator.Activate();
            _buttonPressedService.Initialize();
            _touchingSystem.Initialize();
        }
    }
}
