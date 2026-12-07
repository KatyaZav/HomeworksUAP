using System.Collections.Generic;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.Holes
{
    public class HolesHolder
    {
        public readonly List<Hole> _holes;

        public HolesHolder(List<Hole> holes)
        {
            _holes = holes;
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
