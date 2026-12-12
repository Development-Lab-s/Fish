using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Works.BK._00_Script.SO;

namespace Works.RYU.Script.UI
{
    public class RegionPanel : TabPanel
    {
        [SerializeField] private Sprite regionIcon;
        [SerializeField] private StageUnlockEffect unlockEffect;

        protected override void Fill()
        {
            info.SetText(string.Format(InfoFormat, Gold.Gold));
            StageDataSO[] stages = stage.Stages;
            for (int i = 0; i < stages.Length; i++)
            {
                int index = i;
                StageDataSO data = stages[i];
                bool open = i <= Save.openStage;
                bool next = i == Save.openStage + 1;
                ItemState state = i == Save.nowStage ? ItemState.Current
                    : open ? ItemState.Available
                    : next && Gold.Gold >= data.unlockCost ? ItemState.Buyable
                    : ItemState.Locked;
                string label = state == ItemState.Current ? config.hereLabel
                    : open ? config.moveLabel
                    : next ? config.Money(data.unlockCost)
                    : config.lockedLabel;

                List<SpawnTableSO.Entry> entries = data.spawnTable.entries;
                int found = entries.Count(e => Caught.BestOf(e.fishData.id) != null);
                string detail = !open && !next ? config.lockedReason : string.Format(itemPrefab.DetailFormat, found, entries.Count);

                ListItem item = Instantiate(itemPrefab, content);
                item.Set(data.thumbnail != null ? data.thumbnail : regionIcon, data.displayName, detail);
                item.SetButton(label, state, StateColor(state), () =>
                {
                    if (open) stage.Move(index);
                    else Buy(data.unlockCost, () => { Save.openStage = index; unlockEffect.Play(data.displayName, () => stage.Move(index)); });
                    Refresh();
                });
            }
        }
    }
}
