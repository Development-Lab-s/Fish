using System;
using System.Collections.Generic;
using DevLib.ServiceLocator;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Works.BK._00_Script.SO;
using Works.RYU.Script;
using Works.RYU.Script.MiniGame;
using Works.RYU.Script.Services.GoldService;
using Works.RYU.Script.Stage;
using Works.RYU.Script.Tutorial;
using Works.RYU.Script.UI;
using Object = UnityEngine.Object;

namespace Works.SUH._Scripts.Dev
{
    public sealed class DevUnlock : MonoBehaviour
    {
        private const float ButtonSize = 112f;
        private const float ButtonGap = 16f;
        private const float MarginX = 28f;
        private const float MarginY = 24f;
        private const int IconSize = 96;
        private const float IconHalf = (IconSize - 1) * 0.5f;
        private const float BadgeRadius = 22f;
        private const float BadgeBorder = 3f;

        private static readonly Color BadgeFill = new(0.24f, 0.19f, 0.15f, 0.92f);
        private static readonly Color BadgeEdge = new(0.95f, 0.76f, 0.31f, 0.95f);
        private static readonly Color IconTint = new(0.97f, 0.78f, 0.30f, 1f);
        private static readonly Color LabelColor = new(0.98f, 0.95f, 0.88f, 1f);

        [SerializeField] private StageApplier applier;
        [SerializeField] private ReelMiniGame miniGame;
        [SerializeField] private bool enableInReleaseBuild;
        [SerializeField] private int addMoneyAmount = 10000;
        [SerializeField] private TMP_FontAsset font;

        private readonly List<Object> _bakedAssets = new();
        private Sprite _badge;

        private bool IsDevEnabled => Debug.isDebugBuild || enableInReleaseBuild;

        private void Awake()
        {
            if (!IsDevEnabled) return;

            PlayerSaveSO save = applier.Save;
            save.Load();
            save.openStage = applier.Stages.Length - 1;
            for (int i = 0; i < miniGame.Rods.Length; i++)
                if (!save.ownedRods.Contains(i))
                    save.ownedRods.Add(i);
            save.Save();
        }

        private void Start()
        {
            if (!IsDevEnabled) return;
            CreateButtons();
        }

        private void OnDestroy()
        {
            foreach (Object asset in _bakedAssets)
                Destroy(asset);
        }

        public void AddMoney()
        {
            IGoldService gold = ServiceLocator.Get<IGoldService>();
            gold.AddGold(addMoneyAmount);

            foreach (TabPanel panel in FindObjectsByType<TabPanel>(FindObjectsInactive.Exclude, FindObjectsSortMode.None))
                panel.RefreshView();

            UIManager.Instance.SetnoticeText($"+{addMoneyAmount:N0}원 (현재 {gold.Gold:N0}원)");
        }

        public void SkipTutorial()
        {
            PlayerSaveSO save = applier.Save;
            save.tutorialDone = true;
            save.Save();

            TutorialManager tutorial = FindFirstObjectByType<TutorialManager>(FindObjectsInactive.Include);
            if (tutorial) Destroy(tutorial.gameObject);

            UIManager.Instance.SetnoticeText("튜토리얼 건너뜀");
        }

        private void CreateButtons()
        {
            TabBar tabBar = FindFirstObjectByType<TabBar>(FindObjectsInactive.Include);
            Canvas canvas = tabBar.GetComponentInParent<Canvas>();
            _badge = Bake(BadgeShade);

            Button money = CreateBadge(canvas, tabBar, "DevMoneyButton", 0, Bake(GearShade));
            money.onClick.AddListener(AddMoney);
            money.GetComponentInChildren<TextMeshProUGUI>().SetText($"+{addMoneyAmount:N0}");

            Button speed = CreateBadge(canvas, tabBar, "DevSpeedButton", 1, Bake(SpeedShade));
            speed.gameObject.AddComponent<DevSpeedButton>().Bind(speed.GetComponentInChildren<TextMeshProUGUI>());

            Button skip = CreateBadge(canvas, tabBar, "DevSkipTutorialButton", 2, Bake(SkipShade));
            skip.onClick.AddListener(SkipTutorial);
            skip.GetComponentInChildren<TextMeshProUGUI>().SetText("튜토 스킵");
        }

