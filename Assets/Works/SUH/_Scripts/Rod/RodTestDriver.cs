using UnityEngine;
using UnityEngine.InputSystem;

namespace Works.SUH._Scripts.Rod
{
    public sealed class RodTestDriver : MonoBehaviour
    {
        [SerializeField] private FishingRod rod;
        [SerializeField] private float chargeTime = 1.2f;

        private float _chargeStart = -1f;

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null) return;

            UpdateCharge(keyboard);

            if (keyboard.nKey.wasPressedThisFrame) rod.Nibble();
            if (keyboard.bKey.wasPressedThisFrame) rod.Bite();
            if (keyboard.hKey.wasPressedThisFrame) rod.HookSet();
            if (keyboard.tKey.wasPressedThisFrame) rod.Tension();
            if (keyboard.yKey.wasPressedThisFrame) rod.Yank();
            if (keyboard.xKey.wasPressedThisFrame) rod.Snap();
            if (keyboard.rKey.wasPressedThisFrame) rod.Reel(true);
            if (keyboard.rKey.wasReleasedThisFrame) rod.Reel(false);
        }

        private void UpdateCharge(Keyboard keyboard)
        {
            if (keyboard.spaceKey.wasPressedThisFrame && !rod.IsLineOut)
                _chargeStart = Time.time;

            if (!keyboard.spaceKey.wasReleasedThisFrame || _chargeStart < 0f) return;

            rod.Cast((Time.time - _chargeStart) / chargeTime);
            _chargeStart = -1f;
        }
    }
}
