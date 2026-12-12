using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Works.RYU.Script.EventChannel;
using Works.RYU.Script.EventChannel.SO;
using Works.RYU.Script.UI;

namespace Works.RYU.Script
{
    public class CatchView : MonoBehaviour
    {
        [SerializeField] private UIConfigSO config;
        [SerializeField] private FishCaughtEventSO fishCaughtEvent;
        [SerializeField] private GameEventSO confirmEvent;
        [SerializeField] private GameEventSO sellEvent;
        [SerializeField] private GameObject root;
        [SerializeField] private Button confirmButton;
        [SerializeField] private Button sellButton;
        [SerializeField] private TextMeshProUGUI sellText;
        [SerializeField] private TextMeshProUGUI fishText;
        [SerializeField] private Image gradeLabel;
        [SerializeField] private TextMeshProUGUI gradeText;
        [SerializeField] private GameObject badge;
        [SerializeField] private TextMeshProUGUI badgeText;
        [SerializeField] private RectTransform shine;
        [SerializeField] private FishPreview preview;
        [SerializeField] private RectTransform fishImage;
        [SerializeField] private Image background;

        private Vector2 _fishPosition;
        private float _backgroundAlpha;
        private Sequence _reveal;
        private Tween _spin;

        private void Awake()
        {
            _fishPosition = fishImage.anchoredPosition;
            _backgroundAlpha = background.color.a;
            root.SetActive(false);
        }

        private void OnEnable()
        {
            fishCaughtEvent.OnEventRaised += Show;
            confirmButton.onClick.AddListener(Confirm);
            sellButton.onClick.AddListener(Sell);
        }

        private void OnDisable()
        {
            fishCaughtEvent.OnEventRaised -= Show;
            confirmButton.onClick.RemoveListener(Confirm);
            sellButton.onClick.RemoveListener(Sell);
            _reveal?.Kill();
            _spin?.Kill();
        }

        private void Show(CatchResult result)
        {
            UIConfigSO.GradeStyle grade = config.Grade(result.Data.fishGrade);
            root.SetActive(true);
            fishText.SetText($"{result.Data.displayName}  {string.Format(config.sizeFormat, result.Fish.size)}");
            gradeText.SetText(grade.name);
            gradeLabel.color = grade.color;
            badge.SetActive(result.IsNew || result.IsRecord);
            badgeText.SetText(result.IsNew ? config.newBadge : config.recordBadge);
            sellText.SetText(string.Format(config.sellOneFormat, result.Data.PriceOf(result.Fish.size)));
            preview.Show(result.Data.prefab, result.Data.id);
            PlayReveal();
        }

        private void PlayReveal()
        {
            _reveal?.Kill();
            _spin?.Kill();

            fishImage.anchoredPosition = _fishPosition + Vector2.down * 900f;
            fishImage.localScale = Vector3.one * 0.25f;
            fishImage.localRotation = Quaternion.Euler(0f, 0f, 50f);
            background.color = Color.clear;
            fishText.alpha = 0f;
            badge.transform.localScale = Vector3.zero;

            _spin = shine.DORotate(new Vector3(0f, 0f, -360f), 8f, RotateMode.FastBeyond360)
                .SetEase(Ease.Linear).SetLoops(-1);
            _reveal = DOTween.Sequence()
                .Append(fishImage.DOAnchorPos(_fishPosition, 0.45f).SetEase(Ease.OutCubic))
                .Join(fishImage.DOScale(1f, 0.45f).SetEase(Ease.OutBack))
                .Join(fishImage.DOLocalRotate(Vector3.zero, 0.45f))
                .Join(background.DOFade(_backgroundAlpha, 0.45f))
                .Insert(0.35f, fishText.DOFade(1f, 0.3f))
                .Insert(0.55f, badge.transform.DOScale(1f, 0.3f).SetEase(Ease.OutBack));
        }

        private void Confirm()
        {
            Hide();
            confirmEvent.Raise();
        }

        private void Sell()
        {
            Hide();
            sellEvent.Raise();
        }

        private void Hide()
        {
            _reveal?.Kill();
            _spin?.Kill();
            root.SetActive(false);
            preview.Clear();
        }
    }
}
