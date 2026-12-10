using System.Collections.Generic;
using UnityEngine;
using Works.BK._00_Script.SO;
using Works.RYU.Script.EventChannel;
using Works.RYU.Script.EventChannel.SO;
using Works.RYU.Script.MiniGame.Board;
using Works.RYU.Script.MiniGame.Rod;
using Works.RYU.Script.PlayerInput;

namespace Works.RYU.Script.MiniGame
{
    public class ReelMiniGame : MonoBehaviour
    {
        [SerializeField] private ReelDial dial;

        [SerializeField] private GameEventSO startEvent;
        [SerializeField] private BoolEventSO resultEvent;
        [SerializeField] private PlayerInputSO playerInput;

        [SerializeField] private RodSO[] rods;
        [SerializeField] private PlayerSaveSO save;
        [SerializeField] private float gaugeMax = 100f;
        [SerializeField] private float gaugeStart = 50f;
        [SerializeField] private List<BandSpec> pattern = new();   

        public float Gauge { get; private set; }
        public float GaugeMax => gaugeMax;
        public bool IsPlaying { get; private set; }
        public ReelBoard Board { get; private set; }
        public RodSO[] Rods => rods;
        public RodSO Rod => rods[save.nowRod];
        public ReelDial Dial => dial;
        public float LastJudge { get; private set; }  
        public bool IsTurning { get; private set; }
        public float LastRotation { get; private set; }  

        private const float MaxTurnsPerSecond = 5f;
        private const float MinTurnsPerSecond = 0.15f;   
        private const float TurnSmoothing = 20f;         
        private float _turnSpeed;                        

        private ReelJudge _judge;

        private void OnEnable() => startEvent.OnEventRaised += StartGame;
        private void OnDisable() => startEvent.OnEventRaised -= StartGame;

        private void StartGame()
        {
            Board = new ReelBoard(pattern);
            Rod.Reference.Begin(Board);
            Rod.Flow.Begin(Board);
            _judge = new ReelJudge(Rod);

            Gauge = gaugeStart;
            dial.ResetDial();
            _turnSpeed = 0f;
            IsPlaying = true;
        }

        private void Update()
        {
            if (!IsPlaying)
                return;

            float dt = Time.deltaTime;
            float rotated = ReadRotation(dt);
            LastRotation = rotated;
            IsTurning = rotated != 0f;

            Board.Time += dt;
            Rod.Flow.Tick(Board, dt);
            Rod.Reference.Tick(Board, rotated, dt);

            Gauge += 5f * dt;
            LastJudge = _judge.Evaluate(Board, rotated);
            Gauge += LastJudge;
            if (IsLifting() && _judge.TryYellowBonus(Board))
                Gauge -= 15f;

            CheckResult();
        }

        private bool IsLifting() => playerInput.GyroRotation.x > 3f;

        private float ReadRotation(float dt)
        {
            if (dt <= 0f) return 0f;
            float raw = dial.ConsumeDelta() / dt;
            _turnSpeed = Mathf.Lerp(_turnSpeed, raw, 1f - Mathf.Exp(-dt * TurnSmoothing));

            float speed = Mathf.Clamp(_turnSpeed, -MaxTurnsPerSecond * 360f, MaxTurnsPerSecond * 360f);
            return Mathf.Abs(speed) < MinTurnsPerSecond * 360f ? 0f : speed * dt;
        }

        private void CheckResult()
        {
            if (Gauge <= 0f)
                Finish(true);
            else if (Gauge >= gaugeMax)
                Finish(false);
        }

        private void Finish(bool success)
        {
            Gauge = Mathf.Clamp(Gauge, 0f, gaugeMax);
            IsPlaying = false;
            resultEvent.Raise(success);
        }
    }
}
