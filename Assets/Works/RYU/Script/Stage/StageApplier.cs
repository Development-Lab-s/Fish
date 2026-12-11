using HardArtcore.ShoreLine;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Works.BK._00_Script.SO;

namespace Works.RYU.Script.Stage
{
    public class StageApplier : MonoBehaviour
    {
        private static readonly int SunDirectionId = Shader.PropertyToID("_FishSunDirection");

        [SerializeField] private StageDataSO[] stages;
        [SerializeField] private PlayerSaveSO playerSave;
        [SerializeField] private WaterSurface water;
        [SerializeField] private Light sun;
        [SerializeField] private Volume postVolume;
        [Tooltip("우클릭 > Preview Stage 로 에디터에서 미리 볼 스테이지 번호")]
        [SerializeField] private int previewStage;

        public StageDataSO Current { get; private set; }
        public StageDataSO[] Stages => stages;
        public PlayerSaveSO Save => playerSave;

        private void Awake()
        {
            playerSave.Load();
        }

        private void Start()
        {
            EnableCameraPost();
            Apply(stages[Mathf.Clamp(playerSave.nowStage, 0, stages.Length - 1)]);
        }

        public void Apply(StageDataSO stage)
        {
            Current = stage;
            water.GetComponent<MeshRenderer>().sharedMaterial = stage.waterMaterial;
            water.RefreshWaveCache();
            RenderSettings.skybox = stage.skybox;
            ApplySun(stage);
            ApplyAtmosphere(stage);
            ApplyPost(stage);
            DynamicGI.UpdateEnvironment();
        }

        private void ApplySun(StageDataSO stage)
        {
            sun.color = stage.sunColor;
            sun.intensity = stage.sunIntensity;
            sun.transform.rotation = Quaternion.Euler(stage.sunEuler);
            sun.shadows = LightShadows.Soft;
            sun.shadowStrength = stage.shadowStrength;

            Vector3 toSun = -sun.transform.forward;
            Shader.SetGlobalVector(SunDirectionId, new Vector4(toSun.x, toSun.y, toSun.z, 1f));
        }

        private static void ApplyAtmosphere(StageDataSO stage)
        {
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = stage.fogColor;
            RenderSettings.fogStartDistance = stage.fogStart;
            RenderSettings.fogEndDistance = stage.fogEnd;

            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = stage.ambientSky;
            RenderSettings.ambientEquatorColor = stage.ambientEquator;
            RenderSettings.ambientGroundColor = stage.ambientGround;
        }

        private void ApplyPost(StageDataSO stage)
        {
            if (postVolume == null)
            {
                postVolume = gameObject.AddComponent<Volume>();
                postVolume.isGlobal = true;
            }

            postVolume.sharedProfile = stage.postProfile;
            postVolume.enabled = stage.postProfile != null;
        }

        private static void EnableCameraPost()
        {
            Camera cam = Camera.main;
            if (cam == null) return;

            UniversalAdditionalCameraData data = cam.GetUniversalAdditionalCameraData();
            data.renderPostProcessing = true;
            data.renderShadows = true;
        }

        [ContextMenu("Preview Stage")]
        private void PreviewStage()
        {
            if (stages == null || stages.Length == 0) return;
            EnableCameraPost();
            Apply(stages[Mathf.Clamp(previewStage, 0, stages.Length - 1)]);
        }

        public void Move(int index)
        {
            playerSave.nowStage = index;
            Apply(stages[index]);
            playerSave.Save();
        }

        public FishDataSO FindFish(string fishId)
        {
            foreach (StageDataSO stage in stages)
                foreach (SpawnTableSO.Entry entry in stage.spawnTable.entries)
                    if (entry.fishData.id == fishId)
                        return entry.fishData;
            return null;
        }
    }
}
