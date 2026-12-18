using Brofist.Domain;
using Brofist.Player;
using UnityEngine;

namespace Brofist.Combat
{
    public class PlayerDeath : DebuggableMonoBehaviour
    {
        [SerializeField] private PlayerMovement movement;
        [SerializeField] private PlayerAttack attack;
        [SerializeField] private Rigidbody2D rb;
        [SerializeField] private Animator animator;
        private static readonly int IsDead = Animator.StringToHash("IsDead");

        public void Die()
        {
            ConditDebugLog("Player is dead");
            movement.enabled = false;
            attack.enabled = false;
            rb.linearVelocity = Vector2.zero;
            animator.SetBool(IsDead, true);
        }
    }
}