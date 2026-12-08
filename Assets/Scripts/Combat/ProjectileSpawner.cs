using Brofist.Domain;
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

        [SerializeField] private float projectileSpeed = 0.6f;
        [SerializeField] private float projectileLifeTime = 0.6f;
        private Vector3 _projectileDirection = Vector3.right;
        
        #endregion



        private void Awake()
        {
            if (attackT == null) attackT = GetComponent<Transform>();
        }

        [ContextMenu("Spawn")]
        public void Spawn()
        {
            var spawnInst = Instantiate(projectilePrefab, attackT.position, Quaternion.identity);
            if (spawnInst.TryGetComponent<Projectile>(out var projectile))
                projectile.Init(projectileSpeed, _projectileDirection, collider);
        }
    }
}