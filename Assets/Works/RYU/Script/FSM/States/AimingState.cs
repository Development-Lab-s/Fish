using DevLib.ServiceLocator;
using UnityEngine;
using Works.RYU.Script.Services.Timer;

namespace Works.RYU.Script.FSM.States
{
    public class AimingState : AbstractGameState
    {
        private enum Phase { Ready, Charging }

        private ITimerService _timer;
        private float _deadLine;
        private Phase _phase;
        private float _nextPulse;
        private bool _ready;       
        private float _peak;

        private const long PulseMs = 70;            
        private const float PulseInterval = 0.15f;
        private static readonly long[] FlightPattern = { 6, 25, 6, 32, 6, 42, 6, 55, 6, 70, 5, 90 };

        public AimingState(StateMachine stateMachine, FishingController owner) : base(stateMachine, owner)
        {
        }

        public override void Enter()
        {
            _timer ??= ServiceLocator.Get<ITimerService>();
            _phase = Phase.Ready;
            Owner.Sensor.SetReference();
        }

        public override void UpdateState()
        {
            switch (_phase)
            {
                case Phase.Ready: UpdateReady(); break;
                case Phase.Charging: UpdateCharging(); break;
            }
        }

        private void UpdateReady()
        {
            if (!Owner.PlayerInput.IsTouching)
            {
                StateMachine.ChangeState(State.Idle);
                return;
            }

            float angle = Owner.Sensor.ReturnAngle();
            if (angle >= Owner.CastAngle)
            {
                UIManager.Instance.SetnoticeText("");
                _peak = angle;
                _deadLine = _timer.SetTimer(Owner.ChargeTime);
                _nextPulse = _timer.SetTimer(Owner.ReadyDelay);
                _ready = false;
                _phase = Phase.Charging;
                return;
            }

            UIManager.Instance.SetnoticeText(UIManager.Instance.Config.tiltGuide);
        }

        private void UpdateCharging()
        {
            float angle = Owner.Sensor.ReturnAngle();
            if (Owner.PlayerInput.IsTouching)
            {
                if (!_timer.IsInTime(_deadLine))
                {
                    Owner.FailedEvent.Raise(FailReason.HoldTooLong);
                    StateMachine.ChangeState(State.Idle);
                    return;
                }
                _peak = Mathf.Max(_peak, angle);
                if (!_timer.IsInTime(_nextPulse))
                {
                    Vibration.Vibrate(PulseMs, 255);
                    _nextPulse = _timer.SetTimer(PulseInterval);
                    if (!_ready) Owner.PlaySfx(Owner.Sounds.Ready);
                    _ready = true;
                }
                return;
            }

            float swing = _peak - angle;
            if (_ready && _timer.IsInTime(_deadLine) && swing >= Owner.SwingAngle)
            {
                Vibration.VibratePattern(FlightPattern);
                Owner.PlaySfx(Owner.Sounds.Cast);
                Owner.CastEvent.Raise();
                StateMachine.ChangeState(State.WaitBite);
            }
            else
            {
                Owner.FailedEvent.Raise(FailReason.CastFail);
                StateMachine.ChangeState(State.Idle);
            }
        }

        public override void Exit()
        {
        }
    }
}
