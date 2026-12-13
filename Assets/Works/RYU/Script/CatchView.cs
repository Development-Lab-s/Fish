using DevLib.ServiceLocator;
using DevLib.SoundSystem.Runtime;
using DG.Tweening;
using Febucci.UI;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using Works.RYU.Script.EventChannel;
using Works.RYU.Script.EventChannel.SO;

namespace Works.RYU.Script
{
    public class CatchView : MonoBehaviour
    {
        private const float PriceDuration = 1f;
        private const float TickInterval = 0.06f;

        [SerializeField] private FishCaughtEventSO fishCaughtEvent;
        [SerializeField] private GameEventSO confirmEvent;
        [SerializeField] private GameEventSO sellEvent;
        [SerializeField] private GameObject root;
        [SerializeField] private Button confirmButton;
        [SerializeField] private Button sellButton;
        [SerializeField] private GameObject badge;
        [SerializeField] private TypewriterByCharacter badgeTyper;
        [SerializeField] private RectTransform shine;
        [SerializeField] private FishPreview preview;
        [SerializeField] private RectTransform fishImage;
        [SerializeField] private Image background;
        [SerializeField] private RectTransform aquariumButton;

        [SerializeField] private TypewriterByCharacter _gradeTyper;
        [SerializeField] private TypewriterByCharacter _nameTyper;
        [SerializeField] private TextAnimator_TMP _sizeAnimator;
        [SerializeField] private TextAnimator_TMP _priceCaptionAnimator;
        [SerializeField] private TextAnimator_TMP _priceAnimator;
        [SerializeField] private string[] gradeLabels;
        [SerializeField] private GameObject recordLabel;
        [SerializeField] private SoundClipSO tickSound;
        [SerializeField] private SoundClipSO priceSound;

        [Header("큰 물고기 연출")]
        [SerializeField, Min(1f)] private float largeCatchStartCm = 150f;
        [SerializeField, Min(1f)] private float largeCatchMaxZoom = 4.6f;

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
        private bool _canSkip;
        private int _price;
        private float _nextTick;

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
            _newBadgeLabel = badgeTyper.GetComponent<TMP_Text>().text;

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
            _sizeAnimator.SetText(string.Format(result.Data.LengthTemplate(_sizeTemplate),
                result.Data.DisplayLength(result.Fish.size)));
            _priceCaptionAnimator.SetText(_priceCaption);
            _sizeGroup.alpha = _priceCaptionGroup.alpha = _priceGroup.alpha = 0f;
            SetPrice(0);
            _priceAnimator.transform.localScale = Vector3.one;
            foreach (Transform child in fishImage.parent)
                child.gameObject.SetActive(true);
            badge.transform.localScale = _badgeScale;
            _badgeGroup.alpha = 1f;
            badge.SetActive(result.IsNew);
            if (result.IsNew && badgeTyper.isActiveAndEnabled)
                badgeTyper.ShowText(_newBadgeLabel);
            recordLabel.SetActive(result.IsRecord);

            _sellRect.anchoredPosition = _sellPosition + Vector2.right * 200f;
            _confirmRect.anchoredPosition = _confirmPosition + Vector2.right * 200f;
            _sellGroup.alpha = _confirmGroup.alpha = 0f;
            SetActionsReady(false);
            shine.localRotation = _shineRotation;
            shine.gameObject.SetActive(true);
            fishImage.ForceUpdateRectTransforms();
            Rect fishRect = fishImage.rect;
            preview.Show(result.Data, fishRect.width / Mathf.Max(1f, fishRect.height), true);
            PlayReveal(result.Fish.size);
            _canSkip = true;
        }

        private void Update()
        {
            if (!_canSkip || _actionsReady || Pointer.current == null || !Pointer.current.press.wasPressedThisFrame) return;

            _canSkip = false;
            _reveal.Complete(true);
            _gradeTyper.SkipTypewriter();
            _nameTyper.SkipTypewriter();
            _details?.Complete(true);
        }

        private void GetFishFraming(float size, out Vector2 position, out Vector3 scale)
        {
            float amount = Mathf.InverseLerp(largeCatchStartCm, largeCatchStartCm * 2f, size);
            float zoom = Mathf.Lerp(1f, largeCatchMaxZoom, amount);
            float panelWidth = ((RectTransform)fishImage.parent).rect.width;
            position = _fishPosition + Vector2.right * (panelWidth * .22f * amount);
            scale = _fishScale * zoom;
        }

        private void PlayReveal(float size)
        {
            GetFishFraming(size, out Vector2 fishPosition, out Vector3 fishScale);
            shine.localPosition = fishImage.localPosition + (Vector3)(fishPosition - fishImage.anchoredPosition);
            background.color = new Color(_backgroundColor.r, _backgroundColor.g, _backgroundColor.b, 0f);
            fishImage.anchoredPosition = _fishPosition + Vector2.down * 900f;
            fishImage.localScale = _fishScale * 0.25f;
            fishImage.localRotation = _fishRotation * Quaternion.Euler(0f, 0f, 50f);
            const float rise = 0.45f;
            _reveal = DOTween.Sequence().SetUpdate(true)
                .Append(fishImage.DOAnchorPos(fishPosition, rise).SetEase(Ease.OutCubic))
                .Join(fishImage.DOScale(fishScale, rise).SetEase(Ease.OutBack))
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
                _reveal.InsertCallback(badgeTime + badgeDuration, StartBadgePulse);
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
                    Tick();
                }, _price, PriceDuration).SetEase(Ease.InQuad))
                .InsertCallback(countStart + PriceDuration, LandPrice)
                .Insert(countStart + PriceDuration, _priceAnimator.transform.DOPunchScale(Vector3.one * 0.4f, 0.35f, 6));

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

        private void Tick()
        {
            if (Time.unscaledTime < _nextTick) return;

            _nextTick = Time.unscaledTime + TickInterval;
            ServiceLocator.Get<IAudioService>().PlaySfx(tickSound);
        }

        private void LandPrice()
        {
            ServiceLocator.Get<IAudioService>().PlaySfx(priceSound);
            Vibration.Vibrate(80, 255);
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

            PlayExit(confirmEvent)
                .Join(fishImage.DOMove(aquariumButton.position, 0.5f).SetEase(Ease.InBack))
                .Join(fishImage.DOScale(_fishScale * 0.1f, 0.5f).SetEase(Ease.InQuad))
                .AppendCallback(() => aquariumButton.DOPunchScale(Vector3.one * 0.25f, 0.3f).SetUpdate(true));
        }

        private void Sell()
        {
            if (!_actionsReady) return;

            PlayExit(sellEvent)
                .Join(fishImage.DOAnchorPos(_fishPosition + Vector2.left * 1600f, 0.5f).SetEase(Ease.InBack))
                .Join(fishImage.DOLocalRotate(new Vector3(0f, 0f, 540f), 0.5f, RotateMode.LocalAxisAdd).SetEase(Ease.InQuad));
        }

        private Sequence PlayExit(GameEventSO doneEvent)
        {
            SetActionsReady(false);
            StopEffects();
            foreach (Transform child in fishImage.parent)
                child.gameObject.SetActive(child == fishImage);

            _reveal = DOTween.Sequence().SetUpdate(true)
                .Append(background.DOFade(0f, 0.5f));
            _reveal.OnComplete(() =>
            {
                Hide();
                doneEvent.Raise();
            });
            return _reveal;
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
            _canSkip = false;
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
