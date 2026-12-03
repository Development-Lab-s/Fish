using UnityEngine;
using UnityEngine.UI;
using Works.RYU.Script.EventChannel;

namespace Works.RYU.Script
{
    // 잡은 물고기 화면: CatchEvent가 오면 보이고, 확인 버튼을 누르면 숨기고 ConfirmEvent를 보낸다.
    // 상태 머신을 모르고 이벤트 에셋만 안다 (ReelMiniGame과 같은 방식)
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
