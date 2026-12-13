using System.Collections.Generic;
using UnityEngine;
using Works.RYU.Script.MiniGame.Board;

namespace Works.BK._00_Script.SO
{
    public enum FishShape { Fish, Shark, Ray, Turtle }

    [UnityEngine.CreateAssetMenu(fileName = "FishData", menuName = "SO/FishDataSO", order = 0)]
    public class FishDataSO : ScriptableObject
    {
        public string id;
        public string displayName;
        public Sprite sprite;
        public GameObject prefab;
        [Tooltip("낚시 결과에만 표시할 프리팹")]
        public GameObject catchPrefab;
        [Min(0)]public float minSize;
        [Min(0)]public float maxSize;
        [Min(0)]public int minSellPrice;
        [Min(0)]public int maxSellPrice;
        public FishGrade fishGrade;
        public CatchType catchType;
        public FishShape shape;
        [Range(0.5f, 1f)] public float previewPadding = 1f;

        [Header("릴 미니게임")]
        [Min(0f)] public float pullRequired;
        [Min(0.1f)] public float reelSpeedMultiplier = 1f;
        [Min(0f)] public float escapePerSecond = 5f;
        public List<BandSpec> pattern = new();

        public float RollSize()
        {
            return Mathf.Round(Random.Range(minSize, maxSize) * 10f) / 10f;
        }

        public int PriceOf(float size)
        {
            float ratio = Mathf.InverseLerp(minSize, maxSize, size);
            return Mathf.RoundToInt(Mathf.Lerp(minSellPrice, maxSellPrice, ratio));
        }

        public float DisplayLength(float centimeters) => maxSize >= 10000f ? centimeters / 100f : centimeters;

        public string LengthTemplate(string template) => maxSize >= 10000f ? template.Replace("cm", "m") : template;

        public CaughtFish Catch()
        {
            return new CaughtFish { fishId = id, size = RollSize() };
        }
    }
}
