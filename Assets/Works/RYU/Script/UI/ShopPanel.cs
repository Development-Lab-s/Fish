using UnityEngine;
using Works.RYU.Script.MiniGame;
using Works.RYU.Script.MiniGame.Rod;

namespace Works.RYU.Script.UI
{
    public class ShopPanel : TabPanel
    {
        [SerializeField] private ReelMiniGame miniGame;

        protected override void Fill()
        {
            info.SetText($"보유 {Save.money:N0}원");
            RodSO[] rods = miniGame.Rods;
            for (int i = 0; i < rods.Length; i++)
            {
                int index = i;
                bool owned = rods[i].Price == 0 || Save.ownedRods.Contains(i);
                bool equipped = Save.nowRod == i;
                string label = equipped ? "장착 중" : owned ? "장착" : $"{rods[i].Price:N0}원";

                ListItem item = Instantiate(itemPrefab, content);
                item.Set(null, $"{rods[i].DisplayName} 낚싯대", rods[i].Description);
                item.SetButton(label, !equipped && (owned || Save.money >= rods[i].Price), () => Equip(index));
            }
        }

        private void Equip(int index)
        {
            RodSO rod = miniGame.Rods[index];
            if (rod.Price > 0 && !Save.ownedRods.Contains(index))
            {
                Save.money -= rod.Price;
                Save.ownedRods.Add(index);
            }

            Save.nowRod = index;
            Save.Save();
            Refresh();
        }
    }
}
