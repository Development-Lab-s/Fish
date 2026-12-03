using System;
using UnityEngine;

namespace Works.RYU.Script.EventChannel
{
    [CreateAssetMenu(fileName = "GameEventSO", menuName = "SO/Event/GameEventSO")]
    public class GameEventSO : ScriptableObject
    {
        public event Action OnEventRaised;

        public void Raise()
        {
            OnEventRaised?.Invoke();
        }
    }
}
