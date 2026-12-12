using System.Linq;
using UnityEngine;
using Works.RYU.Script.MiniGame;
using Works.RYU.Script.MiniGame.Rod;

namespace Works.RYU.Script.UI
{
    public class ShopPanel : TabPanel
    {
        [SerializeField] private ReelMiniGame miniGame;
        [SerializeField] private Sprite rodIcon;

        protected override void Fill()
        {
            info.SetText(string.Format(InfoFormat, Gold.Gold));
            AddRods(true);
            AddRods(false);
        }

        private void AddRods(bool ownedPass)
        {
            RodSO[] rods = miniGame.Rods;
            foreach (int i in Enumerable.Range(0, rods.Length).OrderBy(r => rods[r].Grade))
            {
                int index = i;
                RodSO rod = rods[i];
                bool owned = rod.Price == 0 || Save.ownedRods.Contains(i);
                if (owned != ownedPass) continue;

                ItemState state = Save.nowRod == i ? ItemState.Current
                    : owned ? ItemState.Available
                    : Gold.Gold >= rod.Price ? ItemState.Buyable
                    : ItemState.Locked;
                string label = state == ItemState.Current ? config.equippedLabel
                    : owned ? config.equipLabel
                    : config.Money(rod.Price);
                string title = string.Format(itemPrefab.TitleFormat, rod.DisplayName, new string('★', rod.Grade));
                string detail = string.Format(itemPrefab.DetailFormat, rod.GreenMultiplier * 100, rod.Description);

                ListItem item = Instantiate(itemPrefab, content);
                item.Set(rodIcon, title, detail);
                if (!owned) item.SetFrame(config.unknownColor);
                item.SetButton(label, state, StateColor(state), () =>
                {
                    if (owned) Equip(index);
                    else Buy(rod.Price, () => { Save.ownedRods.Add(index); Save.nowRod = index; });
                });
            }
        }

        private void Equip(int index)
        {
            Save.nowRod = index;
            Save.Save();
            Refresh();
        }
    }
}
