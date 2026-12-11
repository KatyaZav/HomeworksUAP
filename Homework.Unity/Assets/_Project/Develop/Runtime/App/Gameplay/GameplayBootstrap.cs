using Assets._Project.Develop.Runtime.Gameplay.Features.Holes;
using UnityEngine;
using VContainer.Unity;

namespace _Project.Develop.Runtime.Assets._Project.Develop.Runtime.App.Gameplay
{
    public sealed class GameplayBootstrap : IStartable
    {
        private MoleGeneratorSystem _generator;

        public GameplayBootstrap(MoleGeneratorSystem generator)
        {
            _generator = generator;
        }

        public void Start()
        {
            Debug.Log("Gameplay opened");

            _generator.Activate();
        }
    }
}
