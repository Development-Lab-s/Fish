namespace Works.RYU.Script.FSM.States
{

    public class MiniGameState : AbstractGameState
    {
        private static readonly long[] LostPattern = { 200, 100, 200 };   // 놓침: 웅-웅

        public MiniGameState(StateMachine stateMachine, FishingController owner) : base(stateMachine, owner)
        {
        }

        public override void Enter()
        {
            Owner.ResultEvent.OnEventRaised += HandleResult;
            Owner.StartEvent.Raise();
        }

        private void HandleResult(bool obj)
        {
            if(obj)
                StateMachine.ChangeState(State.Catch);
            else
            {
                Vibration.VibratePattern(LostPattern);
                Owner.PlaySfx(Owner.Sounds.Lost);
                Owner.FailedEvent.Raise(FailReason.Escape);
                StateMachine.ChangeState(State.Idle);
            }
        }

        public override void UpdateState()
        {
           
        }

        public override void Exit()
        {
            Owner.ResultEvent.OnEventRaised -= HandleResult;
        }
    }
}
