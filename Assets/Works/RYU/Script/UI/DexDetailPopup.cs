using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Works.BK._00_Script.SO;

namespace Works.RYU.Script.UI
{
    public class DexDetailPopup : MonoBehaviour
    {
        [SerializeField] private UIConfigSO config;
        [SerializeField] private GameObject root;
        [SerializeField] private Image icon;
        [SerializeField] private Image gradeLabel;
        [SerializeField] private TextMeshProUGUI gradeText;
        [SerializeField] private TextMeshProUGUI nameText;
        [SerializeField] private TextMeshProUGUI detailText;
        [SerializeField] private Button closeButton;

        private void Awake()
        {
            closeButton.onClick.AddListener(() => root.SetActive(false));
            root.SetActive(false);
        }

        public void Show(FishDataSO fish, CaughtFish best, StageDataSO stageData)
        {
            UIConfigSO.GradeStyle grade = config.Grade(fish.fishGrade);
            icon.sprite = fish.sprite;
            gradeLabel.color = grade.color;
            gradeText.SetText(grade.name);
            nameText.SetText(fish.displayName);
            detailText.SetText(string.Format(config.dexDetailFormat, best.size, fish.minSize, fish.maxSize,
                fish.minSellPrice, fish.maxSellPrice, stageData.displayName));
            root.SetActive(true);
        }
    }
}
