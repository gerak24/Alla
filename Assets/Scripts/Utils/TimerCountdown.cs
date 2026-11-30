using System;
using UnityEngine;

namespace Brofist.Utils
{
    //TODO: Прыжок норм, этот тайме оставить для боевки и для статус-эффектов
    [Serializable]
    public class TimerCountdown
    {
        public bool debugMod;
        public string name;
        [SerializeField] private float timeTotal;
        [SerializeField] private float timeCounter;
        [field: SerializeField] public bool Enabled { get; private set; }
        public bool IsFinished => timeCounter <= 0;
        public float Progress => 1 - timeCounter / timeTotal;

        public event Action OnStart = delegate { };
        public event Action OnFinish = delegate { };
        public event Action OnTick = delegate { };

        public TimerCountdown(string name, float timeTotal)
        {
            this.name = name;
            this.timeTotal = timeTotal;
        }

        public void Start(float newTimeTotal)
        {
            timeTotal = newTimeTotal;
            Start();
        }

        public void Start()
        {
            if (debugMod)
                Debug.Log($"Timer {name} started. For: {timeTotal} seconds.");
            timeCounter = timeTotal;
            if (!Enabled)
            {
                Enabled = true;
                OnStart.Invoke();
            }
        }

        public void Stop()
        {
            if (debugMod)
                Debug.Log($"Timer {name} stopped. After: {timeTotal - timeCounter} seconds.");

            if (!Enabled)
            {
                Enabled = true;
                OnFinish.Invoke();
            }
        }

        public void Tick(float deltaTime)
        {
            OnTick.Invoke();
            if (Enabled && timeCounter > 0)
                timeCounter -= deltaTime;
            if (Enabled && timeCounter <= 0)
                Stop();
        }

        #region Service

        public void Reset() => timeCounter = timeTotal;

        public void Pause() => Enabled = false;

        public void Resume() => Enabled = true;

        public void SwitchTimer() => Enabled = !Enabled;

        #endregion
    }
}