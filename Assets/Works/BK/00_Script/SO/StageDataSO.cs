using UnityEngine;
using UnityEngine.Rendering;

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

        [Header("Lighting")]
        public Color sunColor = Color.white;
        public float sunIntensity = 1f;
        public Vector3 sunAngle = new(35f, 210f, 0f);
        public float shadowStrength = 0.8f;
        public Color fogColor = Color.gray;
        public float fogStart = 15f;
        public float fogEnd = 550f;
        public Color ambientSky = Color.gray;
        public Color ambientEquator = Color.gray;
        public Color ambientGround = Color.gray;
        public VolumeProfile postProfile;
    }
}
