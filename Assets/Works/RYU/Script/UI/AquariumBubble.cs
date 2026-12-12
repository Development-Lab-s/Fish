using UnityEngine;

namespace Works.RYU.Script.UI
{
    public class AquariumBubble : MonoBehaviour
    {
        [SerializeField] private float speed = 120f;

        private RectTransform _rect;
        private RectTransform _area;
        private float _x;

        private void Awake()
        {
            _rect = (RectTransform)transform;
            _area = (RectTransform)transform.parent;
            Respawn(Random.value);
        }

        private void Respawn(float height)
        {
            Vector2 half = _area.rect.size * 0.5f;
            float size = Random.Range(20f, 50f);
            _x = Random.Range(-half.x, half.x);
            _rect.sizeDelta = new Vector2(size, size);
            _rect.anchoredPosition = new Vector2(_x, Mathf.Lerp(-half.y, half.y, height));
        }

        private void Update()
        {
            Vector2 pos = _rect.anchoredPosition;
            pos.y += speed * Time.deltaTime;
            pos.x = _x + Mathf.Sin(pos.y * 0.03f) * 10f;
            _rect.anchoredPosition = pos;
            if (pos.y > _area.rect.height * 0.5f)
                Respawn(0f);
        }
    }
}
