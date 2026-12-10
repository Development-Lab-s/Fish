using UnityEngine;
using Works.RYU.Script.MiniGame.Board;

namespace Works.RYU.Script.MiniGame.Strategy.Display
{
    [CreateAssetMenu(menuName = "SO/Reel/Display/Normal")]
    public class DisplayStrategySO : ScriptableObject
    {
        public virtual float BandAlpha(ReelBand band, ReelBoard board) => 1f;
        public virtual bool VibrateOnGreen => false;
        public virtual float TrailLength => 0f;
    }
}
