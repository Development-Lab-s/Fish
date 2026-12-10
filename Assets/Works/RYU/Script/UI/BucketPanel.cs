using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Works.BK._00_Script.SO;

namespace Works.RYU.Script.UI
{
    public class BucketPanel : TabPanel
    {
        [SerializeField] private Button sellButton;
        [SerializeField] private TextMeshProUGUI sellText;

        private int _total;

        private void Awake() => sellButton.onClick.AddListener(SellAll);

        protected override void Fill()
        {
            _total = 0;
            foreach (CaughtFish fish in Save.caughtFish)
            {
                FishDataSO data = stage.FindFish(fish.fishId);
                int price = data.PriceOf(fish.size);
                _total += price;
                Instantiate(itemPrefab, content).Set(data.sprite, data.displayName, $"{fish.size}cm · {price:N0}원");
            }

            info.SetText($"{Save.caughtFish.Count}마리");
            sellText.SetText($"전부 팔기 · {_total:N0}원");
            sellButton.interactable = _total > 0;
        }

        private void SellAll()
        {
            Save.money += _total;
            Save.sellMoney += _total;
            Save.caughtFish.Clear();
            Save.Save();
            Refresh();
        }
    }
}
