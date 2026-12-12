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
        [SerializeField] private GameObject[] maps;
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
            ApplyLighting(stage.id);
            ApplyMap(stage);
            DynamicGI.UpdateEnvironment();
        }

        private void ApplyMap(StageDataSO stage)
        {
            int index = System.Array.IndexOf(stages, stage);
            for (int i = 0; i < maps.Length; i++)
                maps[i].SetActive(i == index);
        }

        private void ApplyLighting(string stageId)
        {
            var (sunColor, sunIntensity, sunEuler, shadowStrength,
                fogColor, fogStart, fogEnd,
                ambientSky, ambientEquator, ambientGround, profileName) = stageId switch
            {
                "stage01" => (
                    new Color(1f, 0.88f, 0.7f), 1.25f, new Vector3(30f, 205f, 0f), 0.75f,
                    new Color(0.95f, 0.88f, 0.78f), 15f, 550f,
                    new Color(0.62f, 0.72f, 0.9f), new Color(0.85f, 0.78f, 0.68f), new Color(0.38f, 0.34f, 0.28f), "VP_OldPond"),
                "stage02" => (
                    new Color(1f, 0.62f, 0.4f), 1f, new Vector3(9f, 195f, 0f), 0.7f,
                    new Color(0.88f, 0.6f, 0.48f), 10f, 450f,
                    new Color(0.5f, 0.48f, 0.7f), new Color(0.8f, 0.55f, 0.45f), new Color(0.3f, 0.22f, 0.2f), "VP_JungleRiver"),
                "stage03" => (
                    new Color(0.6f, 0.7f, 1f), 0.45f, new Vector3(32f, 160f, 0f), 0.55f,
                    new Color(0.12f, 0.16f, 0.27f), 10f, 420f,
                    new Color(0.18f, 0.24f, 0.42f), new Color(0.12f, 0.15f, 0.25f), new Color(0.05f, 0.05f, 0.08f), "VP_Harbor"),
                "stage04" => (
                    new Color(1f, 0.96f, 0.88f), 1.4f, new Vector3(55f, 165f, 0f), 0.8f,
                    new Color(0.8f, 0.92f, 0.98f), 20f, 650f,
                    new Color(0.6f, 0.78f, 1f), new Color(0.75f, 0.85f, 0.88f), new Color(0.55f, 0.5f, 0.4f), "VP_TropicalIsland"),
                "stage05" => (
                    new Color(0.8f, 0.84f, 0.9f), 0.75f, new Vector3(45f, 200f, 0f), 0.35f,
                    new Color(0.68f, 0.72f, 0.77f), 8f, 380f,
                    new Color(0.6f, 0.66f, 0.74f), new Color(0.55f, 0.58f, 0.62f), new Color(0.3f, 0.32f, 0.34f), "VP_OpenSea"),
                _ => (
                    Color.white, 1f, new Vector3(35f, 210f, 0f), 0.8f,
                    new Color(0.85f, 0.85f, 0.85f), 15f, 550f,
                    new Color(0.6f, 0.68f, 0.8f), new Color(0.6f, 0.6f, 0.6f), new Color(0.3f, 0.28f, 0.25f), null)
            };

            sun.color = sunColor;
            sun.intensity = sunIntensity;
            sun.transform.rotation = Quaternion.Euler(sunEuler);
            sun.shadows = LightShadows.Soft;
            sun.shadowStrength = shadowStrength;

            Vector3 toSun = -sun.transform.forward;
            Shader.SetGlobalVector(SunDirectionId, new Vector4(toSun.x, toSun.y, toSun.z, 1f));
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = fogColor;
            RenderSettings.fogStartDistance = fogStart;
            RenderSettings.fogEndDistance = fogEnd;

            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = ambientSky;
            RenderSettings.ambientEquatorColor = ambientEquator;
            RenderSettings.ambientGroundColor = ambientGround;

            ApplyPost(profileName == null ? null : Resources.Load<VolumeProfile>($"StageProfiles/{profileName}"));
        }

        private void ApplyPost(VolumeProfile profile)
        {
            if (postVolume == null)
            {
                postVolume = gameObject.AddComponent<Volume>();
                postVolume.isGlobal = true;
            }

            postVolume.sharedProfile = profile;
            postVolume.enabled = profile != null;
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
