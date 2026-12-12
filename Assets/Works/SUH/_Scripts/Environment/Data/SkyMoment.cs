using System;
using UnityEngine;
using Works.BK._00_Script.SO;

namespace Works.SUH._Scripts.Environment.Data
{
    [Serializable]
    public struct SkyMoment
    {
        private static readonly int TopId = Shader.PropertyToID("_TopColor");
        private static readonly int HorizonId = Shader.PropertyToID("_HorizonColor");
        private static readonly int BottomId = Shader.PropertyToID("_BottomColor");
        private static readonly int SunGlowId = Shader.PropertyToID("_SunColor");
        private static readonly int CloudLitId = Shader.PropertyToID("_CloudColor");
        private static readonly int CloudShadeId = Shader.PropertyToID("_CloudShadeColor");

        [field: SerializeField] public float phase { get; private set; }
        [field: SerializeField] public Color skyTop { get; private set; }
        [field: SerializeField] public Color skyHorizon { get; private set; }
        [field: SerializeField] public Color skyBottom { get; private set; }
        [field: SerializeField] public Color sunGlow { get; private set; }
        [field: SerializeField] public Color cloudLit { get; private set; }
        [field: SerializeField] public Color cloudShade { get; private set; }
        [field: SerializeField] public Color light { get; private set; }
        [field: SerializeField] public float lightIntensity { get; private set; }
        [field: SerializeField] public Color fog { get; private set; }
        [field: SerializeField] public Color ambientSky { get; private set; }
        [field: SerializeField] public Color ambientEquator { get; private set; }
        [field: SerializeField] public Color ambientGround { get; private set; }

        public static SkyMoment Of(StageDataSO stage)
        {
            Material sky = stage.skybox;
            return new SkyMoment
            {
                skyTop = sky.GetColor(TopId),
                skyHorizon = sky.GetColor(HorizonId),
                skyBottom = sky.GetColor(BottomId),
                sunGlow = sky.GetColor(SunGlowId),
                cloudLit = sky.GetColor(CloudLitId),
                cloudShade = sky.GetColor(CloudShadeId),
                light = stage.sunColor,
                lightIntensity = stage.sunIntensity,
                fog = stage.fogColor,
                ambientSky = stage.ambientSky,
                ambientEquator = stage.ambientEquator,
                ambientGround = stage.ambientGround
            };
        }

        public static SkyMoment Lerp(SkyMoment from, SkyMoment to, float t) => new()
        {
            skyTop = Color.Lerp(from.skyTop, to.skyTop, t),
            skyHorizon = Color.Lerp(from.skyHorizon, to.skyHorizon, t),
            skyBottom = Color.Lerp(from.skyBottom, to.skyBottom, t),
            sunGlow = Color.Lerp(from.sunGlow, to.sunGlow, t),
            cloudLit = Color.Lerp(from.cloudLit, to.cloudLit, t),
            cloudShade = Color.Lerp(from.cloudShade, to.cloudShade, t),
            light = Color.Lerp(from.light, to.light, t),
            lightIntensity = Mathf.Lerp(from.lightIntensity, to.lightIntensity, t),
            fog = Color.Lerp(from.fog, to.fog, t),
            ambientSky = Color.Lerp(from.ambientSky, to.ambientSky, t),
            ambientEquator = Color.Lerp(from.ambientEquator, to.ambientEquator, t),
            ambientGround = Color.Lerp(from.ambientGround, to.ambientGround, t)
        };

        public void Paint(Material sky)
        {
            sky.SetColor(TopId, skyTop);
            sky.SetColor(HorizonId, skyHorizon);
            sky.SetColor(BottomId, skyBottom);
            sky.SetColor(SunGlowId, sunGlow);
            sky.SetColor(CloudLitId, cloudLit);
            sky.SetColor(CloudShadeId, cloudShade);
        }
    }
}
