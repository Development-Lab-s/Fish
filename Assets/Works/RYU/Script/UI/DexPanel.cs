using System.Collections.Generic;
using TMPro;
using UnityEngine;
using Works.BK._00_Script;
using Works.BK._00_Script.SO;

namespace Works.RYU.Script.UI
{
    public class DexPanel : TabPanel
    {
        [SerializeField] private TextMeshProUGUI headerPrefab;
        [SerializeField] private Transform gridPrefab;
        [SerializeField] private DexDetailPopup detailPopup;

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
                    UIConfigSO.GradeStyle grade = config.Grade(fish.fishGrade);
                    ListItem card = Instantiate(itemPrefab, grid);
                    allFish.Add(fish);

                    if (best != null)
                    {
                        card.Set(fish.sprite, fish.displayName, string.Format(config.dexCardFormat, grade.name, best.size));
                        card.SetFrame(grade.color);
                        card.SetClick(() => detailPopup.Show(fish, best, stageData));
                        found++;
                    }
                    else
                    {
                        string gradeName = fish.fishGrade == FishGrade.Hidden ? config.unknownName : grade.name;
                        card.Set(fish.sprite, config.unknownName, gradeName, true);
                        card.SetFrame(config.unknownColor);
                        card.SetClick(null);
                    }
                }

                header.SetText(string.Format(config.dexHeaderFormat, stageData.displayName, found, entries.Count));
            }

            info.SetText(string.Format(config.dexInfoFormat, Save.dex.Count, allFish.Count));
        }
    }
}
