using UnityEngine;

namespace Brofist.Domain
{
    public abstract class DebuggableMonoBehaviour : MonoBehaviour
    {
        [SerializeField] protected bool debugging;

        protected void ConditDebugLog(string message)
        {
            if (debugging) Debug.Log(message);
        }
    }
}