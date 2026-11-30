using System;
using System.Collections.Generic;
using System.Linq;
using Brofist.Domain.Data;

namespace Brofist.Domain
{
    //TODO: доделать систему статусов на интерактивных объектах
    public class StatusableMonoBehaviourScript : DebugMonoBehaviourScript
    {
        public List<Status> Statuses { get; set; } = new();

        public void AddStatus(Status status) => Statuses.Add(status);

        public void RemoveStatus(Guid statusId)
        {
            var status = Statuses.FirstOrDefault(x => x.Id == statusId);
            if (status != null)
                Statuses.Remove(status);
        }

        // public void Tick(float deltaTime)
        // {
        //     foreach (var status in Statuses)
        //     {
        //         if (deltaTime >= status.TickDuration)
        //             status.TickEffect.Invoke();
        //     }
        // }
    }
}