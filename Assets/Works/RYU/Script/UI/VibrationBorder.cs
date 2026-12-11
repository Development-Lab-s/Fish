using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Works.RYU.Script.UI
{
    public class VibrationBorder : MonoBehaviour
    {
        [SerializeField] private Image border;

        private Tween _fade;

        private void Awake() => SetAlpha(0f);

        private void OnEnable() => Vibration.OnVibrate += Flash;

        private void OnDisable()
        {
            Vibration.OnVibrate -= Flash;
            _fade?.Kill();
        }

        private void Flash(long onMs, long totalMs)
        {
            float strength = Mathf.Clamp(onMs / 500f, 0.12f, 1f);
            float duration = Mathf.Max(90f, totalMs) / 1000f;

            _fade?.Kill();
            SetAlpha(0.35f + strength * 0.6f);
            _fade = border.DOFade(0f, duration * 0.2f).SetDelay(duration * 0.8f);
        }

        private void SetAlpha(float alpha)
        {
            Color color = border.color;
            color.a = alpha;
            border.color = color;
        }
    }
}
