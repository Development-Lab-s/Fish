using Works.RYU.Script.MiniGame.Board;
using Works.RYU.Script.MiniGame.Rod;

namespace Works.RYU.Script.MiniGame
{
    public class ReelJudge
    {
        private const float GreenRate = 0.06f;
        private const float RedRate = 0.02f;

        private readonly RodSO _rod;

        public ReelJudge(RodSO rod) => _rod = rod;

        public float Evaluate(ReelBoard board, float rotation)
        {
            if (rotation == 0f) return 0f;

            float amount = System.Math.Abs(rotation);
            float delta = 0f;

            foreach (ReferencePoint r in board.References)
            {
                ReelBand band = board.AnyBandAt(r.Position);
                if (band == null) continue;

                if (band.Color == BandColor.Green)
                    delta -= amount * GreenRate * _rod.GreenMultiplier;
                else if (band.Color == BandColor.Red)
                    delta += _rod.RedBecomesGray ? 0f : amount * RedRate * _rod.RedMultiplier;
            }
            return delta;
        }

        public bool TryYellowBonus(ReelBoard board)
        {
            foreach (ReferencePoint r in board.References)
            {
                ReelBand band = board.AnyBandAt(r.Position);
                if (band is { Color: BandColor.Yellow, Used: false })
                {
                    band.Used = true;
                    return true;
                }
            }
            return false;
        }
    }
}
