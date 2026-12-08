using UnityEngine;
using UnityEngine.InputSystem;

namespace Works.SUH._Scripts.Rod
{
    public sealed class LookAroundCamera : MonoBehaviour
    {
        private const float MinPitch = -35f;
        private const float MaxPitch = 60f;
        private const float NoclipPitchLimit = 89f;
        private const float MinFov = 30f;
        private const float MaxFov = 75f;
        private const float ZoomStep = 0.02f;

        [SerializeField] private float mouseSensitivity = 0.15f;
        [SerializeField] private float keyYawSpeed = 90f;
        [SerializeField] private float moveSpeed = 6f;
        [SerializeField] private float fastMultiplier = 3f;

        private Camera _camera;
        private Vector3 _startPosition;
        private float _startYaw;
        private float _startPitch;
        private float _startFov;
        private float _yaw;
        private float _pitch;

        public bool IsNoclip { get; private set; }

        private void Awake()
        {
            _camera = GetComponent<Camera>();
            Vector3 euler = transform.eulerAngles;
            _yaw = _startYaw = euler.y;
            _pitch = _startPitch = Mathf.DeltaAngle(0f, euler.x);
            _startPosition = transform.position;
            _startFov = _camera.fieldOfView;
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            ApplyMouse(Mouse.current);

            if (keyboard != null)
            {
                if (keyboard.fKey.wasPressedThisFrame) IsNoclip = !IsNoclip;
                if (keyboard.cKey.wasPressedThisFrame) ResetView();

                if (IsNoclip) Fly(keyboard);
                else Rotate(keyboard);
            }

            float limit = IsNoclip ? NoclipPitchLimit : MaxPitch;
            _pitch = Mathf.Clamp(_pitch, IsNoclip ? -NoclipPitchLimit : MinPitch, limit);
            transform.rotation = Quaternion.Euler(_pitch, _yaw, 0f);
        }

        private void ResetView()
        {
            IsNoclip = false;
            transform.position = _startPosition;
            _yaw = _startYaw;
            _pitch = _startPitch;
            _camera.fieldOfView = _startFov;
        }

        private void ApplyMouse(Mouse mouse)
        {
            if (mouse == null) return;

            float scroll = mouse.scroll.ReadValue().y;
            if (scroll != 0f)
                _camera.fieldOfView = Mathf.Clamp(_camera.fieldOfView - scroll * ZoomStep, MinFov, MaxFov);

            if (!mouse.rightButton.isPressed) return;

            Vector2 delta = mouse.delta.ReadValue();
            _yaw += delta.x * mouseSensitivity;
            _pitch -= delta.y * mouseSensitivity;
        }

        private void Rotate(Keyboard keyboard)
        {
            float yaw = Axis(keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed, keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed);
            float pitch = Axis(keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed, keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed);
            _yaw += yaw * keyYawSpeed * Time.deltaTime;
            _pitch += pitch * keyYawSpeed * 0.5f * Time.deltaTime;
        }

        private void Fly(Keyboard keyboard)
        {
            _yaw += Axis(keyboard.rightArrowKey.isPressed, keyboard.leftArrowKey.isPressed) * keyYawSpeed * Time.deltaTime;
            _pitch += Axis(keyboard.downArrowKey.isPressed, keyboard.upArrowKey.isPressed) * keyYawSpeed * 0.5f * Time.deltaTime;

            Vector3 input = new Vector3(
                Axis(keyboard.dKey.isPressed, keyboard.aKey.isPressed),
                Axis(keyboard.eKey.isPressed, keyboard.qKey.isPressed),
                Axis(keyboard.wKey.isPressed, keyboard.sKey.isPressed));
            if (input == Vector3.zero) return;

            float speed = moveSpeed * (keyboard.leftShiftKey.isPressed ? fastMultiplier : 1f);
            Vector3 move = transform.right * input.x + Vector3.up * input.y + transform.forward * input.z;
            transform.position += move.normalized * (speed * Time.deltaTime);
        }

        private static float Axis(bool positive, bool negative) => (positive ? 1f : 0f) - (negative ? 1f : 0f);
    }
}
