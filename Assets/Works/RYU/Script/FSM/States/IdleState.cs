namespace Works.RYU.Script.FSM.States
{
    public class IdleState : AbstractGameState
    {
        public IdleState(StateMachine stateMachine, FishingController owner) : base(stateMachine, owner)
        {
        }

        public override void Enter()
        {
        }

        public override void UpdateState()
        {
            if (Owner.PlayerInput.IsTouching)
                StateMachine.ChangeState(State.Ready);
        }

        public override void Exit()
        {
        }
    }
}
