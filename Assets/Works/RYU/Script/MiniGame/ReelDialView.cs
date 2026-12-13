using UnityEngine;
using UnityEngine.UI;

namespace Works.RYU.Script.MiniGame
{
    public class ReelDialView : MonoBehaviour
    {
        [SerializeField] private ReelMiniGame miniGame;
        [SerializeField] private GameObject root;
        [SerializeField] private Image ring;
        [SerializeField] private RectTransform knob;

        [Header("색")]
        [SerializeField] private Color good = new(0.498f, 0.82f, 0.545f);
        [SerializeField] private Color bad = new(1f, 0.478f, 0.4f);

        private Color _idle;

        private void Awake()
        {
            _idle = ring.color;
            root.SetActive(false);
        }

        private void LateUpdate()
        {
            if (root.activeSelf != miniGame.IsPlaying) root.SetActive(miniGame.IsPlaying);
            if (!miniGame.IsPlaying)
                return;

            float j = miniGame.IsTurning ? miniGame.LastJudge : 0f;
            ring.color = j < 0f ? good : j > 0f ? bad : _idle;
            knob.localRotation = Quaternion.Euler(0f, 0f, -miniGame.Dial.TotalAngle);
        }
    }
}
