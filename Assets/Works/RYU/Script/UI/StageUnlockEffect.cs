using DG.Tweening;
using TMPro;
using UnityEngine;

namespace Works.RYU.Script.UI
{
    public class StageUnlockEffect : MonoBehaviour
    {
        [SerializeField] private CanvasGroup group;
        [SerializeField] private TextMeshProUGUI nameText;

        private Sequence _sequence;

        private void Awake()
        {
            group.alpha = 0f;
            group.blocksRaycasts = false;
        }

        public void Play(string stageName, TweenCallback onDark)
        {
            _sequence?.Kill();
            nameText.SetText(stageName);
            nameText.alpha = 0f;
            group.blocksRaycasts = true;
            _sequence = DOTween.Sequence()
                .Append(group.DOFade(1f, 0.4f))
                .AppendCallback(onDark)
                .Append(nameText.DOFade(1f, 0.4f))
                .AppendInterval(1f)
                .Append(group.DOFade(0f, 0.6f))
                .OnComplete(() => group.blocksRaycasts = false);
        }

        private void OnDestroy() => _sequence?.Kill();
    }
}
