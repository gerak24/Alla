using Brofist.Player;
using UnityEngine;

namespace Brofist.Utils
{
    public class AnimEventConsumer : MonoBehaviour
    {
        #region refs

        [SerializeField] private PlayerCombat playerCombat;

        #endregion

        void AnimEvent()
        {
            playerCombat.Attack();
        }

        void AnimFinished()
        {
        }
    }
}