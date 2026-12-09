using UnityEngine;
using UnityEngine.UI;
using Works.RYU.Script.EventChannel;

namespace Works.RYU.Script
{
    public class CatchView : MonoBehaviour
    {
        [SerializeField] private GameEventSO catchEvent;
        [SerializeField] private GameEventSO confirmEvent;
        [SerializeField] private GameObject root;
        [SerializeField] private Button confirmButton;

        private void Awake() => root.SetActive(false);

        private void OnEnable()
        {
            catchEvent.OnEventRaised += Show;
            confirmButton.onClick.AddListener(Confirm);
        }

        private void OnDisable()
        {
            catchEvent.OnEventRaised -= Show;
            confirmButton.onClick.RemoveListener(Confirm);
        }

        private void Show() => root.SetActive(true);

        private void Confirm()
        {
            root.SetActive(false);
            confirmEvent.Raise();
        }
    }
}
