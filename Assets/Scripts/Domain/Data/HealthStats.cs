using UnityEngine;

namespace Brofist.Domain.Data
{
    [CreateAssetMenu(fileName = "HealthStats", menuName = "Scriptable Objects/HealthStats")]
    public class HealthStats : DebuggableScriptableObject
    {
        public HealthBank maxHealthBank;
    }
}