using UnityEngine;

namespace Works.RYU.Script.MiniGame.Strategy.Display
{
    [CreateAssetMenu(menuName = "SO/Reel/Display/Afterimage")]
    public class AfterimageDisplaySO : DisplayStrategySO
    {
        [SerializeField] private float trailLength = 0.15f;

        public override float TrailLength => trailLength;
    }
}
