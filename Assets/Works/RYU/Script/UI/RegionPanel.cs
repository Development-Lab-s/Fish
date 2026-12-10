using System.Collections.Generic;
using System.Linq;
using Works.BK._00_Script.SO;

namespace Works.RYU.Script.UI
{
    public class RegionPanel : TabPanel
    {
        protected override void Fill()
        {
            info.SetText($"보유 {Save.money:N0}원");
            StageDataSO[] stages = stage.Stages;
            for (int i = 0; i < stages.Length; i++)
            {
                int index = i;
                bool open = i <= Save.openStage;
                bool here = i == Save.nowStage;
                bool canBuy = i == Save.openStage + 1 && Save.money >= stages[i].unlockCost;
                string label = here ? "낚시 중" : open ? "이동" : $"{stages[i].unlockCost:N0}원";
                List<SpawnTableSO.Entry> entries = stages[i].spawnTable.entries;
                int found = entries.Count(e => Save.BestOf(e.fishData.id) != null);

                ListItem item = Instantiate(itemPrefab, content);
                item.Set(stages[i].thumbnail, stages[i].displayName, $"물고기 {found}/{entries.Count}종");
                item.SetButton(label, !here && (open || canBuy), () => Move(index));
            }
        }

        private void Move(int index)
        {
            if (index > Save.openStage)
            {
                Save.money -= stage.Stages[index].unlockCost;
                Save.openStage = index;
            }

            stage.Move(index);
            Refresh();
        }
    }
}
