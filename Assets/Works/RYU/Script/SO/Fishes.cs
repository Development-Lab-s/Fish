using UnityEngine;
using Works.BK._00_Script.SO;

namespace Works.RYU.Script.SO
{
    [CreateAssetMenu(fileName = "Fishes", menuName = "SO/RYU/Fishes", order = 0)]
    public class Fishes : ScriptableObject
    {
        public FishDataSO[] IhaveFishes; // 내가 가지고 있는 물고기들
        public FishDataSO[] IndexFishes; // 도감에 넣을 물고기들
    }
}