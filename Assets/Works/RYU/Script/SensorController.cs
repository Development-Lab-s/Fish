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
        [SerializeField] private float angle;

        private Gyroscope _gyro => PlayerInput.Gyro;
        private AttitudeSensor AttitudeSensor => PlayerInput.AttitudeSensor;
        private Quaternion _referenceAttitude;

        private void Update()
        {
            CheckDevice();
            Gyro();
            Touching();

            if (AttitudeSensor == null)
                return;

            phoneRotation = PlayerInput.AttitudeRotation;
            angle = PlayerInput.IsTouching ? ReturnAngle() : 0;
            UIManager.Instance.SetAngleText(angle);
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
