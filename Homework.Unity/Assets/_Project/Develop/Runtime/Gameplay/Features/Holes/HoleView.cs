using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.Holes
{
    public class HoleView : MonoBehaviour
    {
        [SerializeField] GameObject _moleView;
        [SerializeField] int _index;

        public int Index => _index;

        public void ActivateMole()
        {
            _moleView.SetActive(true);
        }

        public void DeactivateMole()
        {
            _moleView.SetActive(false);
        }
    }
}
