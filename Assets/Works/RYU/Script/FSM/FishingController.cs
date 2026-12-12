using System;
using DevLib.ServiceLocator;
using DevLib.SoundSystem.Runtime;
using UnityEngine;
using UnityEngine.InputSystem;
using Works.RYU.Script.EventChannel;
using Works.RYU.Script.EventChannel.SO;
using Works.RYU.Script.FSM.States;
using Works.RYU.Script.PlayerInput;
using Works.RYU.Script.Sound;
using Works.RYU.Script.Stage;
using Works.RYU.Script.UI;

namespace Works.RYU.Script.FSM
{
    [RequireComponent(typeof(SensorController))]
    public class FishingController : MonoBehaviour
    {
        [field: SerializeField] public float CastAngle { get; private set; } = 30f;
        [field: SerializeField] public float ChargeTime { get; private set; } = 2f;
        [field: SerializeField] public float ReadyDelay { get; private set; } = 0.5f;  
        [field: SerializeField] public float SwingAngle { get; private set; } = 20f;  
        [field: SerializeField] public float StrikeAngle { get; private set; } = 16f;  
        [field: SerializeField] public float YankAngle { get; private set; } = 30f;   
        
        [field:SerializeField] public GameEventSO CastEvent { get; private set; }
        [field:SerializeField] public FailReasonEventSO FailedEvent { get; private set; }
        [field:SerializeField] public GameEventSO StartEvent { get; private set; }
        [field:SerializeField] public BoolEventSO ResultEvent { get; private set; }
        [field:SerializeField] public GameEventSO CatchEvent { get; private set; }     
        [field:SerializeField] public GameEventSO ConfirmEvent { get; private set; }
        [field:SerializeField] public GameEventSO LandedEvent { get; private set; }
        [field:SerializeField] public GameEventSO SellEvent { get; private set; }
        [field:SerializeField] public FishCaughtEventSO FishCaughtEvent { get; private set; }
        [field:SerializeField] public StageApplier Stage { get; private set; }
        [field:SerializeField] public TabBar Tabs { get; private set; }

        [field:SerializeField] public FishingSoundsSO Sounds { get; private set; }

        public SensorController Sensor { get; private set; }
        public PlayerInputSO PlayerInput => Sensor.PlayerInput;


        private StateMachine _stateMachine;

        private void Awake()
        {
            Application.targetFrameRate = 60;
            Sensor = GetComponent<SensorController>();

            _stateMachine = new StateMachine();

            _stateMachine.Add(State.Idle, new IdleState(_stateMachine, this));
            _stateMachine.Add(State.Aiming, new AimingState(_stateMachine, this));
            _stateMachine.Add(State.WaitBite, new WaitBiteState(_stateMachine, this));
            _stateMachine.Add(State.MiniGame, new MiniGameState(_stateMachine, this));
            _stateMachine.Add(State.Yank, new YankState(_stateMachine, this));
            _stateMachine.Add(State.Catch, new CatchState(_stateMachine, this));

            _stateMachine.Init(State.Idle);
        }

        private void Start()
        {
            ServiceLocator.Get<IAudioService>().PlayBgm(Sounds.Water);
        }

        private void Update()
        {
            _stateMachine.CurrentState.UpdateState();

            if (Keyboard.current != null && Keyboard.current.oKey.wasPressedThisFrame && _stateMachine.CurrentState == _stateMachine.StateDict[State.Idle])
                _stateMachine.ChangeState(State.Catch);
        }

        private void OnDestroy()
        {
            if (_stateMachine.CurrentState != _stateMachine.StateDict[State.Idle])
                _stateMachine.CurrentState.Exit();
        }

        public void PlaySfx(SoundClipSO clip) => ServiceLocator.Get<IAudioService>().PlaySfx(clip);

        public void TryPlayBird()
        {
            if (UnityEngine.Random.value < Time.deltaTime / 9f)
                PlaySfx(Sounds.RandomBird);
        }

    }
}
