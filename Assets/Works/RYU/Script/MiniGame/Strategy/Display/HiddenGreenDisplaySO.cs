using UnityEngine;
using Works.RYU.Script.MiniGame.Board;

namespace Works.RYU.Script.MiniGame.Strategy.Display
{
    [CreateAssetMenu(menuName = "SO/Reel/Display/HiddenGreen")]
    public class HiddenGreenDisplaySO : DisplayStrategySO
    {
        public override float BandAlpha(ReelBand band, ReelBoard board) =>
            band.Color == BandColor.Green ? 0f : 1f;

        public override bool VibrateOnGreen => true;
    }
}
