using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Works.SUH._Scripts.Dev
{
    public sealed class DevSpeedButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        private const int MaxSpeed = 10;
        private const float HoldSeconds = 0.5f;
        private const float Released = -1f;

        private TextMeshProUGUI _label;
        private float _pressedAt = Released;
        private bool _held;
        private int _speed = 1;

        private void Update()
        {
            if (_pressedAt == Released || _held) return;
            if (Time.unscaledTime - _pressedAt < HoldSeconds) return;

            _held = true;
            SetSpeed(1);
        }

        private void OnDestroy() => Time.timeScale = 1f;

        public void Bind(TextMeshProUGUI label)
        {
            _label = label;
            SetSpeed(1);
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            _pressedAt = Time.unscaledTime;
            _held = false;
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (_pressedAt == Released) return;
            if (!_held) SetSpeed(_speed % MaxSpeed + 1);
            _pressedAt = Released;
        }

        public void OnPointerExit(PointerEventData eventData) => _pressedAt = Released;

        private void SetSpeed(int speed)
        {
            _speed = speed;
            Time.timeScale = speed;
            _label.SetText($"x{speed}");
        }
    }
}
