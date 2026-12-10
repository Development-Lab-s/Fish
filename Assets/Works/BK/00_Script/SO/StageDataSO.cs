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
        public Color sunColor = Color.white;
        public float sunIntensity = 1f;

        [Header("Mood")]
        public Vector3 sunEuler = new(35f, 210f, 0f);
        [Range(0f, 1f)] public float shadowStrength = 0.8f;
        public Color fogColor = new(0.85f, 0.85f, 0.85f);
        public float fogStart = 15f;
        public float fogEnd = 550f;
        public Color ambientSky = new(0.6f, 0.68f, 0.8f);
        public Color ambientEquator = new(0.6f, 0.6f, 0.6f);
        public Color ambientGround = new(0.3f, 0.28f, 0.25f);
        public VolumeProfile postProfile;
    }
}
