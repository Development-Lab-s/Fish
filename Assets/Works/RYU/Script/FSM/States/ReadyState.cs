namespace Works.RYU.Script.FSM.States
{
    public class ReadyState : AbstractGameState
    {
        public ReadyState(StateMachine stateMachine, FishingController owner) : base(stateMachine, owner)
        {
        }

        public override void Enter()
        {
            Owner.Sensor.SetReference();
        }

        public override void UpdateState()
        {
            if (!Owner.PlayerInput.IsTouching)
            {
                StateMachine.ChangeState(State.Idle);
                return;
            }

            if (Owner.Sensor.ReturnAngle() >= Owner.CastAngle)
            {
                StateMachine.ChangeState(State.Charging);
                return;
            }

            UIManager.Instance.SetnoticeText("화면을 앞으로 더 기울여 주세요");
        }

        public override void Exit()
        {
            UIManager.Instance.SetnoticeText("");
        }
    }
}
