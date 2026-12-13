using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Works.RYU.Script.MiniGame.Board;
using Works.RYU.Script.MiniGame.Strategy.Display;

namespace Works.RYU.Script.MiniGame
{
    // 릴 위 반원 게이지: 빨강 바탕 + 띠 + 판정선 + 읽기 점 (+ '손맛' 진동)
    public class ReelArcView : MonoBehaviour
    {
        [SerializeField] private ReelMiniGame miniGame;
        [SerializeField] private GameObject root;
        [SerializeField] private Image track;
        [SerializeField] private Image bandTemplate;
        [SerializeField] private RectTransform referenceTemplate;
        [SerializeField] private Image readDotTemplate;
        [SerializeField] private float readRadius = 294f;

        [Header("색")]
        [SerializeField] private Color[] bandColors;

        private readonly List<Image> _bandPool = new();
        private readonly List<RectTransform> _refPool = new();
        private int _bandUsed;
        private bool _wasOnGreen;

        private void Awake()
        {
            bandTemplate.gameObject.SetActive(false);
            referenceTemplate.gameObject.SetActive(false);
            readDotTemplate.gameObject.SetActive(false);
            root.SetActive(false);
        }

        private void LateUpdate()
        {
            if (root.activeSelf != miniGame.IsPlaying) root.SetActive(miniGame.IsPlaying);
            if (!miniGame.IsPlaying)
                return;

            ReelBoard board = miniGame.Board;
            DisplayStrategySO display = miniGame.Rod.Display;
            float span = board.Loop ? 360f : 180f;

            DrawArc(track, 0f, 1f, board, span);
            DrawBands(board, display, span);
            DrawReferences(board, span);

            if (display.VibrateOnGreen)
                VibrateOnGreenEnter(board);
        }

        private void DrawBands(ReelBoard board, DisplayStrategySO display, float span)
        {
            _bandUsed = 0;
            foreach (ReelLane lane in board.Lanes)
            foreach (ReelBand band in lane.Bands)
            {
                float alpha = display.BandAlpha(band, board);
                if (alpha <= 0f || band.Used) continue;

                if (band.Color == BandColor.Green && display.TrailLength > 0f)
                {
                    float tail = lane.Sign > 0 ? band.Min : band.Max;
                    float end = tail - lane.Sign * display.TrailLength;
                    DrawBand(Mathf.Min(tail, end), Mathf.Max(tail, end), bandColors[(int)BandColor.Green], alpha * 0.35f, board, span);
                }
                DrawBand(band.Min, band.Max, bandColors[(int)band.Color], alpha, board, span);
            }
            for (int i = _bandUsed; i < _bandPool.Count; i++)
                _bandPool[i].gameObject.SetActive(false);
        }

        private void DrawBand(float min, float max, Color color, float alpha, ReelBoard board, float span)
        {
            if (!board.Loop)
            {
                min = Mathf.Clamp01(min);
                max = Mathf.Clamp01(max);
                if (max - min <= 0f) return;
            }

            if (_bandUsed == _bandPool.Count)
                _bandPool.Add(Instantiate(bandTemplate, bandTemplate.transform.parent));
            Image img = _bandPool[_bandUsed++];
            img.gameObject.SetActive(true);
            color.a = alpha;
            img.color = color;
            DrawArc(img, min, max, board, span);
        }

        private static float AngleOf(float pos, ReelBoard board, float span)
        {
            float start = board.Loop ? 90f : 180f;
            return start - pos * span + board.ViewOffset;
        }

        private static void DrawArc(Image img, float min, float max, ReelBoard board, float span)
        {
            img.fillAmount = (max - min) * span / 360f;
            img.rectTransform.localRotation = Quaternion.Euler(0f, 0f, AngleOf(max, board, span));
        }

        private void DrawReferences(ReelBoard board, float span)
        {
            while (_refPool.Count < board.References.Count)
                _refPool.Add(Instantiate(referenceTemplate, referenceTemplate.parent));

            for (int i = 0; i < _refPool.Count; i++)
            {
                bool active = i < board.References.Count;
                RectTransform marker = _refPool[i];
                marker.gameObject.SetActive(active);
                if (!active) continue;

                float angle = AngleOf(board.References[i].Position, board, span);
                marker.localRotation = Quaternion.Euler(0f, 0f, angle - 90f);
                marker.anchoredPosition = Polar(angle, readRadius);
            }
        }

        private static Vector2 Polar(float deg, float r) =>
            new(Mathf.Cos(deg * Mathf.Deg2Rad) * r, Mathf.Sin(deg * Mathf.Deg2Rad) * r);

        private void VibrateOnGreenEnter(ReelBoard board)
        {
            bool onGreen = false;
            foreach (ReferencePoint r in board.References)
                if (board.AnyBandAt(r.Position) is { Color: BandColor.Green })
                    onGreen = true;

            if (onGreen && !_wasOnGreen)
                Vibration.Vibrate(60);
            _wasOnGreen = onGreen;
        }
    }
}
