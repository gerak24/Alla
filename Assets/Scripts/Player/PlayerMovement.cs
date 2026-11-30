using Brofist.Domain;
using UnityEngine;

namespace Brofist.Player
{
    public class PlayerMovement : StatusableMonoBehaviourScript
    {
        #region Refs

        [SerializeField] private Rigidbody2D rb;
        [SerializeField] private PlayerInputs inputs;
        [SerializeField] private Collider2D groundCheck;
        [SerializeField] private Transform visuals;
        [SerializeField] private Animator animator;
        [SerializeField] private SpriteRenderer spriteRenderer;
        private static readonly int AnimVelocityX = Animator.StringToHash("VelocityX");
        private static readonly int AnimVelocityY = Animator.StringToHash("VelocityY");
        private static readonly int AnimJumping = Animator.StringToHash("Jumping");
        private static readonly int AnimGrounded = Animator.StringToHash("Grounded");

        #endregion

        //TODO: Направление персонажа для атаки
        public int FacingDirection => spriteRenderer.flipX ? -1 : 1;
        public float movementSpeed = 5f;
        public float jumpHeight = 10f;
        public int jumpsCount = 1;
        public LayerMask jumpLm;

        private const float InputBufferTime = 0.15f;
        private const float LevitationTime = 0.15f;

        private float _inputBufJumpsCounter;
        private float _levitationCounter;
        private int _jumpsUsed;
        private int JumpsAvailable => jumpsCount - _jumpsUsed;

        private float XInput => inputs.xInput;
        private bool JumpInput => inputs.jumpInput;


        public void Awake()
        {
            if (rb == null) rb = GetComponent<Rigidbody2D>();
            if (inputs == null) inputs = GetComponent<PlayerInputs>();
            if (animator == null) animator = visuals.GetComponent<Animator>();
            if (spriteRenderer == null) spriteRenderer = visuals.GetComponent<SpriteRenderer>();
        }

        private void Update()
        {
            if (JumpInput)
                _inputBufJumpsCounter = InputBufferTime;

            Animate();
            Flip(XInput);
        }

        private void FixedUpdate()
        {
            var velocity = rb.linearVelocity;
            var grounded = velocity.y <= 0f && Grounded();
            UpdateGroundState(grounded);

            velocity.x = FixedMove(XInput);
            if (TryJump(grounded))
                velocity.y = FixedJump();
            rb.linearVelocity = velocity;
        }

        #region Visuals

        private void Animate()
        {
            var velocity = rb.linearVelocity;
            var grounded = velocity.y <= 0f && Grounded();
            animator.SetFloat(AnimVelocityX, Mathf.Abs(velocity.x));
            animator.SetFloat(AnimVelocityY, velocity.normalized.y);
            animator.SetBool(AnimJumping, velocity.normalized.y > 0.01);
            animator.SetBool(AnimGrounded, grounded);
        }

        private void Flip(float xInput)
        {
            if (Mathf.Abs(xInput) <= 0.01f)
                return;
            spriteRenderer.flipX = xInput < 0f;
        }

        #endregion

        #region Moves

        private float FixedMove(float xInput) => movementSpeed * xInput;
        private float FixedJump() => jumpHeight;

        private bool TryJump(bool grounded)
        {
            if (_inputBufJumpsCounter > 0f && CanJump(grounded))
            {
                _inputBufJumpsCounter = 0f;
                _levitationCounter = 0f;
                _jumpsUsed++;
                return true;
            }

            _inputBufJumpsCounter -= Time.fixedDeltaTime;
            return false;
        }

        private void UpdateGroundState(bool grounded)
        {
            if (grounded)
            {
                _jumpsUsed = 0;
                _levitationCounter = LevitationTime;
            }
            else
                _levitationCounter -= Time.fixedDeltaTime;
        }

        #endregion

        #region Checks

        private bool CanJump(bool grounded)
        {
            var canStartJump = grounded || _levitationCounter > 0f;
            var canContinueJump = _jumpsUsed > 0;
            return JumpsAvailable > 0 && (canStartJump || canContinueJump);
        }

        private bool Grounded()
        {
            var hit = Physics2D.BoxCast(groundCheck.bounds.center, groundCheck.bounds.size, 0, Vector2.down, 0.1f,
                jumpLm);
            return hit.collider;
        }

        #endregion
    }
}