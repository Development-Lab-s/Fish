using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Works.RYU.Script.UI
{
    public class ConfirmPopup : MonoBehaviour
    {
        [SerializeField] private GameObject root;
        [SerializeField] private TextMeshProUGUI message;
        [SerializeField] private Button yesButton;
        [SerializeField] private Button noButton;

        private UnityAction _onYes;

        private void Awake()
        {
            yesButton.onClick.AddListener(Yes);
            noButton.onClick.AddListener(() => root.SetActive(false));
            root.SetActive(false);
        }

        public void Show(string text, UnityAction onYes)
        {
            _onYes = onYes;
            message.SetText(text);
            root.SetActive(true);
        }

        private void Yes()
        {
            root.SetActive(false);
            _onYes.Invoke();
        }
    }
}
