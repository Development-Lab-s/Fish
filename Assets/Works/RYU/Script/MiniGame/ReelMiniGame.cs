using System.Collections.Generic;
using UnityEngine;
using Works.BK._00_Script.SO;
using Works.RYU.Script.EventChannel;
using Works.RYU.Script.EventChannel.SO;
using Works.RYU.Script.MiniGame.Board;
using Works.RYU.Script.MiniGame.Rod;

namespace Works.RYU.Script.MiniGame
{
    public class ReelMiniGame : MonoBehaviour
    {
        [SerializeField] private ReelDial dial;

        [SerializeField] private GameEventSO startEvent;
        [SerializeField] private BoolEventSO resultEvent;
        [SerializeField] private SensorController sensor;

        [SerializeField] private RodSO[] rods;
        [SerializeField] private PlayerSaveSO save;
        [SerializeField] private float gaugeMax = 100f;
        [SerializeField] private float gaugeStart = 50f;

        public float Gauge { get; private set; }
        public float GaugeMax { get; private set; }
        public bool IsPlaying { get; private set; }
        public FishDataSO Fish { get; set; }
        public ReelBoard Board { get; private set; }
        public RodSO[] Rods => rods;
        public RodSO Rod => rods[save.nowRod];
        public ReelDial Dial => dial;
        public float LastJudge { get; private set; }  
        public bool IsTurning { get; private set; }
        public bool YellowHit { get; private set; }
        public float LastRotation { get; private set; }  

        private const float MaxTurnsPerSecond = 5f;
        private const float MinTurnsPerSecond = 0.15f;   
        private const float TurnSmoothing = 20f;         
        private float _turnSpeed;                        

        private static readonly BandSpec[] DefaultPattern =
        {
            new() { color = BandColor.Red, length = 0.5f },
            new() { color = BandColor.Green, length = 0.6f },
            new() { color = BandColor.Red, length = 0.5f },
            new() { color = BandColor.Green, length = 0.4f }
        };

        private ReelJudge _judge;
        private float _escapePerSecond;

        private void OnEnable() => startEvent.OnEventRaised += StartGame;
        private void OnDisable() => startEvent.OnEventRaised -= StartGame;

        private void StartGame()
        {
            IReadOnlyList<BandSpec> pattern = Fish && Fish.pattern is { Count: > 0 }
                ? Fish.pattern : DefaultPattern;
            Board = new ReelBoard(pattern, Fish ? Fish.reelSpeedMultiplier : 1f);
            Rod.Reference.Begin(Board);
            Rod.Flow.Begin(Board);
            _judge = new ReelJudge(Rod);

            Gauge = Fish && Fish.pullRequired > 0f ? Fish.pullRequired : gaugeStart;
            GaugeMax = gaugeStart > 0f ? gaugeMax * Gauge / gaugeStart : gaugeMax;
            _escapePerSecond = Fish ? Fish.escapePerSecond : 5f;
            LastJudge = LastRotation = 0f;
            IsTurning = YellowHit = false;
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

            Gauge += _escapePerSecond * dt;
            LastJudge = _judge.Evaluate(Board, rotated);
            Gauge += LastJudge;
            YellowHit = IsLifting() && _judge.TryYellowBonus(Board);
            if (YellowHit)
                Gauge -= 15f;

            CheckResult();
        }

        private bool IsLifting() => sensor.AngleRise(0.4f) >= 8f;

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
            else if (Gauge >= GaugeMax)
                Finish(false);
        }

        private void Finish(bool success)
        {
            Gauge = Mathf.Clamp(Gauge, 0f, GaugeMax);
            IsPlaying = false;
            resultEvent.Raise(success);
        }
    }
}
