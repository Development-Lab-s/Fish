using UnityEngine;
using Works.RYU.Script.MiniGame.Board;

namespace Works.RYU.Script.MiniGame.Strategy.Flow
{
    // 보름달: 원 한 바퀴, 띠가 계속 공전
    [CreateAssetMenu(menuName = "SO/Reel/Flow/Orbit")]
    public class OrbitFlowSO : FlowStrategySO
    {
        [SerializeField] private ReelDirection direction = ReelDirection.Clockwise;
        [SerializeField] private float speed = 0.15f;

        public override void Begin(ReelBoard board)
        {
            board.Loop = true;
            var lane = new ReelLane(direction, 0f, 1f);
            board.Lanes.Add(lane);
            LayOut(board, lane, 0f);
        }

        public override void Tick(ReelBoard board, float dt)
        {
            foreach (ReelLane lane in board.Lanes)
            foreach (ReelBand band in lane.Bands)
            {
                band.Head = Mathf.Repeat(band.Head + lane.Sign * speed * dt, 1f);
                lane.UpdateBounds(band, board.LengthScale);
            }
        }
    }
}