        private Button CreateBadge(Canvas canvas, TabBar tabBar, string badgeName, int slot, Sprite icon)
        {
            var badge = new GameObject(badgeName, typeof(RectTransform), typeof(Image), typeof(Button));
            var rect = badge.GetComponent<RectTransform>();
            rect.SetParent(canvas.transform, false);
            rect.SetSiblingIndex(tabBar.transform.GetSiblingIndex() + 1);

            float scale = canvas.scaleFactor;
            Rect safe = Screen.safeArea;
            float rightInset = (Screen.width - safe.xMax) / scale;
            float topInset = (Screen.height - safe.yMax) / scale;

            rect.anchorMin = Vector2.one;
            rect.anchorMax = Vector2.one;
            rect.pivot = Vector2.one;
            rect.sizeDelta = new Vector2(ButtonSize, ButtonSize);
            rect.anchoredPosition = new Vector2(-(MarginX + rightInset + slot * (ButtonSize + ButtonGap)), -(MarginY + topInset));

            Image background = badge.GetComponent<Image>();
            background.sprite = _badge;

            Button button = badge.GetComponent<Button>();
            button.targetGraphic = background;

            Image iconImage = CreateChild<Image>(rect, "Icon", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(56f, 56f), new Vector2(0f, 14f));
            iconImage.sprite = icon;
            iconImage.color = IconTint;
            iconImage.preserveAspect = true;
            iconImage.raycastTarget = false;

            TextMeshProUGUI label = CreateChild<TextMeshProUGUI>(rect, "Label", Vector2.zero, Vector2.right, new Vector2(0.5f, 0f), new Vector2(-12f, 34f), new Vector2(0f, 8f));
            label.font = font;
            label.fontSize = 20f;
            label.alignment = TextAlignmentOptions.Center;
            label.color = LabelColor;
            label.raycastTarget = false;
            return button;
        }

        private static T CreateChild<T>(RectTransform parent, string childName, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 size, Vector2 position) where T : Graphic
        {
            var child = new GameObject(childName, typeof(RectTransform), typeof(T));
            var rect = child.GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = pivot;
            rect.sizeDelta = size;
            rect.anchoredPosition = position;
            return child.GetComponent<T>();
        }

        private Sprite Bake(Func<float, float, Color> shade)
        {
            var texture = new Texture2D(IconSize, IconSize, TextureFormat.RGBA32, false)
            {
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear
            };

            var pixels = new Color[IconSize * IconSize];
            for (int y = 0; y < IconSize; y++)
            for (int x = 0; x < IconSize; x++)
                pixels[y * IconSize + x] = shade((x - IconHalf) / IconHalf, (y - IconHalf) / IconHalf);

            texture.SetPixels(pixels);
            texture.Apply();

            Sprite sprite = Sprite.Create(texture, new Rect(0f, 0f, IconSize, IconSize), new Vector2(0.5f, 0.5f), 100f);
            _bakedAssets.Add(texture);
            _bakedAssets.Add(sprite);
            return sprite;
        }

        private static Color BadgeShade(float px, float py)
        {
            float inner = IconHalf - BadgeRadius;
            float dx = Mathf.Max(Mathf.Abs(px) * IconHalf - inner, 0f);
            float dy = Mathf.Max(Mathf.Abs(py) * IconHalf - inner, 0f);
            float edge = Mathf.Sqrt(dx * dx + dy * dy) - BadgeRadius;

            Color color = edge > -BadgeBorder ? BadgeEdge : BadgeFill;
            color.a *= Mathf.Clamp01(0.5f - edge);
            return color;
        }

        private static Color GearShade(float px, float py)
        {
            float radius = Mathf.Sqrt(px * px + py * py);
            float tooth = Mathf.Clamp01(Mathf.Cos(Mathf.Atan2(py, px) * 8f) * 2.2f + 0.5f);
            float outer = Mathf.Lerp(0.56f, 0.78f, tooth);
            float ring = Mathf.Clamp01((outer - radius) * 24f) * Mathf.Clamp01((radius - 0.36f) * 24f);
            float plus = Mathf.Max(Bar(px, py, 0.23f, 0.075f), Bar(py, px, 0.23f, 0.075f));
            return Ink(Mathf.Max(ring, plus));
        }

        private static Color SpeedShade(float px, float py) =>
            Ink(Mathf.Max(Arrow(px, py, -0.7f, 0.05f), Arrow(px, py, -0.05f, 0.7f)));

        private static Color SkipShade(float px, float py)
        {
            float bar = Mathf.Clamp01(Mathf.Min(Mathf.Min(px - 0.36f, 0.58f - px), 0.6f - Mathf.Abs(py)) * 24f);
            return Ink(Mathf.Max(Arrow(px, py, -0.58f, 0.3f), bar));
        }

        private static float Bar(float along, float across, float length, float thickness) =>
            Mathf.Clamp01((length - Mathf.Abs(along)) * 24f) * Mathf.Clamp01((thickness - Mathf.Abs(across)) * 24f);

        private static float Arrow(float px, float py, float left, float right)
        {
            float halfHeight = (right - px) / (right - left) * 0.6f;
            return Mathf.Clamp01(Mathf.Min(px - left, halfHeight - Mathf.Abs(py)) * 24f);
        }

        private static Color Ink(float alpha) => new(1f, 1f, 1f, alpha);
    }
}
