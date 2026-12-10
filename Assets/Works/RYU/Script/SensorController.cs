using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using Works.RYU.Script.PlayerInput;
using Gyroscope = UnityEngine.InputSystem.Gyroscope;

namespace Works.RYU.Script
{
    public class SensorController : MonoBehaviour
    {
        [field:SerializeField] public PlayerInputSO PlayerInput { get; private set; }

        [SerializeField] private Quaternion phoneRotation;
        public float Angle { get; private set; }

        private Gyroscope _gyro => PlayerInput.Gyro;
        private AttitudeSensor AttitudeSensor => PlayerInput.AttitudeSensor;
        private Quaternion _referenceAttitude;

        // 최근 각도 기록 (챔질/제치기: '짧은 시간에 얼마나 들어 올렸나')
        private const float HistorySeconds = 0.5f;
        private readonly Queue<(float time, float angle)> _history = new();
        private float _lastAngle;

        private void Update()
        {
            CheckDevice();
            Gyro();
            Touching();

            if (AttitudeSensor == null)
                return;

            phoneRotation = PlayerInput.AttitudeRotation;
            Angle = PlayerInput.IsTouching ? ReturnAngle() : 0;
            UIManager.Instance.SetAngleText(Angle);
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

        // 최근 window초 동안 위로(내 쪽으로) 들어 올린 각도 = 지금 각도 - 그동안 가장 낮았던 각도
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

        public float AngleDrop(float window)
        {
            float max = _lastAngle;
            foreach (var (time, angle) in _history)
            {
                if (time >= Time.time - window)
                    max = Mathf.Max(max, angle);
            }
            return max - _lastAngle;
        }

        private void CheckDevice()
        {
            PlayerInput.SetDevice();
        }

        private void Touching()
        {
            if (PlayerInput.IsTouching)
            {
                UIManager.Instance.SetonTuchText("터치중");
            }
            else
            {
                UIManager.Instance.SetonTuchText("터치 안함");
            }
        }

        private void Gyro()
        {

            if (_gyro == null) return;
            Vector3 speed = PlayerInput.GyroRotation;
            UIManager.Instance.SetGyroText(speed.x, speed.y, speed.z);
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
