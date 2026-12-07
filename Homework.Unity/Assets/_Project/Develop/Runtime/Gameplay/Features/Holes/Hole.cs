using Assets._Project.Develop.Runtime.Gameplay.Features.Moles;
using System;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.Holes
{
    public class Hole : IDisposable
    {

        private Mole _currentMole;

        public Hole(int index)
        {
            Index = index;
        }

        public int Index { get; private set; }
        public bool isEmpty => _currentMole != null;

        public void Dispose()
        {
            UnSubscribe();
            RemoveMole();
        }

        public void Add(Mole mole)
        {
            _currentMole = mole;

            _currentMole.Disappear += OnDisappear;
            _currentMole.Died += OnDied;
        }

        public void Touch(int damage)
        {
            if (_currentMole == null)
                return;

            _currentMole.Touch(damage);
        }

        private void OnDied()
        {
            RemoveMole();
            UnSubscribe();
        }

        private void OnDisappear()
        {
            UnSubscribe();
            RemoveMole();
        }

        private void RemoveMole()
        {
            if (_currentMole == null)
                return;

            _currentMole.Dispose();
            _currentMole = null;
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
