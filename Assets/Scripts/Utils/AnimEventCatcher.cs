using Brofist.Player;
using UnityEngine;

namespace Brofist.Utils
{
    public class AnimEventCatcher : MonoBehaviour
    {
        [SerializeField] private PlayerAttack playerAttack;

        void AnimEvent()
        {
            playerAttack.Attack();
        }
    }
}