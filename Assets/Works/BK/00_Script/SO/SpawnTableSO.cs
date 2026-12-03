using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Works.BK._00_Script.SO
{
    [CreateAssetMenu(fileName = "SpawnTable", menuName = "SO/SpawnTableSO", order = 0)]
    public class SpawnTableSO : ScriptableObject
    {
        [Serializable]
        public struct Entry
        {
            public FishDataSO fishData;
            [Min(0)] public float weight;
        }

        public List<Entry> entries = new();

        public FishDataSO Pick()
        {
            float total = 0f;
            foreach (var e in entries)
                total += e.weight;
            if (total <= 0f)
                return null;

            float r = Random.Range(0f, total);
            foreach (var e in entries)
            {
                r -= e.weight;
                if (e.weight > 0f && r <= 0f)   
                    return e.fishData;
            }
            return null;
        }
    }
}
