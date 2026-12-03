using UnityEngine;

namespace Works.BK._00_Script.SO
{
    [CreateAssetMenu(fileName = "StageData", menuName = "SO/StageDataSO", order = 0)]
    public class StageDataSO : ScriptableObject
    {
        public string id;
        public string displayName;
        public Sprite thumbnail;
        public int unlockCost;
        public StageDataSO previousStage;
        public SpawnTableSO spawnTable;
        public Material waterMaterial;
        public Material skybox;
        public Color sunColor = Color.white;
        public float sunIntensity = 1f;
    }
}