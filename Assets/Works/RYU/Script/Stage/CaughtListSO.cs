using System.Collections.Generic;
using System.IO;
using UnityEngine;
using Works.BK._00_Script.SO;

namespace Works.RYU.Script.Stage
{
    [CreateAssetMenu(fileName = "CaughtList", menuName = "SO/CaughtListSO")]
    public class CaughtListSO : ScriptableObject
    {
        public List<CaughtFish> fishes = new();

        private static string SavePath => Path.Combine(Application.persistentDataPath, "caught_list.json");

        public void Save() => File.WriteAllText(SavePath, JsonUtility.ToJson(this));

        public void Load()
        {
            fishes.Clear();
            if (File.Exists(SavePath))
                JsonUtility.FromJsonOverwrite(File.ReadAllText(SavePath), this);
        }

        public CaughtFish BestOf(string fishId) => fishes.Find(f => f.fishId == fishId);

        public void Record(CaughtFish fish)
        {
            CaughtFish best = BestOf(fish.fishId);
            if (best == null)
                fishes.Add(new CaughtFish { fishId = fish.fishId, size = fish.size });
            else
                best.size = Mathf.Max(best.size, fish.size);
            Save();
        }
    }
}
