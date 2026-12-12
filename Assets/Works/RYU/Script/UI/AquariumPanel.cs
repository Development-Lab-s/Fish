using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Works.BK._00_Script;
using Works.BK._00_Script.SO;

namespace Works.RYU.Script.UI
{
    public class AquariumPanel : TabPanel, IPointerClickHandler, IDragHandler
    {
        [SerializeField] private Camera tankCamera;
        [SerializeField] private RawImage view;
        [SerializeField] private AquariumPopup popup;
        [SerializeField] private float scrollLimit = 3.8f;

        private void OnEnable()
        {
            for (int i = 0; i < 3; i++)
            {
                Save.AddCatch(stage.Current.spawnTable.Pick().Catch());
            }
            Refresh();
        }

        protected override void Fill()
        {
            info.SetText(string.Format(InfoFormat, Save.caughtFish.Count));
            tankCamera.enabled = true;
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
            if (tankCamera != null)
                tankCamera.enabled = false;
        }

        public void OnDrag(PointerEventData eventData)
        {
            Vector3 pos = tankCamera.transform.localPosition;
            pos.x = Mathf.Clamp(pos.x - eventData.delta.x / Screen.width * 5f, -scrollLimit, scrollLimit);
            tankCamera.transform.localPosition = pos;
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            RectTransform rect = view.rectTransform;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(rect, eventData.position, eventData.pressEventCamera, out Vector2 local);
            Ray ray = tankCamera.ViewportPointToRay(Rect.PointToNormalized(rect.rect, local));
            if (!Physics.Raycast(ray, out RaycastHit hit, 100f, tankCamera.cullingMask)) return;

            AquariumFish swimmer = hit.collider.GetComponentInParent<AquariumFish>();
            popup.Show(swimmer.Data, swimmer.Fish, Save.BestOf(swimmer.Fish.fishId), () => Sell(swimmer.Data, swimmer.Fish));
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
