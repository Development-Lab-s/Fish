using UnityEngine;
using Works.RYU.Script.MiniGame.Board;

namespace Works.RYU.Script.MiniGame.Strategy.Flow
{
    public enum SpawnSide { Right, Left, Both }

    // 기본 흐름: 끝에서 띠가 끊김 없이 들어와 일정 속도로 흐름.
    // 물결/고무줄은 Speed/LengthScale만 바꿔서 상속한다 (개방-폐쇄 원칙).
    [CreateAssetMenu(menuName = "SO/Reel/Flow/Stream")]
    public class StreamFlowSO : FlowStrategySO
    {
        [SerializeField] private SpawnSide side = SpawnSide.Right;
        [SerializeField] protected float speed = 0.25f;

        protected virtual float Speed(float time) => speed;
        protected virtual float LengthScale(float time) => 1f;

        public override void Begin(ReelBoard board)
        {
            // 양쪽에서 오면 각 줄은 가운데까지만 흐른다
            bool both = side == SpawnSide.Both;
            if (side != SpawnSide.Left)
                board.Lanes.Add(new ReelLane(ReelDirection.Clockwise, 1f, both ? 0.5f : 0f));
            if (side != SpawnSide.Right)
                board.Lanes.Add(new ReelLane(ReelDirection.CounterClockwise, 0f, both ? 0.5f : 1f));
        }

        public override void Tick(ReelBoard board, float dt)
        {
            board.LengthScale = LengthScale(board.Time);
            float move = Speed(board.Time) * dt;

            foreach (ReelLane lane in board.Lanes)
            {
                foreach (ReelBand band in lane.Bands)
                {
                    band.Head += lane.Sign * move;
                    lane.UpdateBounds(band, board.LengthScale);
                }

                // 끝을 완전히 지난 띠 제거
                lane.Bands.RemoveAll(b => lane.Sign > 0 ? b.Min >= lane.End : b.Max <= lane.End);

                // 마지막 띠의 꼬리가 시작점 안으로 들어오면 다음 띠 생성 (끊김 없는 띠)
                ReelBand last = lane.Bands.Count > 0 ? lane.Bands[^1] : null;
                bool entered = last == null || (lane.Sign > 0 ? last.Min >= lane.Start : last.Max <= lane.Start);
                if (entered && board.Pattern.Count > 0)
                    Spawn(board, lane, last);
            }
        }

        private static void Spawn(ReelBoard board, ReelLane lane, ReelBand last)
        {
            BandSpec spec = board.Pattern[lane.NextSpec];
            lane.NextSpec = (lane.NextSpec + 1) % board.Pattern.Count;

            float head = last == null ? lane.Start : (lane.Sign > 0 ? last.Min : last.Max);
            var band = new ReelBand { Color = spec.color, Length = spec.length, Head = head };
            lane.UpdateBounds(band, board.LengthScale);
            lane.Bands.Add(band);
        }
    }
}
