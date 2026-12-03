using UnityEngine;
using Works.RYU.Script.MiniGame.Board;

namespace Works.RYU.Script.MiniGame.Strategy.Flow
{
    // 역전: 띠는 무지개 위에 고정, 무지개 자체가 흔들림 (기준선은 Wander와 조합)
    [CreateAssetMenu(menuName = "SO/Reel/Flow/Static")]
    public class StaticFlowSO : FlowStrategySO
    {
        [SerializeField] private ReelDirection direction = ReelDirection.Clockwise;
        [SerializeField] private float swayAngle = 20f;
        [SerializeField] private float swaySpeed = 0.8f;

        public override void Begin(ReelBoard board)
        {
            var lane = new ReelLane(direction, 0f, 1f);
            board.Lanes.Add(lane);
            LayOut(board, lane, lane.Sign > 0 ? 0f : 1f);
        }

        public override void Tick(ReelBoard board, float dt) =>
            board.ViewOffset = swayAngle * Mathf.Sin(board.Time * swaySpeed);
    }
}
