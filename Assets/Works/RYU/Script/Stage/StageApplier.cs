using HardArtcore.ShoreLine;
using UnityEngine;
using Works.BK._00_Script.SO;

namespace Works.RYU.Script.Stage
{
    public class StageApplier : MonoBehaviour
    {
        [SerializeField] private StageDataSO[] stages;
        [SerializeField] private PlayerSaveSO playerSave;
        [SerializeField] private WaterSurface water;
        [SerializeField] private Light sun;

        public StageDataSO Current { get; private set; }

        private void Start()
        {
            playerSave.Load();
            Apply(stages[Mathf.Clamp(playerSave.nowStage, 0, stages.Length - 1)]);
        }

        public void Apply(StageDataSO stage)
        {
            Current = stage;
            water.GetComponent<MeshRenderer>().sharedMaterial = stage.waterMaterial;
            water.RefreshWaveCache();
            RenderSettings.skybox = stage.skybox;
            sun.color = stage.sunColor;
            sun.intensity = stage.sunIntensity;
            DynamicGI.UpdateEnvironment();
        }
    }
}
