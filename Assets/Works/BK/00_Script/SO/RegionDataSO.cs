using UnityEngine;

namespace Works.BK._00_Script.SO
{
    [CreateAssetMenu(fileName = "RegionData", menuName = "SO/RegionDataSO", order = 0)]
    public class RegionDataSO : ScriptableObject
    {
        public string id;
        public string displayName;
        public Sprite thumbnail;
        public int unlockCost;
        public RegionDataSO previousRegion;
        public SpawnTableSO spawnTable;
    }
}