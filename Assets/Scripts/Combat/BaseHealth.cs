using Brofist.Domain;
using Brofist.Domain.Data;
using UnityEngine;
using UnityEngine.Events;

namespace Brofist.Combat
{
    public class BaseHealth : DebuggableMonoBehaviour, IDamageable
    {
        [SerializeField] private HealthBank currentHealth;
        [SerializeField] private HealthStats healthStats;


        public bool IsDead { get; private set; }
        public UnityEvent onDie;

        public float HealthNorm => currentHealth.hitPoints / healthStats.maxHealthBank.hitPoints;

        public BaseHealth(bool isDead)
        {
            IsDead = isDead;
        }


        void Start()
        {
            var stats = healthStats.maxHealthBank;
            currentHealth = new HealthBank
            {
                hitPoints = stats.hitPoints,
                resistPhys = stats.resistPhys
            };
        }

        public void ReceiveDamage(float damage)
        {
            if (IsDead || damage <= 0f)
                return;

            currentHealth.hitPoints -= damage;
            ConditDebugLog($"Received {damage} damage");
            if (currentHealth.hitPoints <= 0f)
            {
                IsDead = true;
                onDie?.Invoke();
            }
        }
    }
}