using UnityEngine;
using Works.RYU.Script.MiniGame.Board;

namespace Works.RYU.Script.MiniGame.Strategy.Flow
{
    // 띠가 어떻게 나타나고 흐르는가.
    public abstract class FlowStrategySO : ScriptableObject
    {
        public abstract void Begin(ReelBoard board);
        public abstract void Tick(ReelBoard board, float dt);

        // 패턴을 위치 start부터 한 줄로 깔아둔다 (보름달 / 역전용)
        protected static void LayOut(ReelBoard board, ReelLane lane, float start)
        {
            float pos = start;
            foreach (BandSpec spec in board.Pattern)
            {
                var band = new ReelBand { Color = spec.color, Length = spec.length, Head = pos + lane.Sign * spec.length };
                lane.Bands.Add(band);
                lane.UpdateBounds(band, board.LengthScale);
                pos = band.Head;
            }
        }
    }
}
