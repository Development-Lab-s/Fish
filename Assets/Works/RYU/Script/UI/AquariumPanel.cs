using UnityEngine;
using UnityEngine.EventSystems;
using TankView = Works.SUH._Scripts.Aquarium.AquariumPanel;
using Works.BK._00_Script;
using Works.BK._00_Script.SO;

namespace Works.RYU.Script.UI
{
    public class AquariumPanel : TabPanel, IPointerClickHandler
    {
        [SerializeField] private TankView tankView;
        [SerializeField] private AquariumPopup popup;

        private void OnEnable()
        {
            content.gameObject.SetActive(true);
            for (int i = 0; i < 3; i++)
            {
                stage.AddCatch(stage.Current.spawnTable.Pick().Catch());
            }
            Refresh();
        }

        protected override void Fill()
        {
            info.SetText(string.Format(InfoFormat, Save.caughtFish.Count));
            foreach (CaughtFish fish in Save.caughtFish)
            {
                FishDataSO data = stage.FindFish(fish.fishId);
                if (data == null || data.prefab == null) continue;
                var swimmer = new GameObject(data.id) { layer = content.gameObject.layer }.AddComponent<AquariumFish>();
                swimmer.transform.SetParent(content, false);
                swimmer.Set(data, fish);
            }
        }

        private void OnDisable()
        {
            if (content) content.gameObject.SetActive(false);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (!tankView.TryRaycast(eventData, out RaycastHit hit)) return;

            AquariumFish swimmer = hit.collider.GetComponentInParent<AquariumFish>();
            if (!swimmer) return;
            popup.Show(swimmer.Data, swimmer.Fish, Caught.BestOf(swimmer.Fish.fishId), () => Sell(swimmer.Data, swimmer.Fish));
        }

        private void Sell(FishDataSO data, CaughtFish fish)
        {
            int price = data.PriceOf(fish.size);
            Save.caughtFish.Remove(fish);
            Gold.AddGold(price);
            Save.sellMoney += price;
            Save.Save();
            UIManager.Instance.SetnoticeText(string.Format(config.soldFormat, price));
            Refresh();
        }
    }
}
