using UnityEngine;

namespace Works.RYU.Script.MiniGame.Strategy.Flow
{
    // 물결: 흐름 속도가 출렁임
    [CreateAssetMenu(menuName = "SO/Reel/Flow/Wave")]
    public class WaveFlowSO : StreamFlowSO
    {
        [SerializeField] private float amplitude = 0.7f;
        [SerializeField] private float frequency = 1.5f;

        protected override float Speed(float time) => speed * (1f + amplitude * Mathf.Sin(time * frequency));
    }
}
