using System.Collections.Generic;
using Brofist.Domain;
using UnityEngine;

namespace Brofist.Player
{
    public class PlayerCombat : DebugMonoBehaviourScript
    {
        #region Refs

        [SerializeField] private Collider2D attackCollider;
        [SerializeField] private PlayerInputs inputs;
        [SerializeField] private Animator animator;
        private static readonly int AnimAttack = Animator.StringToHash("BaseAttacking");
        private static readonly int AnimDash = Animator.StringToHash("Dash");
        private PlayerMovement _movement;
        public LayerMask attackLm;
        private bool InputAttack => inputs.inputAttack;
        private int _attackCheckFacing;

        #endregion

        [SerializeField] private float distance = 0.5f;
        [SerializeField] private float damage = 10f;
        [SerializeField] private ContactFilter2D contactFilter;


        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Awake()
        {
            if (inputs == null) inputs = GetComponentInParent<PlayerInputs>();
            _movement = GetComponentInParent<PlayerMovement>();
            contactFilter.SetLayerMask(attackLm);
        }

        // Update is called once per frame
        void Update()
        {
            if (InputAttack)
            {
                animator.SetTrigger(AnimAttack);
            }
        }

        public void Attack()
        {
            UpdateAttackCheckFacing();
            Physics2D.SyncTransforms();
            var castDir = Vector2.right * _attackCheckFacing;
            var raycasts = new List<RaycastHit2D>();
            contactFilter.SetLayerMask(attackLm);
            attackCollider.Cast(castDir, contactFilter, raycasts, distance);
            foreach (var hit in raycasts)
            {
                Debug.Log($"PlayerCombat.Attack hit: {hit.collider}");
                if (hit.transform.TryGetComponent(out IDamageable dmfTarget))
                    dmfTarget.ReceiveDamage(damage);
            }
        }

        private void UpdateAttackCheckFacing()
        {
            int facing = _movement.FacingDirection;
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