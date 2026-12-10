using UnityEngine;

namespace Works.RYU.Script.UI
{
    public class SafeArea : MonoBehaviour
    {
        private void Start()
        {
            var rect = (RectTransform)transform;
            Rect safe = Screen.safeArea;
            rect.anchorMin = new Vector2(safe.xMin / Screen.width, safe.yMin / Screen.height);
            rect.anchorMax = new Vector2(safe.xMax / Screen.width, safe.yMax / Screen.height);
        }
    }
}
