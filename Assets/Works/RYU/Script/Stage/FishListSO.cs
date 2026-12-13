using UnityEngine;
using Works.BK._00_Script.SO;

namespace Works.RYU.Script.Stage
{
    [CreateAssetMenu(fileName = "FishList", menuName = "SO/FishListSO")]
    public class FishListSO : ScriptableObject
    {
        public FishDataSO[] fishes;

        public FishDataSO Find(string fishId) => System.Array.Find(fishes, f => f.id == fishId);
    }
}
