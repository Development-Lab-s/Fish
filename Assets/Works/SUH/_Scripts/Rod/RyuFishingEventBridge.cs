using UnityEngine;
using Works.RYU.Script.EventChannel;
using Works.RYU.Script.EventChannel.SO;
using Works.RYU.Script.FSM;
using Works.SUH._Scripts.Rod.Interface;

namespace Works.SUH._Scripts.Rod
{
    public sealed class RyuFishingEventBridge : MonoBehaviour
    {
        [SerializeField] private GameEventSO castEvent;
        [SerializeField] private GameEventSO startEvent;
        [SerializeField] private GameEventSO catchEvent;
        [SerializeField] private BoolEventSO resultEvent;
        [SerializeField] private FailReasonEventSO failEvent;
        [SerializeField] private GameEventSO landedEvent;

        private IFishingRod _rod;

        private void Awake() => _rod = GetComponentInChildren<IFishingRod>();

        private void OnEnable()
        {
            castEvent.OnEventRaised += HandleCast;
            startEvent.OnEventRaised += _rod.HookSet;
            catchEvent.OnEventRaised += _rod.Yank;
            resultEvent.OnEventRaised += HandleResult;
            failEvent.OnEventRaised += HandleFail;
            _rod.OnLanded += landedEvent.Raise;
        }

        private void OnDisable()
        {
            castEvent.OnEventRaised -= HandleCast;
            startEvent.OnEventRaised -= _rod.HookSet;
            catchEvent.OnEventRaised -= _rod.Yank;
            resultEvent.OnEventRaised -= HandleResult;
            failEvent.OnEventRaised -= HandleFail;
            _rod.OnLanded -= landedEvent.Raise;
        }

        private void HandleCast() => _rod.Cast(1f);

        private void HandleResult(bool success)
        {
            if (success) _rod.Tension();
        }

        private void HandleFail(FailReason reason)
        {
            switch (reason)
            {
                case FailReason.Miss:
                case FailReason.EarlyStrike:
                    _rod.Yank();
                    break;
                case FailReason.Escape:
                case FailReason.YankFail:
                    _rod.Snap();
                    break;
            }
        }
    }
}
