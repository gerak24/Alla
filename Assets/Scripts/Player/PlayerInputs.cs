using UnityEngine;

namespace Brofist.Player
{
    public class PlayerInputs : MonoBehaviour
    {
        public float inputX;
        public bool inputJump;
        public bool inputAttack;

        void Update()
        {
            inputX = Input.GetAxisRaw("Horizontal");
            inputJump = Input.GetButtonDown("Jump");
            inputAttack = Input.GetMouseButtonDown(0);
        }
    }
}