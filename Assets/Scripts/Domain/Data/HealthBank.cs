using System;
using System.Collections.Generic;

namespace Brofist.Domain.Data
{
    [Serializable]
    public class HealthBank
    {
        public float HitPoints = 100f;
        public float ResistPhys;
        public List<Status> Statuses;
    }
}