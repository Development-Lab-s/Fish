using UnityEngine;
using Works.RYU.Script.MiniGame.Strategy.Display;
using Works.RYU.Script.MiniGame.Strategy.Flow;
using Works.RYU.Script.MiniGame.Strategy.Reference;

namespace Works.RYU.Script.MiniGame.Rod
{
    [CreateAssetMenu(menuName = "SO/Reel/Rod")]
    public class RodSO : ScriptableObject
    {
        [field: SerializeField] public string DisplayName { get; private set; }
        [field: SerializeField, TextArea] public string Description { get; private set; }
        [field: SerializeField] public int Price { get; private set; }
        [field: SerializeField, Range(1, 3)] public int Grade { get; private set; } = 1;
        [field: SerializeField] public ReferenceStrategySO Reference { get; private set; }
        [field: SerializeField] public FlowStrategySO Flow { get; private set; }
        [field: SerializeField] public DisplayStrategySO Display { get; private set; }

        [field: SerializeField] public float GreenMultiplier { get; private set; } = 1f;
        [field: SerializeField] public float RedMultiplier { get; private set; } = 1f;
        [field: SerializeField] public bool RedBecomesGray { get; private set; }   // 안전
    }
}
