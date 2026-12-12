using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Works.RYU.Script.UI
{
    public enum ItemState
    {
        Current,
        Available,
        Buyable,
        Locked
    }

    public class ListItem : MonoBehaviour
    {
        [SerializeField] private Image frame;
        [SerializeField] private Image icon;
        [SerializeField] private TextMeshProUGUI title;
        [SerializeField] private TextMeshProUGUI detail;
        [SerializeField] private Button button;
        [SerializeField] private TextMeshProUGUI buttonText;
        [SerializeField] private Button cardButton;

        public string TitleFormat => title.text;
        public string DetailFormat => detail.text;

        public void Set(Sprite sprite, string titleText, string detailText, bool silhouette = false)
        {
            icon.gameObject.SetActive(sprite != null);
            icon.sprite = sprite;
            icon.color = silhouette ? Color.black : Color.white;
            title.SetText(titleText);
            detail.SetText(detailText);
        }

        public void SetFrame(Color color) => frame.color = color;

        public void SetButton(string label, ItemState state, Color color, UnityAction onClick)
        {
            button.gameObject.SetActive(true);
            button.image.color = color;
            button.interactable = state == ItemState.Available || state == ItemState.Buyable;
            button.onClick.AddListener(onClick);
            buttonText.SetText(label);
        }

        public void SetClick(UnityAction onClick)
        {
            cardButton.interactable = onClick != null;
            if (onClick != null)
                cardButton.onClick.AddListener(onClick);
        }
    }
}
