using UnityEngine;
using Works.RYU.Script.MiniGame.Board;

namespace Works.RYU.Script.MiniGame.Strategy.Flow
{
    public abstract class FlowStrategySO : ScriptableObject
    {
        public abstract void Begin(ReelBoard board);
        public abstract void Tick(ReelBoard board, float dt);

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
