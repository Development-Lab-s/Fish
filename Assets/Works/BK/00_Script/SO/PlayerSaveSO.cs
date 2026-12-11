using System;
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

        public List<CaughtFish> dex = new();
        public List<int> ownedRods = new();
        public int nowRod;

        public bool tutorialDone;

        public bool vibrationOn = true;
        public float soundVolume = 1f;
        public bool soundMuted;
        public bool showDebug;

        public event Action OnChanged;

        private static string SavePath => Path.Combine(Application.persistentDataPath, "player_save.json");

        public void Save()
        {
            File.WriteAllText(SavePath, JsonUtility.ToJson(this));
            OnChanged?.Invoke();
        }

        public void Load()
        {
            if (File.Exists(SavePath))
                JsonUtility.FromJsonOverwrite(File.ReadAllText(SavePath), this);
        }

        public CaughtFish BestOf(string fishId) => dex.Find(d => d.fishId == fishId);

        public void AddCatch(CaughtFish fish)
        {
            caughtFish.Add(fish);
            CaughtFish best = BestOf(fish.fishId);
            if (best == null)
                dex.Add(new CaughtFish { fishId = fish.fishId, size = fish.size });
            else
                best.size = Mathf.Max(best.size, fish.size);
            Save();
        }
    }
}
