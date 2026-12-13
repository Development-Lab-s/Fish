using System.Collections.Generic;
using DevLib.ServiceLocator;
using DevLib.SoundSystem.Runtime;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Works.RYU.Script.UI
{
    public class ClickSound : MonoBehaviour
    {
        [SerializeField] private SoundClipSO clickSound;

        private readonly List<RaycastResult> _hits = new();

        private void LateUpdate()
        {
            if (Pointer.current == null || !Pointer.current.press.wasPressedThisFrame || EventSystem.current == null) return;

            var data = new PointerEventData(EventSystem.current) { position = Pointer.current.position.ReadValue() };
            EventSystem.current.RaycastAll(data, _hits);
            if (_hits.Count == 0) return;

            Button button = _hits[0].gameObject.GetComponentInParent<Button>();
            if (button != null && button.IsInteractable())
                ServiceLocator.Get<IAudioService>().PlaySfx(clickSound);
        }
    }
}
