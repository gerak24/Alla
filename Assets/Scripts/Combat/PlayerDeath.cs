using Brofist.Domain;
using Brofist.Player;
using UnityEngine;

namespace Brofist.Combat
{
    public class PlayerDeath : DebugMonoBehaviourScript
    {
        [SerializeField] private PlayerMovement movement;
        [SerializeField] private PlayerCombat combat;
        [SerializeField] private Rigidbody2D rb;
        [SerializeField] private Animator animator;
        private static readonly int IsDead = Animator.StringToHash("IsDead");

        public void Die()
        {
            LogInfo("Player is dead");
            movement.enabled = false;
            combat.enabled = false;
            rb.linearVelocity = Vector2.zero;
            animator.SetBool(IsDead, true);
        }
    }
}