using System.Collections.Generic;
using Brofist.Domain;
using UnityEngine;

namespace Brofist.Combat
{
    [CreateAssetMenu(fileName = "AttackLogicMelee", menuName = "Scriptable Objects/AttackLogicMelee")]
    public class AttackLogicMelee : DebugScriptableObject
    {
        [SerializeField] protected string animAttackName;
        [HideInInspector] public int animAttackParamHash;


        [SerializeField] public float damage = 10f;

        private int _attackCheckFacing;

        private void OnValidate()
        {
            animAttackParamHash = Animator.StringToHash(animAttackName);
        }

        public void Attack(Collider2D attackCollider, ContactFilter2D contactFilter, LayerMask attackLm,
            int facingDirection, float distance)
        {
            UpdateAttackCheckFacing(facingDirection, attackCollider.transform);
            Physics2D.SyncTransforms();
            var castDir = Vector2.right * _attackCheckFacing;
            var raycasts = new List<RaycastHit2D>();
            contactFilter.SetLayerMask(attackLm);
            attackCollider.Cast(castDir, contactFilter, raycasts, distance);
            foreach (var hit in raycasts)
            {
                LogInfo($"PlayerCombat.Attack.hit: {hit.collider.gameObject.name}");
                if (hit.transform.TryGetComponent(out IDamageable dmfTarget))
                    dmfTarget.ReceiveDamage(damage);
            }
        }

        private void UpdateAttackCheckFacing(int facing, Transform transform)
        {
            if (facing == _attackCheckFacing)
                return;
            var position = transform.localPosition;
            position.x = Mathf.Abs(position.x) * facing;
            transform.localPosition = position;
            var scale = transform.localScale;
            scale.x = Mathf.Abs(scale.x) * facing;
            transform.localScale = scale;
            _attackCheckFacing = facing;
        }
    }
}