using UnityEngine;

namespace Brofist.Domain
{
//TODO: Для update логов слишком тяжелый вызов, подумать надо ли оно вообще.
    public class DebugMonoBehaviourScript : MonoBehaviour
    {
        [SerializeField] protected bool debugMode = false;

        protected void LogInfo(string message)
        {
            if (debugMode) Debug.Log(message);
        }

        protected void LogWarning(string message)
        {
            if (debugMode) Debug.LogWarning(message);
        }

        protected void LogError(string message)
        {
            if (debugMode) Debug.LogError(message);
        }
    }
}