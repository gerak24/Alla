using Brofist.Domain;
using UnityEngine;

namespace Brofist.Enemies
{
    public class Spikes : DebugMonoBehaviourScript
    {
        [SerializeField] public float damage = 5f;

        void OnTriggerEnter2D(Collider2D other)
        {
            var damageable = other.GetComponent<IDamageable>();
            if (damageable != null)
            {
                damageable.ReceiveDamage(damage);
                LogInfo($"{other.gameObject.name} has been hit by Spikes");
            }
        }
    }
}