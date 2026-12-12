using UnityEngine;
using Works.BK._00_Script.SO;
using Works.RYU.Script.Stage;
using Works.SUH._Scripts.Environment.Data;

namespace Works.SUH._Scripts.Environment
{
    public sealed class DayNightCycle : MonoBehaviour
    {
        private const float FullTurn = Mathf.PI * 2f;
        private const string LegacyStars = "_STARS";

        private static readonly int SunDirectionId = Shader.PropertyToID("_FishSunDirection");
        private static readonly int MoonDirectionId = Shader.PropertyToID("_FishMoonDirection");
        private static readonly int StarAxisId = Shader.PropertyToID("_FishStarAxis");
        private static readonly int NightId = Shader.PropertyToID("_FishNight");

        [SerializeField] private StageApplier applier;
        [SerializeField] private Light sun;
        [SerializeField] private DayCycleSO data;

        private StageDataSO _stage;
        private SkyMoment _stageMoment;
        private float _stageShadow;
        private float _settingYaw;
        private Material _sky;
        private float _phase;
        private float _refreshTimer;

        private void Start() => _phase = data.startPhase;

        private void LateUpdate()
        {
            if (applier.Current != _stage || RenderSettings.skybox != _sky)
                Adopt(applier.Current);

            _phase = Mathf.Repeat(_phase + Time.deltaTime / data.cycleSeconds, 1f);
            float angle = _phase * FullTurn;
            Vector3 toSun = OrbitPoint(angle);
            float elevation = Mathf.Asin(toSun.y) * Mathf.Rad2Deg;
            float night = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0f, -data.nightDepth, elevation));
            SkyMoment moment = SkyMoment.Lerp(data.Sample(_phase), _stageMoment, data.stageKeep * (1f - night));

            Shine(toSun, elevation, night, moment);
            moment.Paint(_sky);
            Tint(moment);
            PublishSky(angle, toSun, night);
            RefreshEnvironment();
        }

        private void OnDestroy()
        {
            Shader.SetGlobalFloat(NightId, 0f);
            Destroy(_sky);
        }

        private void Adopt(StageDataSO stage)
        {
            Material stageSky = RenderSettings.skybox;
            Destroy(_sky);
            _stage = stage;
            _stageMoment = SkyMoment.Of(stageSky, sun);
            _stageShadow = sun.shadowStrength;
            _settingYaw = sun.transform.eulerAngles.y;
            _sky = new Material(stageSky);
            _sky.DisableKeyword(LegacyStars);
            RenderSettings.skybox = _sky;
            _refreshTimer = 0f;
        }

        private Vector3 SettingPoint() => -(Quaternion.Euler(0f, _settingYaw, 0f) * Vector3.forward);

        private Vector3 NoonPoint() => Quaternion.AngleAxis(data.noonTilt, SettingPoint()) * Vector3.up;

        private Vector3 OrbitPoint(float angle) => -Mathf.Cos(angle) * SettingPoint() + Mathf.Sin(angle) * NoonPoint();

        private void Shine(Vector3 toSun, float elevation, float night, SkyMoment moment)
        {
            Vector3 toLight = elevation >= 0f ? toSun : -toSun;
            float horizonFade = Mathf.SmoothStep(0f, 1f, Mathf.Abs(elevation) / data.lightFadeAngle);

            sun.transform.rotation = Quaternion.LookRotation(-toLight);
            sun.color = moment.light;
            sun.intensity = moment.lightIntensity * horizonFade;
            sun.shadowStrength = _stageShadow * Mathf.Lerp(1f, data.nightShadow, night);
        }

        private static void Tint(SkyMoment moment)
        {
            RenderSettings.fogColor = moment.fog;
            RenderSettings.ambientSkyColor = moment.ambientSky;
            RenderSettings.ambientEquatorColor = moment.ambientEquator;
            RenderSettings.ambientGroundColor = moment.ambientGround;
        }

        private void PublishSky(float angle, Vector3 toSun, float night)
        {
            Vector3 toMoon = OrbitPoint(angle + (data.moonLead - 0.5f) * FullTurn);
            Vector3 starAxis = Vector3.Cross(NoonPoint(), SettingPoint());

            Shader.SetGlobalVector(SunDirectionId, new Vector4(toSun.x, toSun.y, toSun.z, 1f));
            Shader.SetGlobalVector(MoonDirectionId, toMoon);
            Shader.SetGlobalVector(StarAxisId, new Vector4(starAxis.x, starAxis.y, starAxis.z, -angle));
            Shader.SetGlobalFloat(NightId, night);
        }

        private void RefreshEnvironment()
        {
            _refreshTimer -= Time.deltaTime;
            if (_refreshTimer > 0f) return;

            _refreshTimer = data.environmentRefresh;
            DynamicGI.UpdateEnvironment();
        }
    }
}
