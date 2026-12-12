using DG.Tweening;
using Febucci.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Works.RYU.Script.EventChannel;
using Works.RYU.Script.EventChannel.SO;

namespace Works.RYU.Script
{
    public class CatchView : MonoBehaviour
    {
        private const float PriceDuration = 0.72f;

        [SerializeField] private FishCaughtEventSO fishCaughtEvent;
        [SerializeField] private GameEventSO confirmEvent;
        [SerializeField] private GameEventSO sellEvent;
        [SerializeField] private GameObject root;
        [SerializeField] private Button confirmButton;
        [SerializeField] private Button sellButton;
        [SerializeField] private GameObject badge;
        [SerializeField] private TextMeshProUGUI badgeText;
        [SerializeField] private TypewriterByCharacter badgeTyper;
        [SerializeField] private RectTransform shine;
        [SerializeField] private FishPreview preview;
        [SerializeField] private RectTransform fishImage;
        [SerializeField] private Image background;

        [SerializeField] private TypewriterByCharacter _gradeTyper;
        [SerializeField] private TypewriterByCharacter _nameTyper;
        [SerializeField] private TextAnimator_TMP _sizeAnimator;
        [SerializeField] private TextAnimator_TMP _priceCaptionAnimator;
        [SerializeField] private TextAnimator_TMP _priceAnimator;
        [SerializeField] private string[] gradeLabels;
        [SerializeField] private string recordBadgeLabel;

        private RectTransform _sellRect;
        private RectTransform _confirmRect;
        private string _gradeTemplate;
        private string _nameTemplate;
        private string _sizeTemplate;
        private string _priceTemplate;
        private string _priceCaption;
        private string _newBadgeLabel;
        private CanvasGroup _sellGroup;
        private CanvasGroup _confirmGroup;
        private CanvasGroup _badgeGroup;
        private Vector2 _sellPosition;
        private Vector2 _confirmPosition;
        private Vector2 _fishPosition;
        private Vector3 _fishScale;
        private Vector3 _badgeScale;
        private Quaternion _fishRotation;
        private Quaternion _shineRotation;
        private Color _backgroundColor;
        private CanvasGroup _sizeGroup;
        private CanvasGroup _priceCaptionGroup;
        private CanvasGroup _priceGroup;
        private Sequence _reveal;
        private Sequence _details;
        private Tween _spin;
        private Sequence _badgePulse;
        private bool _actionsReady;
        private int _price;

        private void Awake()
        {
            if (!fishCaughtEvent) return;

            _sellRect = (RectTransform)sellButton.transform;
            _confirmRect = (RectTransform)confirmButton.transform;
            _gradeTemplate = _gradeTyper.GetComponent<TMP_Text>().text;
            _nameTemplate = _nameTyper.GetComponent<TMP_Text>().text;
            _sizeTemplate = _sizeAnimator.TMProComponent.text;
            _priceTemplate = _priceAnimator.TMProComponent.text;
            _priceCaption = _priceCaptionAnimator.TMProComponent.text;
            _newBadgeLabel = badgeTyper ? badgeTyper.GetComponent<TMP_Text>().text : badgeText.text;

            _fishPosition = fishImage.anchoredPosition;
            _fishScale = fishImage.localScale;
            _fishRotation = fishImage.localRotation;
            _badgeScale = badge.transform.localScale;
            _shineRotation = shine.localRotation;
            _backgroundColor = background.color;
            _sellPosition = _sellRect.anchoredPosition;
            _confirmPosition = _confirmRect.anchoredPosition;
            _sellGroup = GetGroup(sellButton.gameObject);
            _confirmGroup = GetGroup(confirmButton.gameObject);
            _badgeGroup = GetGroup(badge);
            _sizeGroup = GetGroup(_sizeAnimator.gameObject);
            _priceCaptionGroup = GetGroup(_priceCaptionAnimator.gameObject);
            _priceGroup = GetGroup(_priceAnimator.gameObject);
            root.SetActive(false);
        }

        private void OnEnable()
        {
            if (!fishCaughtEvent) return;

            fishCaughtEvent.OnEventRaised += Show;
            confirmButton.onClick.AddListener(Confirm);
            sellButton.onClick.AddListener(Sell);
        }

        private void OnDisable()
        {
            if (!fishCaughtEvent) return;

            fishCaughtEvent.OnEventRaised -= Show;
            confirmButton.onClick.RemoveListener(Confirm);
            sellButton.onClick.RemoveListener(Sell);
            Hide();
        }

        private void Show(CatchResult result)
        {
            StopEffects();
            _price = result.Data.PriceOf(result.Fish.size);
            root.SetActive(true);
            _gradeTyper.ShowText(string.Format(_gradeTemplate, gradeLabels[(int)result.Data.fishGrade]));
            _nameTyper.ShowText(string.Format(_nameTemplate, result.Data.displayName));
            _sizeAnimator.SetText(string.Format(_sizeTemplate, result.Fish.size));
            _priceCaptionAnimator.SetText(_priceCaption);
            _sizeGroup.alpha = _priceCaptionGroup.alpha = _priceGroup.alpha = 0f;
            SetPrice(0);
            badge.transform.localScale = _badgeScale;
            _badgeGroup.alpha = 1f;
            badge.SetActive(result.IsNew || result.IsRecord);
            if (badge.activeSelf)
            {
                string label = result.IsNew ? _newBadgeLabel : recordBadgeLabel;
                if (badgeTyper && badgeTyper.isActiveAndEnabled)
                    badgeTyper.ShowText(label);
                else if (badgeText) badgeText.SetText(label);
            }

            _sellRect.anchoredPosition = _sellPosition + Vector2.right * 200f;
            _confirmRect.anchoredPosition = _confirmPosition + Vector2.right * 200f;
            _sellGroup.alpha = _confirmGroup.alpha = 0f;
            SetActionsReady(false);
            shine.localRotation = _shineRotation;
            shine.gameObject.SetActive(true);
            fishImage.ForceUpdateRectTransforms();
            Rect fishRect = fishImage.rect;
            preview.Show(result.Data.prefab, result.Data.id, fishRect.width / Mathf.Max(1f, fishRect.height));
            PlayReveal(result.IsNew);
        }

