using System.Collections.Generic;
using TMPro;
using UnityEngine;
using Works.BK._00_Script.SO;

namespace Works.RYU.Script.UI
{
    public class DexPanel : TabPanel
    {
        private static readonly string[] GradeNames = { "잔챙이", "씨알", "대물", "괴물", "히든" };

        [SerializeField] private TextMeshProUGUI headerPrefab;
        [SerializeField] private Transform gridPrefab;

        protected override void Fill()
        {
            var allFish = new HashSet<FishDataSO>();
            foreach (StageDataSO stageData in stage.Stages)
            {
                List<SpawnTableSO.Entry> entries = stageData.spawnTable.entries;
                TextMeshProUGUI header = Instantiate(headerPrefab, content);
                Transform grid = Instantiate(gridPrefab, content);
                int found = 0;

                foreach (SpawnTableSO.Entry entry in entries)
                {
                    FishDataSO fish = entry.fishData;
                    CaughtFish best = Save.BestOf(fish.id);
                    string grade = GradeNames[(int)fish.fishGrade];
                    ListItem card = Instantiate(itemPrefab, grid);
                    allFish.Add(fish);

                    if (best != null)
                    {
                        card.Set(fish.sprite, fish.displayName, $"{grade}\n최대 {best.size}cm");
                        found++;
                    }
                    else
                    {
                        card.Set(fish.sprite, "???", grade, true);
                    }
                }

                header.SetText($"{stageData.displayName}  {found}/{entries.Count}");
            }

            info.SetText($"{Save.dex.Count}/{allFish.Count}종 발견");
        }
    }
}
