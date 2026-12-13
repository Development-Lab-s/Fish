using DevLib.ServiceLocator;
using UnityEngine;
using Works.RYU.Script.Services.Timer;

namespace Works.RYU.Script.FSM.States
{
    public class WaitBiteState : AbstractGameState
    {
        private enum Phase { Wait, Nibble, Bite }

        private const float Grace = 1.2f;
        private const float BiteWindow = 1.3f;
        private const float StrikeWindow = 0.3f;
        private static readonly long[] HookPattern = { 65, 30, 85 };

        private ITimerService _timer;
        private Phase _phase;
        private bool _landed;
        private float _graceUntil;
        private float _next;
        private float _nextAmbient;
        private bool _fake;
        private bool _fakeDone;
        private int _nibbleLeft;

        public WaitBiteState(StateMachine stateMachine, FishingController owner) : base(stateMachine, owner)
        {
        }

        public override void Enter()
        {
            _timer ??= ServiceLocator.Get<ITimerService>();
            _phase = Phase.Wait;
            _landed = false;
            _fakeDone = false;
            Owner.LandedEvent.OnEventRaised += HandleLanded;
        }

        private void HandleLanded()
        {
            Vibration.Vibrate(18);
            Owner.PlaySfx(Owner.Sounds.Land);
            _landed = true;
            _graceUntil = _timer.SetTimer(Grace);
            _next = _timer.SetTimer(Random.Range(3f, 8f));
            _nextAmbient = _timer.SetTimer(2f);
        }

        public override void UpdateState()
        {
            if (!_landed) return;

            switch (_phase)
            {
                case Phase.Wait: UpdateWait(); break;
                case Phase.Nibble: UpdateNibble(); break;
                case Phase.Bite: UpdateBite(); break;
            }
        }

        private void UpdateWait()
        {
            Owner.TryPlayBird();
            if (!_timer.IsInTime(_nextAmbient))
            {
                Vibration.Vibrate(5);
                _nextAmbient = _timer.SetTimer(Random.Range(3f, 4.5f));
            }

            if (!_timer.IsInTime(_graceUntil) && IsStrike())
            {
                EarlyStrike();
                return;
            }

            if (!_timer.IsInTime(_next))
                StartNibble(!_fakeDone && Random.value < 0.3f);
        }

        private void StartNibble(bool fake)
        {
            _fake = fake;
            _nibbleLeft = fake ? Random.Range(2, 5) : Random.Range(1, 4);
            _next = _timer.SetTimer(0.15f);
            _phase = Phase.Nibble;
        }

        private void UpdateNibble()
        {
            if (IsStrike())
            {
                EarlyStrike();
                return;
            }
            if (_timer.IsInTime(_next)) return;

            if (_nibbleLeft > 0)
            {
                Vibration.Vibrate(12);
                _nibbleLeft--;
                _next = _timer.SetTimer(_nibbleLeft > 0 ? Random.Range(0.6f, 1.2f) : Random.Range(0.5f, 1f));
            }
            else if (_fake)
            {
                _fakeDone = true;
                _next = _timer.SetTimer(Random.Range(1.5f, 4f));
                _phase = Phase.Wait;
            }
            else
            {
                StartBite();
            }
        }

        private void StartBite()
        {
            Vibration.Vibrate(450);
            Owner.PlaySfx(Owner.Sounds.Bite);
            _next = _timer.SetTimer(BiteWindow);
            _phase = Phase.Bite;
        }

        private void UpdateBite()
        {
            if (IsStrike())
            {
                Vibration.VibratePattern(HookPattern);
                Owner.PlaySfx(Owner.Sounds.Hook);
                StateMachine.ChangeState(State.MiniGame);
            }
            else if (!_timer.IsInTime(_next))
            {
                Owner.FailedEvent.Raise(FailReason.Miss);
                StateMachine.ChangeState(State.Idle);
            }
        }

        private bool IsStrike() => Owner.Sensor.AngleRise(StrikeWindow) >= Owner.StrikeAngle;

        private void EarlyStrike()
        {
            Vibration.Vibrate(30);
            Owner.PlaySfx(Owner.Sounds.Early);
            Owner.FailedEvent.Raise(FailReason.EarlyStrike);
            StateMachine.ChangeState(State.Idle);
        }

        public override void Exit()
        {
            Owner.LandedEvent.OnEventRaised -= HandleLanded;
        }
    }
}
