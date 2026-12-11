using Assets._Project.Develop.Runtime.Gameplay.Features.Moles;
using Assets._Project.Develop.Runtime.Gameplay.Features.Timer;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

using Random = UnityEngine.Random;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.Holes
{
    public class MoleGeneratorSystem : IDisposable
    {
        private readonly HolesHolder _holder;
        
        private MoleFabric _fabric;
        private TimerService _timer;

        public MoleGeneratorSystem(HolesHolder holder, MoleFabric fabric, TimerService timer)
        {
            _holder = holder;
            _fabric = fabric;
            _timer = timer;

            _timer.Finished += OnTimerFinished;
        }

        public void Activate()
        {
            int time = 3;

            _timer.SetTime(time);
            _timer.Start();
        }

        public void Dispose()
        {
            _timer.Finished -= OnTimerFinished;
        }

        private void OnTimerFinished()
        {
            int index = GetRandomEmptyHole();
            GenerateMoleIn(index);

            _timer.Start();
        }

        private void GenerateMoleIn(int index)
        {
            Mole mole = _fabric.CreateMole();
            _holder.AddMoleTo(index, mole);
            mole.Activate();
        }

        private int GetRandomEmptyHole()
        {
            List<Hole> holes = _holder.Holes
                .Where(hole => hole.isEmpty == true)
                .ToList();

            if (holes == null || holes.Count == 0)
                throw new ArgumentException("There are no empty holes");

            return holes[Random.Range(0, holes.Count)].Index;
        }
    }
}
