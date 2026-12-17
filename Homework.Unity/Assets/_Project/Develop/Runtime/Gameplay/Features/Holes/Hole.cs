using Assets._Project.Develop.Runtime.Gameplay.Features.Moles;
using System;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.Holes
{
    public class Hole : IDisposable
    {
        public event Action<int> DeletedMole;

        private Mole _currentMole;

        public Hole(int index)
        {
            Index = index;
        }

        public int Index { get; }
        public bool isEmpty => _currentMole == null;

        public void Dispose()
        {
            UnSubscribe();
            RemoveMole();
        }

        public void AddMole(Mole mole)
        {
            _currentMole = mole;

            _currentMole.Disappear += OnDisappear;
            _currentMole.Died += OnDied;

            Debug.Log($"Mole showed in {Index}");
        }

        public void Touch(int damage)
        {
            if (_currentMole == null)
            {
                Debug.Log($"Hole {Index} empty");
                return;
            }

            _currentMole.Touch(damage);
        }

        private void OnDied()
        {
            RemoveMole();
            UnSubscribe();

            UnityEngine.Debug.Log($"BAM MOLE IN {Index}");
        }

        private void OnDisappear()
        {
            UnSubscribe();
            RemoveMole();

            Debug.Log($"Mole disapear in {Index}");
        }

        private void RemoveMole()
        {
            if (_currentMole == null)
                return;

            _currentMole.Dispose();
            _currentMole = null;

            DeletedMole?.Invoke(Index);
        }

        private void UnSubscribe()
        {
            if (_currentMole == null)
                return;

            _currentMole.Disappear -= OnDisappear;
            _currentMole.Died -= OnDied;
        }
    }
}
