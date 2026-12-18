using System;

namespace Brofist.Domain.Data
{
    public class Status : DebuggableScriptableObject
    {
        public Status(Guid id, string name)
        {
            Id = id;
            Name = name;
        }

        public Guid Id { get; }
        public string Name { get; }
        public float Duration { get; set; }
        public float TickDuration { get; set; }
        public event Action PassiveEffect = delegate { };
        public event Action TickEffect = delegate { };

        protected virtual void OnPassiveEffect()
        {
            PassiveEffect();
        }

        protected virtual void OnTickEffect()
        {
            TickEffect();
        }
    }
}