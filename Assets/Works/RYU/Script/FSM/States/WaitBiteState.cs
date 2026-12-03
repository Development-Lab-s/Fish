using DevLib.ServiceLocator;
using UnityEngine;
using Works.RYU.Script.Services.Timer;

namespace Works.RYU.Script.FSM.States
{
    // 찌를 던진 뒤: 기다림 → 톡톡(입질 예고, 가짜일 수도) → 쿵(진짜 입질) → 폰을 확 들어 챔질
    // 쿵 전에 들면 '너무 일찍 챔', 쿵 뒤에 늦으면 '놓침' (프로토타입과 같은 값)
    public class WaitBiteState : AbstractGameState
    {
        private enum Phase { Wait, Nibble, Bite }

        private const float LandDelay = 0.5f;     // 던지기 진동(약 0.35초)이 끝난 뒤 '풍덩'
        private const float Grace = 1.2f;         // 풍덩 직후엔 폰이 흔들려도 챔질로 안 봄
        private const float BiteWindow = 1.3f;    // 쿵 뒤 챌 수 있는 시간
        private const float StrikeWindow = 0.3f;  // 이 시간 안에 StrikeAngle만큼 들면 챔질
        private static readonly long[] HookPattern = { 65, 30, 85 };   // 걸었다: 두-둥

        private ITimerService _timer;
        private Phase _phase;
        private float _landAt;
        private bool _landed;
        private float _graceUntil;
        private float _next;          // Wait: 톡톡 시작 / Nibble: 다음 톡 / Bite: 챔질 마감
        private float _nextAmbient;   // 기다리는 동안 아주 약한 물결 진동
        private bool _fake;           // 이번 톡톡이 가짜인지
        private bool _fakeDone;       // 가짜 톡톡은 한 번만
        private int _nibbleLeft;

        public WaitBiteState(StateMachine stateMachine, FishingController owner) : base(stateMachine, owner)
        {
        }

        public override void Enter()
        {
            _timer ??= ServiceLocator.Get<ITimerService>();
            _phase = Phase.Wait;
            _landAt = _timer.SetTimer(LandDelay);
            _landed = false;
            _graceUntil = _timer.SetTimer(LandDelay + Grace);
            _next = _timer.SetTimer(LandDelay + Random.Range(3f, 8f));
            _nextAmbient = _timer.SetTimer(2f);
            _fakeDone = false;
        }

        public override void UpdateState()
        {
            if (!_landed && !_timer.IsInTime(_landAt))
            {
                Vibration.Vibrate(18);
                Owner.PlaySfx(Owner.Sounds.Land);
                _landed = true;
            }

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
                Vibration.Vibrate(12);   // 톡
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
            Vibration.Vibrate(450);     // 입질: 크고 확실한 '쿵'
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
        }
    }
}
