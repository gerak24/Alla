using Brofist.Combat;
using Brofist.Domain;
using UnityEngine;
using UnityEngine.UI;

namespace Brofist.UI
{
    public class UIPlayerHpBar : DebuggableMonoBehaviour
    {
        [SerializeField] private Slider playerHpBar;
        [SerializeField] private BaseHealth health;

        void Update()
        {
            playerHpBar.value = health.HealthNorm;
        }
    }
}