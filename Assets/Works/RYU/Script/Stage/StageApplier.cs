using HardArtcore.ShoreLine;
using UnityEngine;
using UnityEngine.Rendering;
using Works.BK._00_Script.SO;

namespace Works.RYU.Script.Stage
{
    public class StageApplier : MonoBehaviour
    {
        private static readonly int SunDirectionId = Shader.PropertyToID("_FishSunDirection");

        [SerializeField] private StageDataSO[] stages;
        [SerializeField] private PlayerSaveSO playerSave;
        [SerializeField] private FishListSO fishList;
        [SerializeField] private CaughtListSO caughtList;
        [SerializeField] private WaterSurface water;
        [SerializeField] private Light sun;
        [SerializeField] private Volume postVolume;
        [SerializeField] private GameObject[] maps;
        [Tooltip("우클릭 > Preview Stage 로 에디터에서 미리 볼 스테이지 번호")]
        [SerializeField] private int previewStage;

        public StageDataSO Current { get; private set; }
        public StageDataSO[] Stages => stages;
        public PlayerSaveSO Save => playerSave;
        public FishListSO FishList => fishList;
        public CaughtListSO Caught => caughtList;

        private void Awake()
        {
            playerSave.Load();
            caughtList.Load();
        }

        public void AddCatch(CaughtFish fish)
        {
            playerSave.AddCatch(fish);
            caughtList.Record(fish);
        }

        private void Start()
        {
            Apply(stages[Mathf.Clamp(playerSave.nowStage, 0, stages.Length - 1)]);
        }

        public void Apply(StageDataSO stage)
        {
            Current = stage;
            water.GetComponent<MeshRenderer>().sharedMaterial = stage.waterMaterial;
            water.RefreshWaveCache();
            RenderSettings.skybox = stage.skybox;
            ApplyLighting(stage);
            ApplyMap(stage);
            DynamicGI.UpdateEnvironment();
        }

        private void ApplyMap(StageDataSO stage)
        {
            int index = System.Array.IndexOf(stages, stage);
            for (int i = 0; i < maps.Length; i++)
                maps[i].SetActive(i == index);
        }

        private void ApplyLighting(StageDataSO stage)
        {
            sun.color = stage.sunColor;
            sun.intensity = stage.sunIntensity;
            sun.transform.rotation = Quaternion.Euler(stage.sunAngle);
            sun.shadowStrength = stage.shadowStrength;

            Vector3 toSun = -sun.transform.forward;
            Shader.SetGlobalVector(SunDirectionId, new Vector4(toSun.x, toSun.y, toSun.z, 1f));
            RenderSettings.fogColor = stage.fogColor;
            RenderSettings.fogStartDistance = stage.fogStart;
            RenderSettings.fogEndDistance = stage.fogEnd;

            RenderSettings.ambientSkyColor = stage.ambientSky;
            RenderSettings.ambientEquatorColor = stage.ambientEquator;
            RenderSettings.ambientGroundColor = stage.ambientGround;

            postVolume.sharedProfile = stage.postProfile;
        }

        [ContextMenu("Preview Stage")]
        private void PreviewStage()
        {
            if (stages == null || stages.Length == 0) return;
            Apply(stages[Mathf.Clamp(previewStage, 0, stages.Length - 1)]);
        }

        public void Move(int index)
        {
            playerSave.nowStage = index;
            Apply(stages[index]);
            playerSave.Save();
        }

        public FishDataSO FindFish(string fishId) => fishList.Find(fishId);
    }
}
