using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using Works.RYU.Script.FSM;

namespace Works.RYU.Script.UI
{
    public class ScreenBuzz : MonoBehaviour
    {
        [SerializeField] private Image edge;
        [SerializeField] private FishingController fishing;

        private Tween _fade;

        private void Awake() => SetAlpha(0f);
        private void OnEnable() => Vibration.Buzzed += Flash;
        private void OnDisable()
        {
            Vibration.Buzzed -= Flash;
            _fade?.Kill();
        }

        private void Flash(long totalMs, long onMs)
        {
            if (fishing.IsHooked) return;

            float strength = Mathf.Clamp(onMs / 500f, 0.12f, 1f);
            float duration = Mathf.Max(90, totalMs) / 1000f;

            _fade?.Kill();
            SetAlpha(0.35f + strength * 0.6f);
            _fade = edge.DOFade(0f, duration * 0.2f).SetDelay(duration * 0.8f).SetUpdate(true);
        }

        private void SetAlpha(float a)
        {
            Color c = edge.color;
            c.a = a;
            edge.color = c;
        }
    }
}
