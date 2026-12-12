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

namespace Works.SUH._Scripts.Dev
{
    public sealed class DevUnlock : MonoBehaviour
    {
        private const float ButtonSize = 112f;
        private const float MarginX = 28f;
        private const float MarginY = 24f;
        private const float ButtonGap = 16f;

        [SerializeField] private StageApplier applier;
        [SerializeField] private ReelMiniGame miniGame;

        [Header("Dev UI")]
        [SerializeField] private bool enableInReleaseBuild = true;
        [SerializeField] private int addMoneyAmount = 10000;
        [SerializeField] private Sprite devIconSprite;
        [SerializeField] private TMP_FontAsset font;

        private readonly List<Object> _runtimeAssets = new();

        private bool IsDevEnabled => Debug.isDebugBuild || enableInReleaseBuild;

        private void Awake()
        {
            if (!IsDevEnabled) return;
            if (applier == null || applier.Save == null) return;

            PlayerSaveSO save = applier.Save;
            save.Load();
            save.openStage = applier.Stages.Length - 1;
            if (miniGame != null)
            {
                for (int i = 0; i < miniGame.Rods.Length; i++)
                    if (!save.ownedRods.Contains(i))
                        save.ownedRods.Add(i);
            }
            save.Save();
        }

        private void Start()
        {
            if (!IsDevEnabled) return;
            CreateDevButtons();
        }

        private void OnDestroy()
        {
            foreach (Object asset in _runtimeAssets)
                if (asset != null)
                    Destroy(asset);
            _runtimeAssets.Clear();
        }

        /// <summary>Adds configured dev money to save data and updates active UI.</summary>
        public void AddMoney()
        {
            IGoldService gold = ServiceLocator.Get<IGoldService>();
            gold.AddGold(addMoneyAmount);

            foreach (TabPanel panel in FindObjectsByType<TabPanel>(FindObjectsInactive.Exclude, FindObjectsSortMode.None))
                panel.RefreshView();

            if (UIManager.Instance != null)
                UIManager.Instance.SetnoticeText($"+{addMoneyAmount:N0}원 (현재 {gold.Gold:N0}원)");
        }

        public void SkipTutorial()
        {
            if (applier == null || applier.Save == null) return;

            PlayerSaveSO save = applier.Save;
            save.tutorialDone = true;
            save.Save();

            TutorialManager tutorial = FindFirstObjectByType<TutorialManager>(FindObjectsInactive.Include);
            if (tutorial != null)
                Destroy(tutorial.gameObject);

            if (UIManager.Instance != null)
                UIManager.Instance.SetnoticeText("튜토리얼 건너뜀");
        }

        private void CreateDevButtons()
        {
            TabBar tabBar = FindFirstObjectByType<TabBar>(FindObjectsInactive.Include);
            Canvas canvas = tabBar != null
                ? tabBar.GetComponentInParent<Canvas>()
                : FindFirstObjectByType<Canvas>(FindObjectsInactive.Include);
            if (canvas == null) return;

            Button money = CreateBadge(canvas, tabBar, "DevMoneyButton", 0, devIconSprite != null ? devIconSprite : CreateDevGearSprite());
            money.onClick.AddListener(AddMoney);
            money.GetComponentInChildren<TextMeshProUGUI>().SetText($"+{addMoneyAmount:N0}");

            Button speed = CreateBadge(canvas, tabBar, "DevSpeedButton", 1, CreateSpeedSprite());
            speed.gameObject.AddComponent<DevSpeedButton>().Bind(speed.GetComponentInChildren<TextMeshProUGUI>());

            Button skip = CreateBadge(canvas, tabBar, "DevSkipTutorialButton", 2, CreateSkipSprite());
            skip.onClick.AddListener(SkipTutorial);
            skip.GetComponentInChildren<TextMeshProUGUI>().SetText("튜토 스킵");
        }

        private Button CreateBadge(Canvas canvas, TabBar tabBar, string badgeName, int slot, Sprite icon)
        {
            var buttonObj = new GameObject(badgeName, typeof(RectTransform), typeof(Image), typeof(Button));
            var rect = buttonObj.GetComponent<RectTransform>();
            rect.SetParent(canvas.transform, false);
            if (tabBar != null && tabBar.transform.parent == canvas.transform)
                rect.SetSiblingIndex(tabBar.transform.GetSiblingIndex() + 1);

            float scale = canvas.scaleFactor > 0f ? canvas.scaleFactor : 1f;
            Rect safe = Screen.safeArea;
            float rightInset = (Screen.width - safe.xMax) / scale;
            float topInset = (Screen.height - safe.yMax) / scale;

            rect.anchorMin = Vector2.one;
            rect.anchorMax = Vector2.one;
            rect.pivot = Vector2.one;
            rect.sizeDelta = new Vector2(ButtonSize, ButtonSize);
            rect.anchoredPosition = new Vector2(-(MarginX + rightInset + slot * (ButtonSize + ButtonGap)), -(MarginY + topInset));

            Image bg = buttonObj.GetComponent<Image>();
            bg.sprite = CreateRoundedBadgeSprite();
            bg.color = Color.white;
            bg.raycastTarget = true;

            Button button = buttonObj.GetComponent<Button>();
            button.targetGraphic = bg;

            var iconObj = new GameObject("Icon", typeof(RectTransform), typeof(Image));
            var iconRect = iconObj.GetComponent<RectTransform>();
            iconRect.SetParent(rect, false);
            iconRect.anchorMin = new Vector2(0.5f, 0.5f);
            iconRect.anchorMax = new Vector2(0.5f, 0.5f);
            iconRect.pivot = new Vector2(0.5f, 0.5f);
            iconRect.sizeDelta = new Vector2(56f, 56f);
            iconRect.anchoredPosition = new Vector2(0f, 14f);

            Image iconImage = iconObj.GetComponent<Image>();
            iconImage.sprite = icon;
            iconImage.color = new Color(0.97f, 0.78f, 0.30f, 1f);
            iconImage.preserveAspect = true;
            iconImage.raycastTarget = false;

            var labelObj = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
            var labelRect = labelObj.GetComponent<RectTransform>();
            labelRect.SetParent(rect, false);
            labelRect.anchorMin = new Vector2(0f, 0f);
            labelRect.anchorMax = new Vector2(1f, 0f);
            labelRect.pivot = new Vector2(0.5f, 0f);
            labelRect.sizeDelta = new Vector2(-12f, 34f);
            labelRect.anchoredPosition = new Vector2(0f, 8f);

            TextMeshProUGUI label = labelObj.GetComponent<TextMeshProUGUI>();
            TMP_FontAsset resolvedFont = ResolveFont();
            if (resolvedFont != null) label.font = resolvedFont;
            label.fontSize = 20f;
            label.alignment = TextAlignmentOptions.Center;
            label.color = new Color(0.98f, 0.95f, 0.88f, 1f);
            label.raycastTarget = false;
            return button;
        }

