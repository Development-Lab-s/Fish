using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Works.RYU.Script.EventChannel;
using Works.RYU.Script.EventChannel.SO;

namespace Works.RYU.Script
{
    public class CatchView : MonoBehaviour
    {
        [SerializeField] private FishCaughtEventSO fishCaughtEvent;
        [SerializeField] private GameEventSO confirmEvent;
        [SerializeField] private GameObject root;
        [SerializeField] private Button confirmButton;
        [SerializeField] private TextMeshProUGUI fishText;
        [SerializeField] private FishPreview preview;
        [SerializeField] private RectTransform fishImage;
        [SerializeField] private Image background;

        private Vector2 _fishPosition;
        private float _backgroundAlpha;
        private Sequence _reveal;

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
        }

        private void OnDisable()
        {
            fishCaughtEvent.OnEventRaised -= Show;
            confirmButton.onClick.RemoveListener(Confirm);
            _reveal?.Kill();
        }

        private void Show(CatchResult result)
        {
            root.SetActive(true);
            fishText.SetText($"{result.Data.displayName}  {result.Fish.size}cm");
            preview.Show(result.Data.prefab);
            PlayReveal();
        }

        private void PlayReveal()
        {
            _reveal?.Kill();

            fishImage.anchoredPosition = _fishPosition + Vector2.down * 900f;
            fishImage.localScale = Vector3.one * 0.25f;
            fishImage.localRotation = Quaternion.Euler(0f, 0f, 50f);
            background.color = Color.clear;
            fishText.alpha = 0f;

            _reveal = DOTween.Sequence()
                .Append(fishImage.DOAnchorPos(_fishPosition, 0.45f).SetEase(Ease.OutCubic))
                .Join(fishImage.DOScale(1f, 0.45f).SetEase(Ease.OutBack))
                .Join(fishImage.DOLocalRotate(Vector3.zero, 0.45f))
                .Join(background.DOFade(_backgroundAlpha, 0.45f))
                .Insert(0.35f, fishText.DOFade(1f, 0.3f));
        }

        private void Confirm()
        {
            _reveal?.Kill();
            root.SetActive(false);
            preview.Clear();
            confirmEvent.Raise();
        }
    }
}
