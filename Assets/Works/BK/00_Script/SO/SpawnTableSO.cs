using UnityEngine;

namespace Works.BK._00_Script.SO
{
    [CreateAssetMenu(fileName = "SpawnTable", menuName = "SO/SpawnTableSO", order = 0)]
    public class SpawnTableSO : ScriptableObject
    {
        public FishDataSO fishData;
        public float weight;
    }
}