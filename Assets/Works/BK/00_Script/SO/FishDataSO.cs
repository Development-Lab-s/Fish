using UnityEngine;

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
        [Min(0)]public float minSize;
        [Min(0)]public float maxSize;
        [Min(0)]public int minSellPrice;
        [Min(0)]public int maxSellPrice;
        public FishGrade fishGrade;
        public CatchType catchType;
        public FishShape shape;
        [Range(0.5f, 1f)] public float previewPadding = 1f;

        public float RollSize()
        {
            return Mathf.Round(Random.Range(minSize, maxSize) * 10f) / 10f;
        }

        public int PriceOf(float size)
        {
            float ratio = Mathf.InverseLerp(minSize, maxSize, size);
            return Mathf.RoundToInt(Mathf.Lerp(minSellPrice, maxSellPrice, ratio));
        }

        public CaughtFish Catch()
        {
            return new CaughtFish { fishId = id, size = RollSize() };
        }
    }
}
