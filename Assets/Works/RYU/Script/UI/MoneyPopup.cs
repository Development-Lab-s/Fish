using DevLib.ServiceLocator;
using DevLib.SoundSystem.Runtime;
using DG.Tweening;
using TMPro;
using UnityEngine;
using Works.RYU.Script.Services.GoldService;

namespace Works.RYU.Script.UI
{
    public class MoneyPopup : MonoBehaviour
    {
        [SerializeField] private CanvasGroup group;
        [SerializeField] private TextMeshProUGUI moneyText;
        [SerializeField] private SoundClipSO coinSound;

        private IGoldService _gold;
        private string _format;
        private int _shown;
        private Sequence _sequence;

        private void Start()
        {
            _gold = ServiceLocator.Get<IGoldService>();
            _format = moneyText.text;
            _shown = _gold.Gold;
            group.alpha = 0f;
            _gold.OnChanged += Play;
        }

        private void OnDestroy()
        {
            _gold.OnChanged -= Play;
            _sequence?.Kill();
        }

        private void Play()
        {
            if (_gold.Gold <= _shown)
            {
                _shown = _gold.Gold;
                return;
            }

            ServiceLocator.Get<IAudioService>().PlaySfx(coinSound);
            _sequence?.Kill();
            transform.localScale = Vector3.one;
            _sequence = DOTween.Sequence().SetUpdate(true)
                .Append(group.DOFade(1f, 0.15f))
                .Append(DOTween.To(() => _shown, SetMoney, _gold.Gold, 0.8f).SetEase(Ease.OutCubic))
                .Append(transform.DOPunchScale(Vector3.one * 0.15f, 0.25f))
                .AppendInterval(1f)
                .Append(group.DOFade(0f, 0.3f));
        }

        private void SetMoney(int money)
        {
            _shown = money;
            moneyText.SetText(string.Format(_format, money));
        }
    }
}
