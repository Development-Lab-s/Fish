using System;
using DevLib.ServiceLocator;
using DevLib.SoundSystem.Runtime;
using UnityEngine;
using Works.RYU.Script.EventChannel;
using Works.RYU.Script.EventChannel.SO;
using Works.RYU.Script.FSM.States;
using Works.RYU.Script.PlayerInput;
using Works.RYU.Script.Sound;

namespace Works.RYU.Script.FSM
{
    [RequireComponent(typeof(SensorController))]
    public class FishingController : MonoBehaviour
    {
        [field: SerializeField] public float CastAngle { get; private set; } = 30f;
        [field: SerializeField] public float ChargeTime { get; private set; } = 2f;
        [field: SerializeField] public float ReadyDelay { get; private set; } = 0.5f;  // 차징 시작 후 이만큼 지나면 진동 → 그 뒤에 던질 수 있음
        [field: SerializeField] public float SwingAngle { get; private set; } = 20f;   // 최고점에서 이만큼 휘둘러야 던져짐
        [field: SerializeField] public float StrikeAngle { get; private set; } = 16f;  // 챔질: 0.3초 안에 이만큼 들어 올림
        [field: SerializeField] public float YankAngle { get; private set; } = 30f;    // 끌어올리기: 이만큼 뒤로 제침
        
        [field:SerializeField] public GameEventSO CastEvent { get; private set; }
        [field:SerializeField] public FailReasonEventSO FailedEvent { get; private set; }
        [field:SerializeField] public GameEventSO StartEvent { get; private set; }
        [field:SerializeField] public BoolEventSO ResultEvent { get; private set; }
        [field:SerializeField] public GameEventSO CatchEvent { get; private set; }     // 잡음 → 결과 화면 띄우기
        [field:SerializeField] public GameEventSO ConfirmEvent { get; private set; }   // 결과 화면 확인 버튼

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
        }

        public void PlaySfx(SoundClipSO clip) => ServiceLocator.Get<IAudioService>().PlaySfx(clip);

        // 조용한 때(대기, 입질 대기) 가끔 새소리. 평균 9초에 한 번
        public void TryPlayBird()
        {
            if (UnityEngine.Random.value < Time.deltaTime / 9f)
                PlaySfx(Sounds.RandomBird);
        }

    }
}
