using Brofist.Combat;
using Brofist.Domain;
using UnityEngine;

namespace Brofist.Player
{
    public class PlayerAttack : DebuggableMonoBehaviour
    {
        [SerializeField] private Collider2D collider;
        [SerializeField] private PlayerInputs inputs;
        [SerializeField] private Animator animator;
        [SerializeField] private AttackLogicMelee attackLogicMelee;
        private bool InputAttack => inputs.inputAttack;
        [SerializeField] public float distance = 1.5f;


        [SerializeField] private ContactFilter2D contactFilter;


        void Awake()
        {
            if (inputs == null) inputs = GetComponentInParent<PlayerInputs>();
        }

        void Update()
        {
            if (InputAttack)
            {
                animator.SetTrigger(attackLogicMelee.animAttackParamHash);
            }
        }

        public void Attack()
        {
            attackLogicMelee.Attack(collider, contactFilter, distance);
        }
    }
}