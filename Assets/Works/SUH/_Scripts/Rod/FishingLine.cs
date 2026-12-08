using UnityEngine;
using Works.SUH._Scripts.Rod.Data;

namespace Works.SUH._Scripts.Rod
{
    public sealed class FishingLine : MonoBehaviour
    {
        private const float MoveThresholdSqr = 0.000025f;
        private const float SagThreshold = 0.0005f;

        [SerializeField] private CastLineSO data;

        private LineRenderer _line;
        private Vector3[] _points;
        private Vector3 _lastStart;
        private Vector3 _lastEnd;
        private float _lastSag = -1f;
        private float _sag;
        private float _sagRatio;
        private float _floorY = float.NegativeInfinity;

        private void Awake()
        {
            _line = GetComponent<LineRenderer>();
            _line.useWorldSpace = true;
            _line.positionCount = 0;
            _line.enabled = false;
            _points = new Vector3[data.maxSegments + 1];
        }

        public void Show(Vector3 start, Vector3 end, float sagRatio)
        {
            _sagRatio = sagRatio;
            _sag = Vector3.Distance(start, end) * sagRatio;
            _lastSag = -1f;
            _line.enabled = true;
            Draw(start, end, 0f);
        }

        public void Hide()
        {
            _line.enabled = false;
            _line.positionCount = 0;
        }

        public void SetSlack(float sagRatio) => _sagRatio = sagRatio;

        public void SetFloor(float y) => _floorY = y;

        public void Draw(Vector3 start, Vector3 end, float deltaTime)
        {
            float length = Vector3.Distance(start, end);
            float blend = 1f - Mathf.Exp(-data.sagSharpness * deltaTime);
            _sag = Mathf.Lerp(_sag, length * _sagRatio, blend);

            bool moved = (start - _lastStart).sqrMagnitude > MoveThresholdSqr
                         || (end - _lastEnd).sqrMagnitude > MoveThresholdSqr;
            if (!moved && Mathf.Abs(_sag - _lastSag) < SagThreshold) return;

            _lastStart = start;
            _lastEnd = end;
            _lastSag = _sag;

            int segments = Mathf.Clamp(Mathf.CeilToInt(length / data.segmentLength), data.minSegments, data.maxSegments);
            Vector3 control = (start + end) * 0.5f;
            control.y = Mathf.Max(control.y - _sag * 2f, _floorY * 2f - (start.y + end.y) * 0.5f);

            float step = 1f / segments;
            for (int i = 0; i <= segments; i++)
            {
                float t = i * step;
                float u = 1f - t;
                _points[i] = u * u * start + 2f * u * t * control + t * t * end;
            }

            if (_line.positionCount != segments + 1)
                _line.positionCount = segments + 1;
            _line.SetPositions(_points);
        }
    }
}
