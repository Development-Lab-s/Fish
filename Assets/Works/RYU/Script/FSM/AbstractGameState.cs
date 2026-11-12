
namespace Works.RYU.Script.FSM
{
    public class AbstractGameState
    {
        protected StateMachine StateMachine;
        protected FishingController Owner;

        public AbstractGameState(StateMachine stateMachine, FishingController owner)
        {
            StateMachine = stateMachine;
            Owner = owner;
        }

        public virtual void Enter()
        {
            
        }

        public virtual void UpdateState()
        {
            
        }

        public virtual void Exit()
        {
            
        }
        
    }
}