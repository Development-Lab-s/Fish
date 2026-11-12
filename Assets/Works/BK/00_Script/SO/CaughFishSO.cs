using UnityEngine;

namespace Works.BK._00_Script.SO
{
    [CreateAssetMenu(fileName = "CaughFish", menuName = "SO/CaughFishSO", order = 0)]
    public class CaughFishSO : ScriptableObject
    {
        public string fishId;
        public float size;
    }
}