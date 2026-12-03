using UnityEngine;
using UnityEngine.EventSystems;

namespace Works.RYU.Script.MiniGame
{
    // 릴 손잡이 입력: 손가락이 릴 중심 둘레를 돈 각도를 그대로 모은다 (웹 버전과 같은 방식).
    // 조이스틱과 달리 반지름 제한/데드존/되돌아감이 없어서, 손가락이 어디 있든 돌린 만큼 들어온다.
    // 시계 방향 = +
    public class ReelDial : MonoBehaviour, IPointerDownHandler, IInitializePotentialDragHandler, IDragHandler, IPointerUpHandler
    {
        [SerializeField] private float centerGuard = 20f;   // 중심에 너무 가까우면 각도가 튀므로 무시 (px)

        public float TotalAngle { get; private set; }       // 손잡이 그림 회전용
        public bool IsHeld => _pointerId != NoPointer;

        private const int NoPointer = int.MinValue;
        private int _pointerId = NoPointer;
        private float _prevAngle;
        private float _pending;

        // 지난 호출 이후 돌린 각도를 꺼내고 비운다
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

        // 기본은 10px 넘게 움직여야 드래그가 시작돼서 처음에 뻑뻑하고 툭 튄다 → 문턱 없앰
        public void OnInitializePotentialDrag(PointerEventData e) => e.useDragThreshold = false;

        public void OnDrag(PointerEventData e)
        {
            if (e.pointerId != _pointerId) return;
            if (!TryAngle(e, out float angle)) return;

            float d = -Mathf.DeltaAngle(_prevAngle, angle);   // 화면 각도는 반시계가 +이므로 뒤집음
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
