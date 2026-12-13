using UnityEngine;
using Works.RYU.Script.MiniGame.Board;

namespace Works.RYU.Script.MiniGame.Strategy.Flow
{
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
            board.ViewOffset = swayAngle * Mathf.Sin(board.Time * swaySpeed * board.FlowSpeedMultiplier);
    }
}
