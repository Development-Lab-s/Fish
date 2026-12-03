using UnityEngine;

namespace Works.RYU.Script.MiniGame.Strategy.Display
{
    // 잔상: 초록이 지나간 뒤 흔적이 남음
    [CreateAssetMenu(menuName = "SO/Reel/Display/Afterimage")]
    public class AfterimageDisplaySO : DisplayStrategySO
    {
        [SerializeField] private float trailLength = 0.15f;

        public override float TrailLength => trailLength;
    }
}
