namespace Works.RYU.Script.FSM.States
{
    public class IdleState : AbstractGameState
    {
        public IdleState(StateMachine stateMachine, FishingController owner) : base(stateMachine, owner)
        {
        }

        private bool _waitRelease;

        public override void Enter()
        {
            _waitRelease = Owner.PlayerInput.IsTouching;
        }

        public override void UpdateState()
        {
            Owner.TryPlayBird();

            if (_waitRelease)
            {
                if (!Owner.PlayerInput.IsTouching)
                    _waitRelease = false;
                return;
            }

            if (Owner.PlayerInput.IsTouching)
            {
                UIManager.Instance.SetnoticeText("");
                StateMachine.ChangeState(State.Aiming);
                
            }
        }

        public override void Exit()
        {
        }
    }
}
