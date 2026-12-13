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
        [SerializeField] private FishPreview preview;
        [SerializeField] private RectTransform previewImage;
        [SerializeField] private Image gradeLabel;
        [SerializeField] private TextMeshProUGUI gradeText;
        [SerializeField] private TextMeshProUGUI nameText;
        [SerializeField] private TextMeshProUGUI detailText;
        private string _detailFormat;

        private void Awake()
        {
            _detailFormat = detailText.text;
            root.SetActive(false);
        }

        public void Show(FishDataSO fish, CaughtFish best, StageDataSO stageData)
        {
            UIConfigSO.GradeStyle grade = config.Grade(fish.fishGrade);
            gradeLabel.color = grade.color;
            gradeText.SetText(grade.name);
            nameText.SetText(fish.displayName);
            detailText.SetText(string.Format(fish.LengthTemplate(_detailFormat),
                fish.DisplayLength(best.size), fish.DisplayLength(fish.minSize), fish.DisplayLength(fish.maxSize),
                fish.minSellPrice, fish.maxSellPrice, stageData.displayName));
            root.SetActive(true);
            preview.Show(fish, previewImage.rect.width / previewImage.rect.height);
        }

        public void Close()
        {
            root.SetActive(false);
            preview.Clear();
        }
    }
}
