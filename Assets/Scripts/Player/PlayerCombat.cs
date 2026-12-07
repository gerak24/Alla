using Brofist.Combat;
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
        [SerializeField] private AttackLogicMelee attackLogicMelee;
        private static readonly int AnimDash = Animator.StringToHash("Dash");
        private PlayerMovement _movement;
        public LayerMask attackLm;
        private bool InputAttack => inputs.inputAttack;
        [SerializeField] public float distance = 1.5f;

        #endregion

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
                animator.SetTrigger(attackLogicMelee.animAttackParamHash);
            }
        }

        public void Attack()
        {
            LogInfo("PlayerCombat.Attack");
            attackLogicMelee.Attack(attackCollider, contactFilter, attackLm, _movement.FacingDirection, distance);
        }
    }
}