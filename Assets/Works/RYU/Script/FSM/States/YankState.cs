using DevLib.ServiceLocator;
using Works.RYU.Script.Services.Timer;

namespace Works.RYU.Script.FSM.States
{
    // 릴 미니게임에서 이긴 뒤: 큰 진동이 오면 폰을 뒤로 확 제쳐 끌어올림. 늦으면 놓침 (프로토타입과 같은 값)
    public class YankState : AbstractGameState
    {
        private const float YankWindow = 2.4f;   // 제칠 수 있는 시간
        private const float RefDelay = 0.15f;    // 진동 직후 손 떨림은 무시하고, 그 뒤 각도를 기준으로 잡음
        private const float RiseWindow = 0.4f;

        private ITimerService _timer;
        private float _deadLine;
        private float _refAt;
        private float _ref;

        public YankState(StateMachine stateMachine, FishingController owner) : base(stateMachine, owner)
        {
        }

        public override void Enter()
        {
            _timer ??= ServiceLocator.Get<ITimerService>();
            _deadLine = _timer.SetTimer(YankWindow);
            _refAt = _timer.SetTimer(RefDelay);
            Vibration.Vibrate(1000);
            Owner.PlaySfx(Owner.Sounds.Yank);
            UIManager.Instance.SetnoticeText(UIManager.Instance.Config.yankGuide);
        }

        public override void UpdateState()
        {
            float angle = Owner.Sensor.ReturnAngle();
            if (_timer.IsInTime(_refAt))
            {
                _ref = angle;
                return;
            }

            if (angle - _ref >= Owner.YankAngle || Owner.Sensor.AngleRise(RiseWindow) >= Owner.YankAngle)
            {
                UIManager.Instance.SetnoticeText("");
                StateMachine.ChangeState(State.Catch);
            }
            else if (!_timer.IsInTime(_deadLine))
            {
                Vibration.VibratePattern(MiniGameState.LostPattern);
                Owner.PlaySfx(Owner.Sounds.Lost);
                Owner.FailedEvent.Raise(FailReason.YankFail);
                StateMachine.ChangeState(State.Idle);
            }
        }

        public override void Exit()
        {
        }
    }
}
