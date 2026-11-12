using DevLib.ServiceLocator;
using UnityEngine;

namespace Works.RYU.Script.Services.Timer
{
    public class ServiceTimer : MonoBehaviour, ITimerService
    {
        private void Awake()
        {
            ServiceLocator.Register<ITimerService>(this);
        }

        public float SetTimer(float wantTimer)
        {
            return Time.time + wantTimer;
        }

        public bool IsInTime(float deadLine)
        {
            return Time.time <= deadLine;
        }
    }
}