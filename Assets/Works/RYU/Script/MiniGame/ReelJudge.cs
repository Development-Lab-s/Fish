using Works.RYU.Script.MiniGame.Board;
using Works.RYU.Script.MiniGame.Rod;

namespace Works.RYU.Script.MiniGame
{
    // 판정 규칙: "회전 방향이 줄을 고르고, 그 줄에서 기준선 위 띠 색이 결과를 정한다."
    public class ReelJudge
    {
        // 1도당 게이지 변화. 초록에서 한 바퀴 = -21.6, 빨강에서 한 바퀴 = +7.2
        private const float GreenRate = 0.06f;
        private const float RedRate = 0.02f;

        private readonly RodSO _rod;

        public ReelJudge(RodSO rod) => _rod = rod;

        // 게이지 변화량 (음수 = 좋음). 기준선마다 더하므로 쌍둥이는 둘 다 잡으면 2배.
        public float Evaluate(ReelBoard board, float rotation)
        {
            if (rotation == 0f) return 0f;

            ReelDirection dir = rotation > 0f ? ReelDirection.Clockwise : ReelDirection.CounterClockwise;
            float amount = System.Math.Abs(rotation);
            ReelLane lane = board.LaneFor(dir);
            bool wrongDir = lane == null;   // 이 방향으로 흐르는 줄이 없음 = 반대로 돌리는 중
            float delta = 0f;

            foreach (ReferencePoint r in board.References)
            {
                ReelBand band = wrongDir ? board.AnyBandAt(r.Position) : lane.BandAt(r.Position, board.Loop);
                if (band == null) continue;

                if (band.Color == BandColor.Green && !wrongDir)
                    delta -= amount * GreenRate * _rod.GreenMultiplier;
                else if (band.Color == BandColor.Red || band.Color == BandColor.Green)
                    delta += _rod.RedBecomesGray ? 0f : amount * RedRate * _rod.RedMultiplier;
            }
            return delta;
        }

        // 노랑 위에서 폰을 들면 띠 하나당 1회 보너스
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
