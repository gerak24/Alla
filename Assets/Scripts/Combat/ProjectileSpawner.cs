using Brofist.Domain;
using Brofist.Player;
using UnityEngine;

namespace Brofist.Combat
{
    public class ProjectileSpawner : DebugMonoBehaviourScript
    {
        #region Refs

        [SerializeField] private GameObject projectilePrefab;
        [SerializeField] private Transform attackT;
        [SerializeField] private Collider2D collider;

        #endregion

        #region Options
        
        private Vector3 _projectileDirection = Vector3.right;

        #endregion


        private void Awake()
        {
            if (attackT == null) attackT = GetComponent<Transform>();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.isTrigger || other.GetComponentInParent<PlayerMovement>() == null)
                return;

            Spawn();
        }

        [ContextMenu("Spawn")]
        public void Spawn()
        {
            var spawnInst = Instantiate(projectilePrefab, attackT.position, Quaternion.identity);
            if (spawnInst.TryGetComponent<Projectile>(out var projectile))
                projectile.Init(collider);
        }
    }
}