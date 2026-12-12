using UnityEngine;
using UnityEngine.InputSystem;
using Works.SUH._Scripts.Rod.Interface;

namespace Works.SUH._Scripts.Rod
{
    public sealed class RodTestDriver : MonoBehaviour
    {
        private const float GaugeWidth = 360f;
        private const float GaugeHeight = 18f;
        private const float ReferenceHeight = 1080f;

        private static readonly Color GaugeBack = new Color(0f, 0f, 0f, 0.55f);
        private static readonly Color GaugeLow = new Color(0.45f, 0.85f, 1f);
        private static readonly Color GaugeFull = new Color(1f, 0.55f, 0.2f);

        [SerializeField] private float chargeTime = 1.2f;

        private IFishingRod _rod;
        private float _chargeStart = -1f;
        private float _power;

        private void Awake()
        {
            enabled = Debug.isDebugBuild;
            _rod = GetComponentInChildren<IFishingRod>();
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null) return;

            UpdateCharge(keyboard);

            if (keyboard.nKey.wasPressedThisFrame) _rod.Nibble();
            if (keyboard.bKey.wasPressedThisFrame) _rod.Bite();
            if (keyboard.hKey.wasPressedThisFrame) _rod.HookSet();
            if (keyboard.tKey.wasPressedThisFrame) _rod.Tension();
            if (keyboard.yKey.wasPressedThisFrame) _rod.Yank();
            if (keyboard.xKey.wasPressedThisFrame) _rod.Snap();
            if (keyboard.rKey.wasPressedThisFrame) _rod.Reel(true);
            if (keyboard.rKey.wasReleasedThisFrame) _rod.Reel(false);
        }

        private void UpdateCharge(Keyboard keyboard)
        {
            if (keyboard.spaceKey.wasPressedThisFrame && !_rod.IsLineOut)
                _chargeStart = Time.time;

            if (_chargeStart < 0f) return;

            _power = Mathf.Clamp01((Time.time - _chargeStart) / chargeTime);

            if (!keyboard.spaceKey.wasReleasedThisFrame)
            {
                _rod.Charge(_power);
                return;
            }

            _rod.Cast(_power);
            _chargeStart = -1f;
        }

        private void OnGUI()
        {
            if (_chargeStart < 0f) return;

            float scale = Screen.height / ReferenceHeight;
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));

            float x = (Screen.width / scale - GaugeWidth) * 0.5f;
            float y = ReferenceHeight * 0.78f;

            Color previous = GUI.color;
            GUI.color = GaugeBack;
            GUI.DrawTexture(new Rect(x - 3f, y - 3f, GaugeWidth + 6f, GaugeHeight + 6f), Texture2D.whiteTexture);
            GUI.color = _power >= 1f ? GaugeFull : Color.Lerp(GaugeLow, GaugeFull, _power * 0.6f);
            GUI.DrawTexture(new Rect(x, y, GaugeWidth * _power, GaugeHeight), Texture2D.whiteTexture);
            GUI.color = previous;
        }
    }
}
