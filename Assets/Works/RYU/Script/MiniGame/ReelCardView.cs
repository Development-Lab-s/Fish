using UnityEngine;
using UnityEngine.UI;

namespace Works.RYU.Script.MiniGame
{
    public class ReelCardView : MonoBehaviour
    {
        [SerializeField] private ReelMiniGame miniGame;
        [SerializeField] private GameObject root;
        [SerializeField] private Image escapeFill;

        [Header("색")]
        [SerializeField] private Color warn = new(0.933f, 0.353f, 0.235f);
        [SerializeField] private Color bad = new(1f, 0.478f, 0.4f);

        private Color _good;

        private void Awake()
        {
            _good = escapeFill.color;
            root.SetActive(false);
        }

        private void LateUpdate()
        {
            if (root.activeSelf != miniGame.IsPlaying) root.SetActive(miniGame.IsPlaying);
            if (!miniGame.IsPlaying)
                return;

            float g = Mathf.Clamp01(miniGame.Gauge / miniGame.GaugeMax);
            escapeFill.rectTransform.anchorMax = new Vector2(g, 1f);
            escapeFill.color = g > 0.8f ? bad : g > 0.55f ? warn : _good;
        }
    }
}
