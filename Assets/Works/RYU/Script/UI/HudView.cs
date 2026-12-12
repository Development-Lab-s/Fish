using TMPro;
using UnityEngine;
using Works.RYU.Script.Stage;

namespace Works.RYU.Script.UI
{
    public class HudView : MonoBehaviour
    {
        [SerializeField] private UIConfigSO config;
        [SerializeField] private StageApplier stage;
        [SerializeField] private TextMeshProUGUI regionText;
        [SerializeField] private TextMeshProUGUI moneyText;

        private void OnEnable() => stage.Save.OnChanged += Refresh;

        private void Start() => Refresh();

        private void OnDisable() => stage.Save.OnChanged -= Refresh;

        private void Refresh()
        {
            if (regionText != null) regionText.SetText(stage.Stages[stage.Save.nowStage].displayName);
            if (moneyText != null) moneyText.SetText(config.Money(stage.Save.money));
        }
    }
}