        private TMP_FontAsset ResolveFont()
        {
            if (font != null) return font;
            foreach (TextMeshProUGUI tmp in FindObjectsByType<TextMeshProUGUI>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                if (tmp.font != null)
                    return tmp.font;
            return TMP_Settings.defaultFontAsset;
        }

        private Sprite CreateRoundedBadgeSprite()
        {
            const int size = 96;
            const float radius = 22f;
            const float border = 3f;
            float half = (size - 1) * 0.5f;

            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear
            };
            Color[] pixels = new Color[size * size];
            Color fill = new(0.24f, 0.19f, 0.15f, 0.92f);
            Color edge = new(0.95f, 0.76f, 0.31f, 0.95f);

            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float dx = Mathf.Max(Mathf.Abs(x - half) - (half - radius), 0f);
                float dy = Mathf.Max(Mathf.Abs(y - half) - (half - radius), 0f);
                float dist = Mathf.Sqrt(dx * dx + dy * dy) - radius;
                float alpha = Mathf.Clamp01(0.5f - dist);

                Color c = dist > -border ? edge : fill;
                c.a *= alpha;
                pixels[y * size + x] = c;
            }

            tex.SetPixels(pixels);
            tex.Apply();
            return RegisterSprite(tex);
        }

        private Sprite CreateDevGearSprite()
        {
            const int size = 96;
            float half = (size - 1) * 0.5f;

            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear
            };
            Color[] pixels = new Color[size * size];

            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float px = (x - half) / half;
                float py = (y - half) / half;
                float r = Mathf.Sqrt(px * px + py * py);
                float angle = Mathf.Atan2(py, px);

                float tooth = Mathf.Clamp01(Mathf.Cos(angle * 8f) * 2.2f + 0.5f);
                float outerR = Mathf.Lerp(0.56f, 0.78f, tooth);
                float gearRing = Mathf.Clamp01((outerR - r) * 24f) * Mathf.Clamp01((r - 0.36f) * 24f);

                float hBar = Mathf.Clamp01((0.23f - Mathf.Abs(px)) * 24f) * Mathf.Clamp01((0.075f - Mathf.Abs(py)) * 24f);
                float vBar = Mathf.Clamp01((0.23f - Mathf.Abs(py)) * 24f) * Mathf.Clamp01((0.075f - Mathf.Abs(px)) * 24f);
                float plus = Mathf.Max(hBar, vBar);

                float alpha = Mathf.Clamp01(Mathf.Max(gearRing, plus));
                pixels[y * size + x] = new Color(1f, 1f, 1f, alpha);
            }

            tex.SetPixels(pixels);
            tex.Apply();
            return RegisterSprite(tex);
        }

        private Sprite CreateSpeedSprite()
        {
            const int size = 96;
            float half = (size - 1) * 0.5f;

            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear
            };
            Color[] pixels = new Color[size * size];

            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float px = (x - half) / half;
                float py = (y - half) / half;
                float alpha = Mathf.Max(Arrow(px, py, -0.7f, 0.05f), Arrow(px, py, -0.05f, 0.7f));
                pixels[y * size + x] = new Color(1f, 1f, 1f, alpha);
            }

            tex.SetPixels(pixels);
            tex.Apply();
            return RegisterSprite(tex);
        }

        private Sprite CreateSkipSprite()
        {
            const int size = 96;
            float half = (size - 1) * 0.5f;

            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear
            };
            Color[] pixels = new Color[size * size];

            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float px = (x - half) / half;
                float py = (y - half) / half;
                float bar = Mathf.Clamp01(Mathf.Min(Mathf.Min(px - 0.36f, 0.58f - px), 0.6f - Mathf.Abs(py)) * 24f);
                float alpha = Mathf.Max(Arrow(px, py, -0.58f, 0.3f), bar);
                pixels[y * size + x] = new Color(1f, 1f, 1f, alpha);
            }

            tex.SetPixels(pixels);
            tex.Apply();
            return RegisterSprite(tex);
        }

        private static float Arrow(float px, float py, float left, float right)
        {
            float halfHeight = (right - px) / (right - left) * 0.6f;
            float inside = Mathf.Min(px - left, halfHeight - Mathf.Abs(py));
            return Mathf.Clamp01(inside * 24f);
        }

        private Sprite RegisterSprite(Texture2D tex)
        {
            var sprite = Sprite.Create(tex, new Rect(0f, 0f, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100f);
            _runtimeAssets.Add(tex);
            _runtimeAssets.Add(sprite);
            return sprite;
        }
    }
}
