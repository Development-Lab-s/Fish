using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Works.BK._00_Script;
using Works.BK._00_Script.SO;
using Works.RYU.Script.Stage;

namespace Works.RYU.Script.UI
{
    public class AquariumPopup : MonoBehaviour
    {
        [SerializeField] private UIConfigSO config;
        [SerializeField] private StageApplier stage;
        [SerializeField] private GameObject root;
        [SerializeField] private FishPreview preview;
        [SerializeField] private RectTransform previewImage;
        [SerializeField] private Image border;
        [SerializeField] private Image gradeLabel;
        [SerializeField] private TextMeshProUGUI gradeText;
        [SerializeField] private TMP_InputField nameInput;
        [SerializeField] private TextMeshProUGUI detailText;
        [SerializeField] private TextMeshProUGUI priceText;
        [SerializeField] private TextMeshProUGUI sellText;
        [SerializeField] private string sellConfirmLabel;

        private string _detailFormat;
        private string _priceFormat;
        private string _sellLabel;
        private System.Action _onSell;
        private CaughtFish _fish;
        private bool _confirming;

        private void Awake()
        {
            _detailFormat = detailText.text;
            _priceFormat = priceText.text;
            _sellLabel = sellText.text;
            nameInput.onEndEdit.AddListener(Rename);
            root.SetActive(false);
        }

        public void Show(FishDataSO data, CaughtFish fish, System.Action onSell)
        {
            _onSell = onSell;
            _fish = fish;
            _confirming = false;
            UIConfigSO.GradeStyle grade = config.Grade(data.fishGrade);
            gradeLabel.color = border.color = grade.color;
            gradeText.SetText(grade.name);
            nameInput.SetTextWithoutNotify(fish.nickname);
            detailText.SetText(string.Format(data.LengthTemplate(_detailFormat), data.displayName,
                data.DisplayLength(fish.size)));
            priceText.SetText(string.Format(_priceFormat, data.PriceOf(fish.size)));
            sellText.SetText(_sellLabel);
            root.SetActive(true);
            preview.Show(data, previewImage.rect.width / previewImage.rect.height);
        }

        private void Rename(string nickname)
        {
            _fish.nickname = nickname;
            stage.Save.Save();
        }

        public void Sell()
        {
            if (!_confirming)
            {
                _confirming = true;
                sellText.SetText(sellConfirmLabel);
                return;
            }

            Close();
            _onSell();
        }

        public void Close()
        {
            root.SetActive(false);
            preview.Clear();
        }
    }
}
