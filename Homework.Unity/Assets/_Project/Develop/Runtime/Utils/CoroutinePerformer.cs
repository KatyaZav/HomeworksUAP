using System.Collections;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Utils
{
    public class CoroutinePerformer : MonoBehaviour, ICoroutinePerformer
    {
        public Coroutine StartPerform(IEnumerator coroutine)
        {
            return StartCoroutine(coroutine);
        }

        public void StopPerform(Coroutine coroutine)
        {
            StopCoroutine(coroutine);
        }
    }

    public interface ICoroutinePerformer
    {
        public Coroutine StartPerform(IEnumerator coroutine);
        public void StopPerform(Coroutine coroutine);
    }
}
