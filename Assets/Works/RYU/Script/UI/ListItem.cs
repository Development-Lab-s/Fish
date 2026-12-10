using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Works.RYU.Script.UI
{
    public class ListItem : MonoBehaviour
    {
        [SerializeField] private Image icon;
        [SerializeField] private TextMeshProUGUI title;
        [SerializeField] private TextMeshProUGUI detail;
        [SerializeField] private Button button;
        [SerializeField] private TextMeshProUGUI buttonText;

        public void Set(Sprite sprite, string titleText, string detailText, bool silhouette = false)
        {
            icon.gameObject.SetActive(sprite != null);
            icon.sprite = sprite;
            icon.color = silhouette ? Color.black : Color.white;
            title.SetText(titleText);
            detail.SetText(detailText);
        }

        public void SetButton(string label, bool interactable, UnityAction onClick)
        {
            button.gameObject.SetActive(true);
            button.interactable = interactable;
            button.onClick.AddListener(onClick);
            buttonText.SetText(label);
            buttonText.color = interactable ? Color.black : detail.color;
        }
    }
}
