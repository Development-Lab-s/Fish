using UnityEngine;
using Works.RYU.Script.MiniGame.Strategy.Display;
using Works.RYU.Script.MiniGame.Strategy.Flow;
using Works.RYU.Script.MiniGame.Strategy.Reference;

namespace Works.RYU.Script.MiniGame.Rod
{
    // 낚싯대 = 부품 조합 + 배율. 새 낚싯대는 코드 수정 없이 에셋으로 만든다.
    [CreateAssetMenu(menuName = "SO/Reel/Rod")]
    public class RodSO : ScriptableObject
    {
        [field: SerializeField] public string DisplayName { get; private set; }
        [field: SerializeField] public ReferenceStrategySO Reference { get; private set; }
        [field: SerializeField] public FlowStrategySO Flow { get; private set; }
        [field: SerializeField] public DisplayStrategySO Display { get; private set; }

        [field: SerializeField] public float GreenMultiplier { get; private set; } = 1f;
        [field: SerializeField] public float RedMultiplier { get; private set; } = 1f;
        [field: SerializeField] public bool RedBecomesGray { get; private set; }   // 안전
    }
}
