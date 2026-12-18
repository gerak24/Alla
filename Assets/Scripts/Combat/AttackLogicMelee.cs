using System.Collections.Generic;
using Brofist.Domain;
using UnityEngine;

namespace Brofist.Combat
{
    [CreateAssetMenu(fileName = "AttackLogicMelee", menuName = "Scriptable Objects/AttackLogicMelee")]
    public class AttackLogicMelee : DebuggableScriptableObject
    {
        [SerializeField] protected string animAttackName;
        [HideInInspector] public int animAttackParamHash;


        [SerializeField] public float damage = 10f;


        private void OnValidate()
        {
            animAttackParamHash = Animator.StringToHash(animAttackName);
        }

        public void Attack(Collider2D collider, ContactFilter2D contactFilter, float distance)
        {
            Vector2 castDir = collider.transform.TransformDirection(Vector2.right);
            var raycasts = new List<RaycastHit2D>();
            collider.Cast(castDir, contactFilter, raycasts, distance);

            foreach (var hit in raycasts)
            {
                ConditDebugLog($"PlayerAttack.Attack hit: {hit.transform.name}");

                if (hit.transform.TryGetComponent(out IDamageable dmgTarget))
                    dmgTarget.ReceiveDamage(damage);
            }
        }
    }
}