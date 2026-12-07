using Brofist.Domain;

namespace Brofist.Combat
{
    public class Box : DebugMonoBehaviourScript, IDamageable
    {
        public float HP = 20;

        public void ReceiveDamage(float damage)
        {
            //  if (HP <= 0)
            //      Destroy(gameObject);
            //  HP -= damage;
            Destroy(gameObject);
        }
    }
}