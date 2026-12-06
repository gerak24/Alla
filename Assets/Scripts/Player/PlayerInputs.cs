using Brofist.Domain;
using UnityEngine;

namespace Brofist.Player
{
    public class PlayerInputs : DebugMonoBehaviourScript
    {
        public float xInput;
        public bool jumpInput;
        public bool inputAttack;

        void Start()
        {
        }

        void Update()
        {
            xInput = Input.GetAxisRaw("Horizontal");
            jumpInput = Input.GetButtonDown("Jump");
            inputAttack = Input.GetMouseButtonDown(0);
        }

        void FixedUpdate()
        {
        }
    }
}