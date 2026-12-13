using UnityEngine;
using UnityEngine.UI;

namespace Works.RYU.Script.UI
{
    public class TabBar : MonoBehaviour
    {
        [SerializeField] private Button[] tabs;
        [SerializeField] private GameObject[] panels;
        [SerializeField] private Color onColor;
        [SerializeField] private Color offColor;

        private int _current;
        private Color _selected;

        private void Awake()
        {
            _selected = tabs[0].image.color;
            for (int i = 0; i < tabs.Length; i++)
            {
                int index = i;
                tabs[i].onClick.AddListener(() => Open(index == _current ? 0 : index));
            }
        }

        public void Open(int index)
        {
            _current = index;
            for (int i = 0; i < tabs.Length; i++)
            {
                if (panels[i] != null)
                    panels[i].SetActive(i == index);
                tabs[i].image.color = i == index ? _selected : Color.clear;
                foreach (Graphic graphic in tabs[i].GetComponentsInChildren<Graphic>())
                    if (graphic != tabs[i].image)
                        graphic.color = i == index ? onColor : offColor;
            }
        }
    }
}
