using Brofist.Combat;
using Brofist.Domain;
using UnityEngine;
using UnityEngine.UI;

namespace Brofist.UI
{
    public class UIPlayerHpBar : DebugMonoBehaviourScript
    {
        [SerializeField] private Slider playerHpBar;
        [SerializeField] private BaseHealth health;

        void Update()
        {
            playerHpBar.value = health.HealthPercent;
        }
    }
}