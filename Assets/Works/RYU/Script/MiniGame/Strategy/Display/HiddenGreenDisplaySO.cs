using UnityEngine;
using Works.RYU.Script.MiniGame.Board;

namespace Works.RYU.Script.MiniGame.Strategy.Display
{
    // 손맛: 초록이 안 보이고 진동으로만 알려줌
    [CreateAssetMenu(menuName = "SO/Reel/Display/HiddenGreen")]
    public class HiddenGreenDisplaySO : DisplayStrategySO
    {
        public override float BandAlpha(ReelBand band, ReelBoard board) =>
            band.Color == BandColor.Green ? 0f : 1f;

        public override bool VibrateOnGreen => true;
    }
}
