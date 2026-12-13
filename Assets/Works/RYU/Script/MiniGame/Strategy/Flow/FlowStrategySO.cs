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
            float totalLength = 0f;
            foreach (BandSpec spec in board.Pattern)
                totalLength += spec.length;
            if (totalLength <= 0f) return;

            // Fit one complete pattern on fixed and circular boards.
            float pos = start;
            foreach (BandSpec spec in board.Pattern)
            {
                float length = spec.length / totalLength;
                var band = new ReelBand { Color = spec.color, Length = length, Head = pos + lane.Sign * length };
                lane.Bands.Add(band);
                lane.UpdateBounds(band, board.LengthScale);
                pos = band.Head;
            }
        }
    }
}
