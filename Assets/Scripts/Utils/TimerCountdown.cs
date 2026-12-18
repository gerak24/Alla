using System;
using UnityEngine;

namespace Brofist.Utils
{
    [Serializable]
    public class TimerCountdown
    {
        public bool debugging;
        public string name;
        [SerializeField] private float timeTotal;
        [SerializeField] private float timeCounter;
        [field: SerializeField] public bool IsRunning { get; private set; }
        public bool IsFinished => timeCounter <= 0;
        public float Progress => 1 - timeCounter / timeTotal;
        public float ProgressReversed => timeCounter / timeTotal;

        public event Action TimerStart = delegate { };
        public event Action TimerStop = delegate { };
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
            if (debugging)
                Debug.Log($"Timer {name} started. For: {timeTotal} seconds.");
            timeCounter = timeTotal;
            if (!IsRunning)
            {
                IsRunning = true;
                TimerStart.Invoke();
            }
        }

        public void Stop()
        {
            if (debugging)
                Debug.Log($"Timer {name} stopped. After: {timeTotal - timeCounter} seconds.");

            if (IsRunning)
            {
                IsRunning = false;
                TimerStop.Invoke();
            }
        }

        public void Tick(float deltaTime)
        {
            OnTick.Invoke();
            if (IsRunning && timeCounter > 0)
                timeCounter -= deltaTime;
            if (IsRunning && timeCounter <= 0)
                Stop();
        }

        public void Reset() => timeCounter = timeTotal;

        public void Pause() => IsRunning = false;

        public void Resume() => IsRunning = true;

        public void SwitchTimer() => IsRunning = !IsRunning;
    }
}