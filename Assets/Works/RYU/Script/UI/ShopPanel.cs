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
            info.SetText(config.Money(Save.money));

            RodSO[] rods = miniGame.Rods;
            for (int i = 0; i < rods.Length; i++)
            {
                int index = i;
                RodSO rod = rods[i];
                bool owned = rod.Price == 0 || Save.ownedRods.Contains(i);
                ItemState state = Save.nowRod == i ? ItemState.Current
                    : owned ? ItemState.Available
                    : Save.money >= rod.Price ? ItemState.Buyable
                    : ItemState.Locked;
                string label = state == ItemState.Current ? config.equippedLabel
                    : owned ? config.equipLabel
                    : config.Money(rod.Price);

                ListItem item = Instantiate(itemPrefab, content);
                item.Set(rodIcon, rod.DisplayName, rod.Description);
                item.SetButton(label, state, StateColor(state), () =>
                {
                    if (owned) Equip(index);
                    else Buy(rod.DisplayName, rod.Price, () => { Save.ownedRods.Add(index); Save.nowRod = index; });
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
