using System;
using System.Collections.Generic;
using System.Linq;
using Brofist.Domain;
using Brofist.Domain.Data;
using UnityEngine;
using UnityEngine.Events;

namespace Brofist.Combat
{
    public class BaseHealth : DebugMonoBehaviourScript, IDamageable
    {
        [SerializeField] private HealthBank currentHealth;
        [SerializeField] private HealthStats healthStats;


        public bool IsDead { get; private set; }
        public UnityEvent onDie;

        public float HealthPercent => currentHealth.HitPoints / healthStats.maxHealthBank.HitPoints;

        public BaseHealth(bool isDead)
        {
            IsDead = isDead;
        }


        void Awake()
        {
            var stats = healthStats.maxHealthBank;
            currentHealth = new HealthBank
            {
                HitPoints = stats.HitPoints,
                ResistPhys = stats.ResistPhys,
                Statuses = new List<Status>()
            };
        }

        public void ReceiveDamage(float damage)
        {
            if (IsDead || damage <= 0f)
                return;

            currentHealth.HitPoints -= damage;
            LogInfo($"Received {damage} damage");
            if (currentHealth.HitPoints <= 0f)
            {
                IsDead = true;
                onDie?.Invoke();
            }
        }

        public void AddStatus(Status status) => currentHealth.Statuses.Add(status);

        public void RemoveStatus(Guid statusId)
        {
            var status = currentHealth.Statuses.FirstOrDefault(x => x.Id == statusId);
            if (status != null)
                currentHealth.Statuses.Remove(status);
        }

        // public void Tick(float deltaTime)
        // {
        //     foreach (var status in Statuses)
        //     {
        //         if (deltaTime >= status.TickDuration)
        //             status.TickEffect.Invoke();
        //     }
        // }
    }
}