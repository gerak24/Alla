using System.Collections;
using Brofist.Domain;
using UnityEngine;

namespace Brofist.Utils
{
    public class SelfDestruction : DebugMonoBehaviourScript
    {
        [SerializeField] private float lifetime = 0.25f;

        private void Start()
        {
            StartCoroutine(DestroySelf(lifetime));
        }

        private IEnumerator DestroySelf(float time)
        {
            yield return new WaitForSeconds(time);
            Destroy(gameObject);
        }
    }
}