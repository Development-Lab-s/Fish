using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Works.BK._00_Script.SO;

namespace Works.RYU.Script.UI
{
    public class RegionPanel : TabPanel
    {
        [SerializeField] private Sprite regionIcon;

        protected override void Fill()
        {
            info.SetText(config.Money(Save.money));
            StageDataSO[] stages = stage.Stages;
            for (int i = 0; i < stages.Length; i++)
            {
                int index = i;
                StageDataSO data = stages[i];
                bool open = i <= Save.openStage;
                bool next = i == Save.openStage + 1;
                ItemState state = i == Save.nowStage ? ItemState.Current
                    : open ? ItemState.Available
                    : next && Save.money >= data.unlockCost ? ItemState.Buyable
                    : ItemState.Locked;
                string label = state == ItemState.Current ? config.hereLabel
                    : open ? config.moveLabel
                    : next ? config.Money(data.unlockCost)
                    : config.lockedLabel;

                List<SpawnTableSO.Entry> entries = data.spawnTable.entries;
                int found = entries.Count(e => Save.BestOf(e.fishData.id) != null);
                string detail = !open && !next ? config.lockedReason : string.Format(config.regionDetailFormat, found, entries.Count);

                ListItem item = Instantiate(itemPrefab, content);
                item.Set(data.thumbnail != null ? data.thumbnail : regionIcon, data.displayName, detail);
                item.SetButton(label, state, StateColor(state), () =>
                {
                    if (open) stage.Move(index);
                    else Buy(data.displayName, data.unlockCost, () => { Save.openStage = index; stage.Move(index); });
                    Refresh();
                });
            }
        }
    }
}
