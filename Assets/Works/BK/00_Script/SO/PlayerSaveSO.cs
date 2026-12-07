using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Works.BK._00_Script.SO
{
    [CreateAssetMenu(fileName = "PlayerSave", menuName = "SO/PlayerSaveSO", order = 0)]
    public class PlayerSaveSO : ScriptableObject
    {
        public int money;
        public int nowStage;
        public int openStage;


        public int fishnetLv;
        public List<CaughtFish> caughtFish = new();


        public int sellMoney;
        public int lastOnTime;

        private static string SavePath => Path.Combine(Application.persistentDataPath, "player_save.json");

        public void Save()
        {
            File.WriteAllText(SavePath, JsonUtility.ToJson(this));
        }

        public void Load()
        {
            if (File.Exists(SavePath))
                JsonUtility.FromJsonOverwrite(File.ReadAllText(SavePath), this);
        }
    }
}
