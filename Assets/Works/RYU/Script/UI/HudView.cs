using DevLib.ServiceLocator;
using TMPro;
using UnityEngine;
using Works.RYU.Script.Services.GoldService;
using Works.RYU.Script.Stage;

namespace Works.RYU.Script.UI
{
    public class HudView : MonoBehaviour
    {
        [SerializeField] private StageApplier stage;
        [SerializeField] private TextMeshProUGUI regionText;
        [SerializeField] private TextMeshProUGUI moneyText;

        private IGoldService _gold;
        private string _moneyFormat;

        private void Start()
        {
            if (moneyText != null) _moneyFormat = moneyText.text;
            _gold = ServiceLocator.Get<IGoldService>();
            stage.Save.OnChanged += Refresh;
            _gold.OnChanged += Refresh;
            Refresh();
        }

        private void OnDestroy()
        {
            stage.Save.OnChanged -= Refresh;
            _gold.OnChanged -= Refresh;
        }

        private void Refresh()
        {
            if (regionText != null) regionText.SetText(stage.Stages[stage.Save.nowStage].displayName);
            if (moneyText != null) moneyText.SetText(string.Format(_moneyFormat, _gold.Gold));
        }
    }
}
