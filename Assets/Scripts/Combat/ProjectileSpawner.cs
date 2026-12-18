using Brofist.Domain;
using UnityEngine;

namespace Brofist.Combat
{
    public class ProjectileSpawner : DebuggableMonoBehaviour
    {
        [SerializeField] private GameObject projectilePrefab;
        [SerializeField] private Transform attackT;
        [SerializeField] private Collider2D collider;


        [Header("Options")] 
        [SerializeField] private float projSpeed = 6f;
        [SerializeField] private Vector3 projectileDirection = Vector3.right;


        private void Awake()
        {
            if (attackT == null) attackT = GetComponent<Transform>();
        }

        [ContextMenu("Spawn")]
        public void Spawn()
        {
            var spawnInst = Instantiate(projectilePrefab, attackT.position, Quaternion.identity);
            if (spawnInst.TryGetComponent<Projectile>(out var projectile))
                projectile.Initialize(projSpeed, projectileDirection, collider);
        }
    }
}