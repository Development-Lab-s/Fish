using UnityEngine;
using UnityEngine.InputSystem;
using Works.SUH._Scripts.Rod.Interface;

namespace Works.SUH._Scripts.Rod
{
    public sealed class RodTestDriver : MonoBehaviour
    {
        [SerializeField] private float chargeTime = 1.2f;

        private IFishingRod _rod;
        private float _chargeStart = -1f;

        private void Awake() => _rod = GetComponentInChildren<IFishingRod>();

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

            if (!keyboard.spaceKey.wasReleasedThisFrame || _chargeStart < 0f) return;

            _rod.Cast((Time.time - _chargeStart) / chargeTime);
            _chargeStart = -1f;
        }
    }
}
