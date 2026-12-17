using Assets._Project.Develop.Runtime.Gameplay.Features.Moles;
using System;
using System.Collections.Generic;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.Holes
{
    public class HolesHolder : IDisposable
    {
        public event Action<int> AddedMole;
        public event Action<int> DeletedMole;

        private readonly List<Hole> _holes;

        public HolesHolder(List<Hole> holes)
        {
            _holes = holes;

            foreach (Hole hole in _holes)
            {
                hole.DeletedMole += OnMoleDelete;
            }
        }

        public IReadOnlyList<Hole> Holes => _holes;

        public void Dispose()
        {
            foreach (Hole hole in _holes)
            {
                hole.DeletedMole -= OnMoleDelete;
            }

            _holes.Clear();
        }

        public void AddMoleTo(int index, Mole mole)
        {
            GetHoleByID(index).AddMole(mole);
            AddedMole?.Invoke(index);
        }

        public void TouchedHoleWithID(int id, int damage)
        {
            Hole hole = GetHoleByID(id);
            hole.Touch(damage);
        }

        public Hole GetHoleByID(int id)
        { 
            Hole hole = _holes.Find(hole => hole.Index == id);

            if (hole == null)
                throw new System.ArgumentException($"Not found hole with index {id}");

            return hole;
        }

        private void OnMoleDelete(int index)
        {
            DeletedMole?.Invoke(index);
        }
    }
}
