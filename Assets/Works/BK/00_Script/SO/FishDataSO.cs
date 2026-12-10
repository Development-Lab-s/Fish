using UnityEngine;

namespace Works.BK._00_Script.SO
{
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

        // 잡은 크기 (소수 첫째 자리까지, 예: 37.4cm)
        public float RollSize()
        {
            return Mathf.Round(Random.Range(minSize, maxSize) * 10f) / 10f;
        }

        // 크기 비율 = (잡은 크기 - 최소 크기) / (최대 크기 - 최소 크기)
        // 판매가격 = 최소 판매가격 + (최대 판매가격 - 최소 판매가격) × 크기 비율
        // InverseLerp: 결과를 0~1로 자르고, 최소 == 최대면 0을 준다 (0으로 나누기 없음)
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
