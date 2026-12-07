using UnityEngine;
using Works.RYU.Script.EventChannel;
using Works.RYU.Script.EventChannel.SO;
using Works.RYU.Script.FSM;

namespace Works.SUH._Scripts.Rod
{
    public sealed class RyuFishingEventBridge : MonoBehaviour
    {
        [SerializeField] private FishingRod rod;
        [SerializeField] private GameEventSO castEvent;
        [SerializeField] private GameEventSO startEvent;
        [SerializeField] private GameEventSO catchEvent;
        [SerializeField] private BoolEventSO resultEvent;
        [SerializeField] private FailReasonEventSO failEvent;

        private void OnEnable()
        {
            castEvent.OnEventRaised += HandleCast;
            startEvent.OnEventRaised += rod.HookSet;
            catchEvent.OnEventRaised += rod.Yank;
            resultEvent.OnEventRaised += HandleResult;
            failEvent.OnEventRaised += HandleFail;
        }

        private void OnDisable()
        {
            castEvent.OnEventRaised -= HandleCast;
            startEvent.OnEventRaised -= rod.HookSet;
            catchEvent.OnEventRaised -= rod.Yank;
            resultEvent.OnEventRaised -= HandleResult;
            failEvent.OnEventRaised -= HandleFail;
        }

        private void HandleCast() => rod.Cast(1f);

        private void HandleResult(bool success)
        {
            if (success) rod.Tension();
        }

        private void HandleFail(FailReason reason)
        {
            switch (reason)
            {
                case FailReason.Miss:
                case FailReason.EarlyStrike:
                    rod.Yank();
                    break;
                case FailReason.Escape:
                case FailReason.YankFail:
                    rod.Snap();
                    break;
            }
        }
    }
}
