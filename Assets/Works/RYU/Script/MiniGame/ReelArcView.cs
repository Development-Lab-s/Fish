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
        [SerializeField] private Color red = new(0.91f, 0.35f, 0.31f);
        [SerializeField] private Color green = new(0.435f, 0.827f, 0.561f);
        [SerializeField] private Color yellow = new(0.949f, 0.757f, 0.306f);
        [SerializeField] private Color gray = new(0.54f, 0.58f, 0.6f);
        [SerializeField] private Color good = new(0.498f, 0.82f, 0.545f);
        [SerializeField] private Color bad = new(1f, 0.478f, 0.4f);
        [SerializeField] private Color idle = new(0.953f, 0.929f, 0.886f, 0.35f);
        [SerializeField] private Color dim = new(0.953f, 0.929f, 0.886f, 0.25f);

        private const float ReadOffsetDeg = 8f;

        private readonly List<Image> _bandPool = new();
        private readonly List<RectTransform> _refPool = new();
        private readonly List<Image> _dotPool = new();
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
                if (alpha <= 0f) continue;

                if (band.Color == BandColor.Green && display.TrailLength > 0f)
                {
                    float tail = lane.Sign > 0 ? band.Min : band.Max;
                    float end = tail - lane.Sign * display.TrailLength;
                    DrawBand(Mathf.Min(tail, end), Mathf.Max(tail, end), green, alpha * 0.35f, board, span);
                }
                DrawBand(band.Min, band.Max, ColorOf(band.Color), alpha, board, span);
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
            {
                _refPool.Add(Instantiate(referenceTemplate, referenceTemplate.parent));
                _dotPool.Add(Instantiate(readDotTemplate, readDotTemplate.transform.parent));
                _dotPool.Add(Instantiate(readDotTemplate, readDotTemplate.transform.parent));
            }

            Color read = ReadColor();
            float dir = miniGame.IsTurning ? Mathf.Sign(miniGame.LastRotation) : 0f;
            float dotRadius = readRadius - 13f;

            for (int i = 0; i < _refPool.Count; i++)
            {
                bool active = i < board.References.Count;
                Image left = _dotPool[i * 2], right = _dotPool[i * 2 + 1];
                _refPool[i].gameObject.SetActive(active);
                left.gameObject.SetActive(active);
                right.gameObject.SetActive(active);
                if (!active) continue;

                float angle = AngleOf(board.References[i].Position, board, span);
                _refPool[i].localRotation = Quaternion.Euler(0f, 0f, angle - 90f);
                _refPool[i].anchoredPosition = Polar(angle, readRadius);

                left.rectTransform.anchoredPosition = Polar(angle + ReadOffsetDeg, dotRadius);
                right.rectTransform.anchoredPosition = Polar(angle - ReadOffsetDeg, dotRadius);
                left.color = dir < 0f ? read : dim;
                right.color = dir > 0f ? read : dim;
            }
        }

        private Color ReadColor()
        {
            if (!miniGame.IsTurning) return dim;
            if (miniGame.LastJudge < 0f) return good;
            if (miniGame.LastJudge > 0f) return bad;
            return idle;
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

        private Color ColorOf(BandColor c) => c switch
        {
            BandColor.Green => green,
            BandColor.Yellow => yellow,
            BandColor.Gray => gray,
            _ => red
        };
    }
}
