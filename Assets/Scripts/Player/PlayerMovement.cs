using UnityEngine;

namespace Brofist.Player
{
    public class PlayerMovement : MonoBehaviour
    {
        [SerializeField] private Rigidbody2D rb;
        [SerializeField] private PlayerInputs inputs;
        [SerializeField] private Collider2D groundCheck;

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
        }

        private void Update()
        {
            if (JumpInput)
                _inputBufJumpsCounter = InputBufferTime;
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
    }
}