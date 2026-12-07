using Brofist.Domain;

namespace Brofist.Combat
{
    public class BarrelBreak : DebugMonoBehaviourScript
    {
        public void Break()
        {
            Destroy(gameObject);
        }
    }
}