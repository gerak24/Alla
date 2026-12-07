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
            LogInfo($"PlayerHpBar: {health.HealthPercent}");
            playerHpBar.value = health.HealthPercent;
        }
    }
}