using Assets._Project.Develop.Runtime.Gameplay.Features.Moles;
using System.Collections.Generic;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.Holes
{
    public class HolesHolder
    {
        private readonly List<Hole> _holes;

        public HolesHolder(List<Hole> holes)
        {
            _holes = holes;
        }

        public IReadOnlyList<Hole> Holes => _holes;

        public void AddMoleTo(int index, Mole mole)
        {
            if (index < 0 || index >= _holes.Count)
                return;

            _holes[index].AddMole(mole);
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
    }
}
