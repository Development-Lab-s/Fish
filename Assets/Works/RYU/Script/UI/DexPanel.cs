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
            FishDataSO[] allFish = stage.FishList.fishes;
            foreach (StageDataSO stageData in stage.Stages)
            {
                List<SpawnTableSO.Entry> entries = stageData.spawnTable.entries;
                TextMeshProUGUI header = Instantiate(headerPrefab, content);
                Transform grid = Instantiate(gridPrefab, content);
                int found = 0;
                int total = 0;

                foreach (FishDataSO fish in allFish)
                {
                    if (!entries.Exists(e => e.fishData == fish)) continue;
                    CaughtFish best = Caught.BestOf(fish.id);
                    UIConfigSO.GradeStyle grade = config.Grade(fish.fishGrade);
                    ListItem card = Instantiate(itemPrefab, grid);
                    total++;

                    if (best != null)
                    {
                        card.Set(fish.sprite, fish.displayName, string.Format(fish.LengthTemplate(itemPrefab.DetailFormat),
                            grade.name, fish.DisplayLength(best.size)));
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

                header.SetText(string.Format(headerPrefab.text, stageData.displayName, found, total));
            }

            info.SetText(string.Format(InfoFormat, Caught.fishes.Count, allFish.Length));
        }
    }
}
