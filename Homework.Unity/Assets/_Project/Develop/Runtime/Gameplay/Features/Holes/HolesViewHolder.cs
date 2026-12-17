using Assets._Project.Develop.Runtime.Gameplay.Features.Holes;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using VContainer;

namespace Assets._Project.Develop.Runtime
{
    public class HolesViewHolder : MonoBehaviour, IDisposable
    {
        [SerializeField] private List<HoleView> _views;

        private HolesHolder _holder;

        [Inject]
        private void Construct(HolesHolder holder)
        {
            _holder = holder;

            _holder.AddedMole += AddedMole;
            _holder.DeletedMole += DeletedMole;

            _views = _views.OrderBy(v => v.Index).ToList();
        }

        public void Dispose()
        {
            _holder.AddedMole -= AddedMole;
            _holder.DeletedMole -= DeletedMole;
        }

        private void DeletedMole(int index)
        {
            GetHoleByIndex(index).DeactivateMole();
        }

        private void AddedMole(int index)
        {
            GetHoleByIndex(index).ActivateMole();
        }

        private HoleView GetHoleByIndex(int index)
            => _views.Find(v => v.Index == index);
    }
}
