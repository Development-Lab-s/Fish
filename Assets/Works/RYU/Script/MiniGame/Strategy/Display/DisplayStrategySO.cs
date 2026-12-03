using UnityEngine;
using Works.RYU.Script.MiniGame.Board;

namespace Works.RYU.Script.MiniGame.Strategy.Display
{
    // 화면 표시 방식 (기본 = 그대로 보임). 판정에는 관여하지 않고 View만 사용한다.
    [CreateAssetMenu(menuName = "SO/Reel/Display/Normal")]
    public class DisplayStrategySO : ScriptableObject
    {
        public virtual float BandAlpha(ReelBand band, ReelBoard board) => 1f;
        public virtual bool VibrateOnGreen => false;
        public virtual float TrailLength => 0f;
    }
}
