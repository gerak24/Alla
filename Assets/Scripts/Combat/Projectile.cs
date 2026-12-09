using System;
using Brofist.Domain;
using UnityEngine;
using UnityEngine.Serialization;

namespace Brofist.Combat
{
    public class Projectile : DebugMonoBehaviourScript
    {
        #region Refs

        [SerializeField] private Collider2D colliderProj;
        [SerializeField] private Rigidbody2D rb;

        #endregion

        #region Options

        [SerializeField] private float damage = 5f;
        [SerializeField] private float speed = 3f;
        [SerializeField] private Vector3 direction = Vector3.right;

        #endregion

        private void Awake()
        {
            if (colliderProj == null) colliderProj = GetComponent<Collider2D>();
        }

        private void FixedUpdate()
        {
            rb.linearVelocity = direction.normalized * speed;
        }

        public void Init(Collider2D spawnerCollider)
        {
            if (colliderProj != null && spawnerCollider != null)
                Physics2D.IgnoreCollision(colliderProj, spawnerCollider);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.isTrigger)
                return;

            var target = other.GetComponentInParent<IDamageable>();
            if (target == null)
                return;
            var damageable = other.GetComponent<IDamageable>();
            if (damageable != null)
            {
                speed = 0f;
                rb.linearVelocity = Vector2.zero;
                damageable.ReceiveDamage(damage);
                LogInfo($"{other.gameObject.name} has been hit by Spikes");
            }
        }
    }
}