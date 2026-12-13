using UnityEngine;
using Works.RYU.Script.MiniGame.Board;

namespace Works.RYU.Script.MiniGame.Strategy.Flow
{
    public enum SpawnSide { Right, Left, Both }

    [CreateAssetMenu(menuName = "SO/Reel/Flow/Stream")]
    public class StreamFlowSO : FlowStrategySO
    {
        [SerializeField] private SpawnSide side = SpawnSide.Right;
        [SerializeField] protected float speed = 0.25f;

        protected virtual float Speed(float time) => speed;
        protected virtual float LengthScale(float time) => 1f;

        public override void Begin(ReelBoard board)
        {
            bool both = side == SpawnSide.Both;
            if (side != SpawnSide.Left)
                board.Lanes.Add(new ReelLane(ReelDirection.Clockwise, 1f, both ? 0.5f : 0f));
            if (side != SpawnSide.Right)
                board.Lanes.Add(new ReelLane(ReelDirection.CounterClockwise, 0f, both ? 0.5f : 1f));
        }

        public override void Tick(ReelBoard board, float dt)
        {
            board.LengthScale = LengthScale(board.Time);
            float move = Speed(board.Time) * board.FlowSpeedMultiplier * dt;

            foreach (ReelLane lane in board.Lanes)
            {
                foreach (ReelBand band in lane.Bands)
                {
                    band.Head += lane.Sign * move;
                    lane.UpdateBounds(band, board.LengthScale);
                }

                lane.Bands.RemoveAll(b => lane.Sign > 0 ? b.Min >= lane.End : b.Max <= lane.End);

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
