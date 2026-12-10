using UnityEngine;
using Works.RYU.Script.MiniGame.Board;

namespace Works.RYU.Script.MiniGame.Strategy.Display
{
    [CreateAssetMenu(menuName = "SO/Reel/Display/Fog")]
    public class FogDisplaySO : DisplayStrategySO
    {
        [SerializeField] private float radius = 0.15f;

        public override float BandAlpha(ReelBand band, ReelBoard board)
        {
            foreach (ReferencePoint r in board.References)
                if (band.Max >= r.Position - radius && band.Min <= r.Position + radius)
                    return 0f;
            return 1f;
        }
    }
}
