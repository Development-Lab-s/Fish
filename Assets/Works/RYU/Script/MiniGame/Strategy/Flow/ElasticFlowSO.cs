using UnityEngine;

namespace Works.RYU.Script.MiniGame.Strategy.Flow
{
    [CreateAssetMenu(menuName = "SO/Reel/Flow/Elastic")]
    public class ElasticFlowSO : StreamFlowSO
    {
        [SerializeField] private float amplitude = 0.5f;
        [SerializeField] private float frequency = 1f;

        protected override float LengthScale(float time) => 1f + amplitude * Mathf.Sin(time * frequency);
    }
}
