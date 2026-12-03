using UnityEngine;
using UnityEngine.InputSystem;
using Gyroscope = UnityEngine.InputSystem.Gyroscope;

namespace Works.RYU.Script.PlayerInput
{
    [CreateAssetMenu(fileName = "PlayerInput", menuName = "SO/PlayerInput", order = 0)]
    public class PlayerInputSO : ScriptableObject, Controls.IPlayerActions
    {
        public bool IsTouching { get; private set; }
        public Vector3 GyroRotation { get; private set; }
        public Vector2 JoystickInput {get; private set;}
        public Quaternion AttitudeRotation { get; private set; }
        public AttitudeSensor AttitudeSensor { get; private set; }
        public Gyroscope Gyro {get; private set;}
        
        

        private Controls _controls;

        private void OnEnable()
        {
            SetDevice();

            if (_controls == null)
            {
                _controls = new Controls();
                _controls.Player.SetCallbacks(this);
            }
            _controls.Player.Enable();
            
        }

        public void SetDevice()
        {
            if (Gyro == null)
                Gyro = Gyroscope.current;
            if (Gyro != null && !Gyro.enabled)
                InputSystem.EnableDevice(Gyro);

            if (AttitudeSensor == null || !AttitudeSensor.added)
                AttitudeSensor = AttitudeSensor.current;
            if (AttitudeSensor != null && !AttitudeSensor.enabled)
                InputSystem.EnableDevice(AttitudeSensor);
        }

        private void OnDisable()
        {
            _controls?.Player.Disable();
        }

        public void OnTouch(InputAction.CallbackContext context)
        {
            if(context.performed)
            {
                IsTouching = true;
            }
            else if (context.canceled)
            {
                IsTouching = false;
            }
        }

        public void OnGyro(InputAction.CallbackContext context)
        {
            GyroRotation = context.ReadValue<Vector3>();
        }

        public void OnAttitude(InputAction.CallbackContext context)
        {
            AttitudeRotation = context.ReadValue<Quaternion>();
        }

        public void OnJoystick(InputAction.CallbackContext context)
        {
            JoystickInput = context.ReadValue<Vector2>();
        }
    }

}