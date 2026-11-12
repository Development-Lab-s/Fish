using UnityEngine;
using Works.RYU.Script.FSM.States;
using Works.RYU.Script.PlayerInput;

namespace Works.RYU.Script.FSM
{
    [RequireComponent(typeof(SensorController))]
    public class FishingController : MonoBehaviour
    {
        [field: SerializeField] public float CastAngle { get; private set; } = 15f;
        [field: SerializeField] public float ChargeTime { get; private set; } = 2f;

        public SensorController Sensor { get; private set; }
        public PlayerInputSO PlayerInput => Sensor.PlayerInput;

        private StateMachine _stateMachine;

        private void Awake()
        {
            Sensor = GetComponent<SensorController>();
            
            _stateMachine = new StateMachine();

            _stateMachine.Add(State.Idle, new IdleState(_stateMachine, this));
            _stateMachine.Add(State.Ready, new ReadyState(_stateMachine, this));
            _stateMachine.Add(State.Charging, new ChargingState(_stateMachine, this));
            _stateMachine.Add(State.CastFail, new CastFailState(_stateMachine, this));
            _stateMachine.Add(State.Cast, new CastState(_stateMachine, this));
            _stateMachine.Add(State.Flying, new FlyingState(_stateMachine, this));
            _stateMachine.Add(State.Landed, new LandedState(_stateMachine, this));
            _stateMachine.Add(State.WaitBite, new WaitBiteState(_stateMachine, this));
            _stateMachine.Add(State.Bite, new BiteState(_stateMachine, this));
            _stateMachine.Add(State.Miss, new MissState(_stateMachine, this));
            _stateMachine.Add(State.Hooked, new HookedState(_stateMachine, this));
            _stateMachine.Add(State.Reeling, new ReelingState(_stateMachine, this));
            _stateMachine.Add(State.Escape, new EscapeState(_stateMachine, this));
            _stateMachine.Add(State.Catch, new CatchState(_stateMachine, this));
            _stateMachine.Add(State.Result, new ResultState(_stateMachine, this));

            _stateMachine.Init(State.Idle);
        }

        private void Update()
        {
            _stateMachine.CurrentState.UpdateState();
        }
    }
}
