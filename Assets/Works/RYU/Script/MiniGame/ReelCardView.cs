using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Works.RYU.Script.MiniGame
{
    // 위쪽 카드: 도망 게이지 막대 + 퍼센트 + 지금 잘 감기는지
    public class ReelCardView : MonoBehaviour
    {
        [SerializeField] private ReelMiniGame miniGame;
        [SerializeField] private GameObject root;
        [SerializeField] private RectTransform escapeFill;
        [SerializeField] private TextMeshProUGUI escapeLabel;
        [SerializeField] private TextMeshProUGUI directionLabel;

        [Header("색")]
        [SerializeField] private Color good = new(0.498f, 0.82f, 0.545f);
        [SerializeField] private Color warn = new(0.933f, 0.353f, 0.235f);
        [SerializeField] private Color bad = new(1f, 0.478f, 0.4f);

        private Image _fillImage;

        private void Awake()
        {
            _fillImage = escapeFill.GetComponent<Image>();
            root.SetActive(false);
        }

        private void LateUpdate()
        {
            if (root.activeSelf != miniGame.IsPlaying) root.SetActive(miniGame.IsPlaying);
            if (!miniGame.IsPlaying)
                return;

            float g = Mathf.Clamp01(miniGame.Gauge / miniGame.GaugeMax) * 100f;
            escapeFill.anchorMax = new Vector2(g / 100f, 1f);
            _fillImage.color = g > 80f ? bad : g > 55f ? warn : good;
            escapeLabel.SetText(g > 80f ? $"도망치기 직전! {g:F0}%" : $"{g:F0}% · 0이 되면 잡아");

            float j = miniGame.IsTurning ? miniGame.LastJudge : 0f;
            directionLabel.SetText(j < 0f ? "잘 감기는 중" : j > 0f ? "빨강! 멈추거나 반대로" : "");
            directionLabel.color = j < 0f ? good : bad;
        }
    }
}
