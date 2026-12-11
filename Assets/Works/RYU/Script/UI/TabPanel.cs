using TMPro;
using UnityEngine;
using Works.BK._00_Script.SO;
using Works.RYU.Script.Stage;

namespace Works.RYU.Script.UI
{
    public abstract class TabPanel : MonoBehaviour
    {
        [SerializeField] protected StageApplier stage;
        [SerializeField] protected UIConfigSO config;
        [SerializeField] protected ConfirmPopup confirm;
        [SerializeField] protected Transform content;
        [SerializeField] protected TextMeshProUGUI info;
        [SerializeField] protected ListItem itemPrefab;

        protected PlayerSaveSO Save => stage.Save;

        private void OnEnable() => Refresh();

        /// <summary>Refreshes panel items and header state from current save data.</summary>
        public void RefreshView() => Refresh();

        protected void Refresh()
        {
            foreach (Transform child in content)
                Destroy(child.gameObject);
            Fill();
        }

        protected abstract void Fill();

        protected Color StateColor(ItemState state) => config.stateColors[(int)state];

        protected void Buy(string itemName, int price, System.Action onBought)
        {
            confirm.Show(string.Format(config.buyConfirmFormat, itemName, price), () =>
            {
                Save.money -= price;
                onBought();
                Save.Save();
                Refresh();
            });
        }
    }
}
