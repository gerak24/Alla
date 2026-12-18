using System.Collections.Generic;
using Brofist.Domain;
using Brofist.Utils;
using UnityEngine;

namespace Brofist.Player
{
    public class PlayerMovement : DebuggableMonoBehaviour
    {
        [Header("Refs")] [SerializeField] private Rigidbody2D rb;
        [SerializeField] private PlayerInputs inputs;
        [SerializeField] private Collider2D groundCheck;
        [SerializeField] private Transform visuals;
        [SerializeField] private Animator animator;

        [Header("Movement Settings")] [SerializeField]
        private float movementSpeed = 5f;

        [Header("Jump Settings")] [SerializeField]
        private LayerMask jumpLm;

        [SerializeField] private float jumpForce = 18f;
        [SerializeField, Min(0.01f)] private float jumpTimeTotal = 0.35f;
        [SerializeField] private float jumpFallAcceleration = 0.5f;
        [SerializeField] private float inputBufferJumpTotal = 0.15f;
        [SerializeField] private float coyoteTimeTotal = 0.4f;

        [Header("Inner Workings")] [SerializeField]
        private bool grounded;

        [SerializeField] private float inputBufferJumpCounter;
        [SerializeField] private float jumpFallForceActing;

        private TimerCountdown _timerJump;
        private TimerCountdown _timerFall;
        private TimerCountdown _timerCoyoteTime;
        private List<TimerCountdown> _timers;
        private bool _canJump;

        private static readonly int AnimVelocityX = Animator.StringToHash("VelocityX");
        private static readonly int AnimVelocityY = Animator.StringToHash("VelocityY");
        private static readonly int AnimJumping = Animator.StringToHash("Jumping");
        private static readonly int AnimFalling = Animator.StringToHash("Falling");
        private static readonly int AnimGrounded = Animator.StringToHash("Grounded");

        private bool _hasFalling;

        private void Awake()
        {
            if (rb == null)
                rb = GetComponent<Rigidbody2D>();

            if (inputs == null)
                inputs = GetComponent<PlayerInputs>();

            if (animator == null)
                animator = visuals.GetComponent<Animator>();

            foreach (var parameter in animator.parameters)
            {
                if (parameter.nameHash == AnimFalling)
                    _hasFalling = true;
            }

            grounded = Grounded();

            InitializeTimers();
        }

        private void InitializeTimers()
        {
            _timerJump = new TimerCountdown("Jump", jumpTimeTotal);
            _timerFall = new TimerCountdown("Fall", 999f);
            _timerCoyoteTime = new TimerCountdown("CoyoteTime", coyoteTimeTotal);

            _timerJump.debugging = debugging;

            _timerJump.TimerStart += () =>
            {
                _timerFall.Stop();
                _timerCoyoteTime.Stop();
                animator.SetBool(AnimJumping, true);
            };

            _timerJump.TimerStop += () =>
            {
                animator.SetBool(AnimJumping, false);
                if (!grounded)
                    _timerFall.Start();
            };

            _timerFall.TimerStart += () =>
            {
                jumpFallForceActing = 0f;
                if (_hasFalling)
                    animator.SetBool(AnimFalling, true);
            };

            _timerFall.TimerStop += () =>
            {
                if (_hasFalling)
                    animator.SetBool(AnimFalling, false);
            };

            _timers = new List<TimerCountdown>
            {
                _timerFall,
                _timerJump,
                _timerCoyoteTime
            };
        }

        private void Update()
        {
            InputBufferJump(inputs.inputJump);

            _canJump = CanJump();

            OnJump();

            UpdateTimers();

            Animate();
            Flip(inputs.inputX);
        }

        private void UpdateTimers()
        {
            foreach (var timer in _timers)
            {
                if (timer.IsRunning)
                    timer.Tick(Time.deltaTime);
            }
        }

        private void FixedUpdate()
        {
            var x = FixedMove(inputs.inputX);
            var y = 0f;

            if (_timerJump.IsRunning)
                y = FixedJump();

            else if (_timerFall.IsRunning)
                y = FixedFall();

            ChangeTimersState();

            rb.linearVelocity = new Vector2(x, y);
        }

        private void ChangeTimersState()
        {
            if (grounded)
            {
                if (_timerFall.IsRunning)
                    _timerFall.Stop();

                if (_timerJump.IsRunning && _timerJump.Progress > 0.3f)
                    _timerJump.Stop();
            }
            else if (!_timerJump.IsRunning && !_timerFall.IsRunning)
                _timerFall.Start();
        }

        private void InputBufferJump(bool pressed)
        {
            if (pressed)
                inputBufferJumpCounter = inputBufferJumpTotal;
            else
            {
                inputBufferJumpCounter = Mathf.Max(0f, inputBufferJumpCounter - Time.deltaTime);
            }
        }

        private bool CanJump()
        {
            grounded = Grounded();
            if (grounded)
            {
                _timerCoyoteTime.Reset();
                _timerCoyoteTime.Start();
            }

            return _timerCoyoteTime.IsRunning && !_timerJump.IsRunning;
        }

        // Events

        private void OnJump()
        {
            if (inputBufferJumpCounter <= 0f || !_canJump)
                return;

            inputBufferJumpCounter = 0f;

            _timerJump.Start();
        }

        // Movement

        private float FixedMove(float inputX)
        {
            return inputX * movementSpeed;
        }

        private float FixedJump()
        {
            return jumpForce * _timerJump.ProgressReversed;
        }

        private float FixedFall()
        {
            jumpFallForceActing -= jumpFallAcceleration;

            return jumpFallForceActing;
        }

        // Checks

        private bool Grounded()
        {
            var bounds = groundCheck.bounds;
            var hit = Physics2D.BoxCast(bounds.center, bounds.size, 0f, Vector2.down, 0.1f, jumpLm);
            return hit.collider;
        }

        // Visuals

        private void Animate()
        {
            animator.SetFloat(AnimVelocityX, Mathf.Abs(inputs.inputX));

            if (_hasFalling) return;
            animator.SetBool(AnimGrounded, grounded && !_timerJump.IsRunning);
            animator.SetFloat(AnimVelocityY, rb.linearVelocity.normalized.y);
        }

        private void Flip(float inputX)
        {
            if (inputX == 0f)
                return;
            if (inputX > 0f)
                transform.localEulerAngles = Vector3.zero;
            else
                transform.localEulerAngles = new Vector3(0f, -180f, 0f);
        }
    }
}