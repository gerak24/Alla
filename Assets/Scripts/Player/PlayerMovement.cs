using UnityEngine;

namespace Brofist.Player
{
    public class PlayerMovement : MonoBehaviour
    {
        [SerializeField] private Rigidbody2D rb;
        [SerializeField] private PlayerInputs inputs;
        [SerializeField] private Transform groundCheck;

        public float movementSpeed = 5f;

        public float jumpHeihght = 10f;
        public float jumpTime = 0.15f;
        public int jumpsCount = 1;
        public LayerMask jumpLm;

        private float XInput => inputs.xInput;
        private bool JumpInput => inputs.jumpInput;

        private int JumpsAvailable { get; set; }
        private bool CanJump => JumpsAvailable > 0;
        private bool _wasGrounded;
        private float _xMove;
        private float _yMove;
        private bool _jumping;
        private float _jumpTimer;


        void Awake()
        {
            if (rb == null) rb = GetComponent<Rigidbody2D>();
            if (inputs == null) inputs = GetComponent<PlayerInputs>();
        }

        void Update()
        {
            var isGrounded = Grounded();
            if (isGrounded && !_wasGrounded)
                JumpsAvailable = jumpsCount;
            _wasGrounded = isGrounded;

            OnJump(JumpInput);

            if (_jumping)
                _jumpTimer -= Time.deltaTime;
            if (_jumpTimer <= 0)
                _jumping = false;
        }

        void FixedUpdate()
        {
            _xMove = FixedMove(XInput);
            _yMove = FixedJump(_jumping);
            rb.linearVelocity = new Vector2(_xMove, _yMove);
        }

        private float FixedMove(float xInput) => movementSpeed * xInput;
        private float FixedJump(bool jumping) => jumping ? jumpHeihght : 0f;

        private void OnJump(bool jumpInput)
        {
            if (!jumpInput || !CanJump) return;
            _jumping = true;
            _jumpTimer = jumpTime;
            JumpsAvailable--;
        }

        private bool Grounded()
        {
            var hit = Physics2D.Raycast(groundCheck.position, Vector2.down, 0.04f, jumpLm);
            return hit.collider;
        }
    }
}