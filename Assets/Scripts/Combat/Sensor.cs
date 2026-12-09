using Brofist.Domain;
using UnityEngine;
using UnityEngine.Events;

namespace Brofist.Combat
{
    public class Sensor : DebugMonoBehaviourScript
    {
        #region Refs

        [SerializeField] private Collider2D collider;
        [SerializeField] private UnityEvent activateEvent;

        #endregion

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.isTrigger || other.GetComponent<IDamageable>() == null)
                return;
            activateEvent.Invoke();
        }
    }
}