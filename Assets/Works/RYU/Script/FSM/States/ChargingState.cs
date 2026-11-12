using DevLib.ServiceLocator;
using Works.RYU.Script.Services.Timer;

namespace Works.RYU.Script.FSM.States
{
    public class ChargingState : AbstractGameState
    {
        private ITimerService _timer;
        private float _deadLine;

        public ChargingState(StateMachine stateMachine, FishingController owner) : base(stateMachine, owner)
        {
        }

        public override void Enter()
        {
            _timer ??= ServiceLocator.Get<ITimerService>();
            _deadLine = _timer.SetTimer(Owner.ChargeTime);
        }

        public override void UpdateState()
        {
            if (Owner.PlayerInput.IsTouching)
                return;

            if (_timer.IsInTime(_deadLine))
                StateMachine.ChangeState(State.Cast);
            else
                StateMachine.ChangeState(State.CastFail);
        }

        public override void Exit()
        {
        }
    }
}
