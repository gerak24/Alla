using Brofist.Domain;

namespace Brofist.Combat
{
    public class BarrelBreak : DebuggableMonoBehaviour
    {
        public void Break()
        {
            Destroy(gameObject);
        }
    }
}