        private void PlayReveal(bool isNew)
        {
            background.color = new Color(_backgroundColor.r, _backgroundColor.g, _backgroundColor.b, 0f);
            fishImage.anchoredPosition = _fishPosition + Vector2.down * 900f;
            fishImage.localScale = _fishScale * 0.25f;
            fishImage.localRotation = _fishRotation * Quaternion.Euler(0f, 0f, 50f);
            const float rise = 0.45f;
            _reveal = DOTween.Sequence().SetUpdate(true)
                .Append(fishImage.DOAnchorPos(_fishPosition, rise).SetEase(Ease.OutCubic))
                .Join(fishImage.DOScale(_fishScale, rise).SetEase(Ease.OutBack))
                .Join(fishImage.DOLocalRotateQuaternion(_fishRotation, rise))
                .Join(background.DOFade(_backgroundColor.a, rise))
                .InsertCallback(0.34f, () => _gradeTyper.StartShowingText(true));

            _spin = shine.DOLocalRotate(new Vector3(0f, 0f, -360f), 8f, RotateMode.FastBeyond360)
                .SetUpdate(true).SetRelative().SetEase(Ease.Linear).SetLoops(-1, LoopType.Incremental);

            if (badge.activeSelf)
            {
                const float badgeTime = 0.31f;
                const float badgeDuration = 0.23f;
                badge.transform.localScale = _badgeScale * 0.62f;
                _badgeGroup.alpha = 0f;
                _reveal.Insert(badgeTime, _badgeGroup.DOFade(1f, badgeDuration * 0.7f))
                    .Insert(badgeTime, badge.transform.DOScale(_badgeScale, badgeDuration).SetEase(Ease.OutBack))
                    .InsertCallback(badgeTime, ShowBadgeText);
                if (isNew) _reveal.InsertCallback(badgeTime + badgeDuration, StartBadgePulse);
            }
        }

        public void ShowDetails()
        {
            const float priceStart = 0.15f;
            float countStart = priceStart + 0.14f;
            int shownPrice = 0;
            _details = DOTween.Sequence().SetUpdate(true)
                .Insert(0.04f, _sizeGroup.DOFade(1f, 0.15f))
                .Insert(priceStart, _priceCaptionGroup.DOFade(1f, 0.10f))
                .Insert(priceStart, _priceGroup.DOFade(1f, 0.10f))
                .Insert(countStart, DOTween.To(() => shownPrice, value =>
                {
                    shownPrice = value;
                    SetPrice(value);
                }, _price, PriceDuration).SetEase(Ease.OutCubic));

            float buttonStart = countStart + PriceDuration + 0.09f;
            SlideButton(_sellRect, _sellGroup, _sellPosition, buttonStart);
            SlideButton(_confirmRect, _confirmGroup, _confirmPosition, buttonStart + 0.07f);
            _details.OnComplete(() => SetActionsReady(true));
        }

        private void SlideButton(RectTransform rect, CanvasGroup group, Vector2 position, float start)
        {
            const float duration = 0.26f;
            _details.Insert(start, rect.DOAnchorPos(position, duration).SetEase(Ease.OutCubic))
                .Insert(start, group.DOFade(1f, duration * 0.77f));
        }

        private void StartBadgePulse()
        {
            _badgePulse = DOTween.Sequence().SetUpdate(true)
                .Append(badge.transform.DOScale(_badgeScale * 1.10f, 0.52f).SetEase(Ease.InOutSine))
                .Join(_badgeGroup.DOFade(0.72f, 0.52f).SetEase(Ease.InOutSine))
                .SetLoops(-1, LoopType.Yoyo);
        }

        private void ShowBadgeText()
        {
            if (!badge.activeInHierarchy || !badgeTyper || !badgeTyper.isActiveAndEnabled || !badgeTyper.useTypeWriter) return;

            badgeTyper.StartShowingText(true);
        }

        private void SetPrice(int price) => _priceAnimator.SetText(string.Format(_priceTemplate, price));

        private static CanvasGroup GetGroup(GameObject target)
        {
            return target.TryGetComponent(out CanvasGroup group) ? group : target.AddComponent<CanvasGroup>();
        }

        private void SetActionsReady(bool ready)
        {
            _actionsReady = ready;
            _sellGroup.blocksRaycasts = _confirmGroup.blocksRaycasts = ready;
            _sellGroup.interactable = _confirmGroup.interactable = ready;
        }

        private void Confirm()
        {
            if (!_actionsReady) return;

            Hide();
            confirmEvent.Raise();
        }

        private void Sell()
        {
            if (!_actionsReady) return;

            Hide();
            sellEvent.Raise();
        }

        private void Hide()
        {
            _actionsReady = false;
            StopEffects();
            if (root) root.SetActive(false);
            if (preview) preview.Clear();
        }

        private void StopEffects()
        {
            _reveal?.Kill();
            _details?.Kill();
            _spin?.Kill();
            _badgePulse?.Kill();
            _reveal = null;
            _details = null;
            _spin = null;
            _badgePulse = null;
            if (_gradeTyper) _gradeTyper.StopShowingText();
            if (_nameTyper) _nameTyper.StopShowingText();
        }
    }
}
