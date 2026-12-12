using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Works.BK._00_Script;
using Works.BK._00_Script.SO;

namespace Works.RYU.Script.UI
{
    public class AquariumPopup : MonoBehaviour
    {
        [SerializeField] private UIConfigSO config;
        [SerializeField] private GameObject root;
        [SerializeField] private Image icon;
        [SerializeField] private Image gradeLabel;
        [SerializeField] private TextMeshProUGUI gradeText;
        [SerializeField] private TextMeshProUGUI nameText;
        [SerializeField] private TextMeshProUGUI detailText;
        [SerializeField] private TextMeshProUGUI sellText;

        private string _detailFormat;
        private string _sellFormat;
        private System.Action _onSell;

        private void Awake()
        {
            _detailFormat = detailText.text;
            _sellFormat = sellText.text;
            root.SetActive(false);
        }

        public void Show(FishDataSO data, CaughtFish fish, CaughtFish best, System.Action onSell)
        {
            _onSell = onSell;
            UIConfigSO.GradeStyle grade = config.Grade(data.fishGrade);
            int price = data.PriceOf(fish.size);
            icon.sprite = data.sprite;
            gradeLabel.color = grade.color;
            gradeText.SetText(grade.name);
            nameText.SetText(data.displayName);
            detailText.SetText(string.Format(_detailFormat, fish.size, best.size, price));
            sellText.SetText(string.Format(_sellFormat, price));
            root.SetActive(true);
        }

        public void Sell()
        {
            root.SetActive(false);
            _onSell();
        }
    }
}
