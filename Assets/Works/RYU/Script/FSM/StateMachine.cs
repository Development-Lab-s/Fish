using System.Collections.Generic;

namespace Works.RYU.Script.FSM
{
    public enum State
    {
        Idle,
        Aiming,
        WaitBite,
        MiniGame,
        Catch
    }

    public enum FailReason
    {
        CastFail,
        Miss,
        Escape
    }
    
    public class StateMachine
    {
        public AbstractGameState CurrentState { get; private set; }
        public Dictionary<State, AbstractGameState> StateDict = new();
        
        public void Init(State state)
        {
            CurrentState = StateDict[state];
            CurrentState?.Enter();
            UIManager.Instance?.SetStateText(state.ToString());
        }

        public void Add(State key, AbstractGameState value)
        {
            StateDict.Add(key, value);
        }

        public void ChangeState(State state)
        {
            CurrentState?.Exit();
            CurrentState = StateDict[state];
            CurrentState?.Enter();
            UIManager.Instance.SetStateText(state.ToString());
        }

        
    }
}