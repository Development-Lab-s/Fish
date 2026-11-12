using UnityEngine;

namespace Works.BK._00_Script.SO
{
    [CreateAssetMenu(fileName = "PlayerSave", menuName = "SO/PlayerSaveSO", order = 0)]
    public class PlayerSaveSO : ScriptableObject
    {
        public int money;
        public int nowRegion;
        public int openRegion;


        public int fishnetLv;
        public CaughFishSO[] caughFish;


        public int sellMoney;
        public int lastOnTime;

    }
}