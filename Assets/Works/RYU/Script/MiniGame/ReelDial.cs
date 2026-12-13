using UnityEngine;
using UnityEngine.EventSystems;

namespace Works.RYU.Script.MiniGame
{
    public class ReelDial : MonoBehaviour, IPointerDownHandler, IInitializePotentialDragHandler, IDragHandler, IPointerUpHandler
    {
        [SerializeField] private float centerGuard = 20f;

        public float TotalAngle { get; private set; }
        public bool IsHeld => _pointerId != NoPointer;

        private const int NoPointer = int.MinValue;
        private int _pointerId = NoPointer;
        private float _prevAngle;
        private float _pending;

        public float ConsumeDelta()
        {
            float d = _pending;
            _pending = 0f;
            return d;
        }

        public void ResetDial()
        {
            _pending = 0f;
            _pointerId = NoPointer;
        }

        public void OnPointerDown(PointerEventData e)
        {
            if (IsHeld) return;
            _pointerId = e.pointerId;
            TryAngle(e, out _prevAngle);
        }

        public void OnInitializePotentialDrag(PointerEventData e) => e.useDragThreshold = false;

        public void OnDrag(PointerEventData e)
        {
            if (e.pointerId != _pointerId) return;
            if (!TryAngle(e, out float angle)) return;

            float d = -Mathf.DeltaAngle(_prevAngle, angle);
            _prevAngle = angle;
            _pending += d;
            TotalAngle += d;
        }

        public void OnPointerUp(PointerEventData e)
        {
            if (e.pointerId == _pointerId) _pointerId = NoPointer;
        }

        private bool TryAngle(PointerEventData e, out float angle)
        {
            Vector2 center = RectTransformUtility.WorldToScreenPoint(e.pressEventCamera, transform.position);
            Vector2 v = e.position - center;
            angle = Mathf.Atan2(v.y, v.x) * Mathf.Rad2Deg;
            if (v.magnitude < centerGuard) { _prevAngle = angle; return false; }
            return true;
        }
    }
}
