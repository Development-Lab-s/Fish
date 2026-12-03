using System;
using UnityEngine;

namespace Works.RYU.Script.EventChannel
{
    public abstract class GameEventSOGeneric<T> : ScriptableObject
    {
        public event Action<T> OnEventRaised;

        public void Raise(T value)
        {
            OnEventRaised?.Invoke(value);
        }
    }
}
