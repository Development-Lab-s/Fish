using DevLib.ServiceLocator;
using TMPro;
using UnityEngine;
using Works.BK._00_Script.SO;
using Works.RYU.Script.Services.GoldService;
using Works.RYU.Script.Stage;

namespace Works.RYU.Script.UI
{
    public abstract class TabPanel : MonoBehaviour
    {
        [SerializeField] protected StageApplier stage;
        [SerializeField] protected UIConfigSO config;
        [SerializeField] protected Transform content;
        [SerializeField] protected TextMeshProUGUI info;
        [SerializeField] protected ListItem itemPrefab;

        protected PlayerSaveSO Save => stage.Save;
        protected CaughtListSO Caught => stage.Caught;
        protected IGoldService Gold => ServiceLocator.Get<IGoldService>();
        protected string InfoFormat { get; private set; }

        private void Awake() => InfoFormat = info.text;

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

        protected void Buy(int price, System.Action onBought)
        {
            if (!Gold.MinusGold(price)) return;
            onBought();
            Save.Save();
            Refresh();
        }
    }
}
