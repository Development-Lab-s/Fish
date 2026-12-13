using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using Works.RYU.Script.PlayerInput;

namespace Works.RYU.Script
{
    public class SensorController : MonoBehaviour
    {
        [field:SerializeField] public PlayerInputSO PlayerInput { get; private set; }

        [SerializeField] private Quaternion phoneRotation;

        private AttitudeSensor AttitudeSensor => PlayerInput.AttitudeSensor;
        private Quaternion _referenceAttitude;

        private const float HistorySeconds = 0.5f;
        private readonly Queue<(float time, float angle)> _history = new();
        private float _lastAngle;

        private void Update()
        {
            CheckDevice();

            if (AttitudeSensor == null)
                return;

            phoneRotation = PlayerInput.AttitudeRotation;
            RecordAngle();
        }

        private void RecordAngle()
        {
            float now = Time.time;
            _lastAngle = ReturnAngle();
            _history.Enqueue((now, _lastAngle));
            while (_history.Peek().time < now - HistorySeconds)
                _history.Dequeue();
        }

        public float AngleRise(float window)
        {
            float min = _lastAngle;
            foreach (var (time, angle) in _history)
            {
                if (time >= Time.time - window)
                    min = Mathf.Min(min, angle);
            }
            return _lastAngle - min;
        }

        private void CheckDevice()
        {
            PlayerInput.SetDevice();
        }

        private float GetAngle(Quaternion reference, Quaternion current)
        {
            Vector3 axis = reference * Vector3.right;

            Vector3 refUp = Vector3.ProjectOnPlane(reference * Vector3.up, axis);
            Vector3 curUp = Vector3.ProjectOnPlane(current * Vector3.up, axis);
            return Vector3.SignedAngle(refUp, curUp, axis);
        }

        public void SetReference()
        {
            _referenceAttitude = PlayerInput.AttitudeRotation;
            _history.Clear();
        }

        public float ReturnAngle()
        {
            Quaternion current = PlayerInput.AttitudeRotation;
            if (Quaternion.Dot(current, current) < 0.5f)
                return 0;
            return GetAngle(_referenceAttitude, current);
        }

    }
}
