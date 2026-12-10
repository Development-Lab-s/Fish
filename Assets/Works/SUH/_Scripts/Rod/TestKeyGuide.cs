using UnityEngine;
using UnityEngine.InputSystem;

namespace Works.SUH._Scripts.Rod
{
    public sealed class TestKeyGuide : MonoBehaviour
    {
        private const float ReferenceHeight = 1080f;

        private const string RodKeys =
            "<b>낚싯대</b>\n" +
            "Space 꾹   뒤로 젖히며 힘 모으기\n" +
            "Space 떼기   캐스팅 (오래 누를수록 멀리)\n" +
            "N   톡톡 입질\n" +
            "B   큰 입질\n" +
            "H   챔질 → 파이트\n" +
            "R 꾹   릴 감기\n" +
            "T   텐션\n" +
            "Y   끌어올리기\n" +
            "X   줄 끊김\n";

        private const string LookKeys =
            "\n<b>카메라 - 둘러보기</b>\n" +
            "우클릭 드래그   시점 회전\n" +
            "A / D, ← / →   좌우 회전\n" +
            "W / S, ↑ / ↓   위아래\n" +
            "휠   줌\n";

        private const string NoclipKeys =
            "\n<b>카메라 - 노클립</b>\n" +
            "우클릭 드래그, 방향키   시점 회전\n" +
            "W A S D   이동\n" +
            "Q / E   아래 / 위\n" +
            "Shift   빠르게\n" +
            "휠   줌\n";

        private const string CommonKeys =
            "\nF   노클립 {0}\n" +
            "C   카메라 원위치\n" +
            "F1   안내 숨기기";

        [SerializeField] private Font font;

        private LookAroundCamera _look;
        private GUIStyle _style;
        private GUIStyle _boxStyle;
        private GUIContent _lookGuide;
        private GUIContent _noclipGuide;
        private bool _visible = true;

        private void Awake()
        {
            if (Application.isMobilePlatform)
            {
                enabled = false;
                return;
            }

            _look = GetComponent<LookAroundCamera>();
            _lookGuide = new GUIContent(RodKeys + LookKeys + string.Format(CommonKeys, "꺼짐"));
            _noclipGuide = new GUIContent(RodKeys + NoclipKeys + string.Format(CommonKeys, "<color=#7CFC7C>켜짐</color>"));
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && keyboard.f1Key.wasPressedThisFrame)
                _visible = !_visible;
        }

        private void OnGUI()
        {
            float scale = Screen.height / ReferenceHeight;
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));
            _style ??= CreateStyle();
            _boxStyle ??= new GUIStyle(GUI.skin.box) { normal = { background = Texture2D.whiteTexture } };

            if (!_visible)
            {
                GUI.Label(new Rect(16f, 12f, 400f, 30f), "F1   키 안내 보기", _style);
                return;
            }

            GUIContent guide = _look.IsNoclip ? _noclipGuide : _lookGuide;
            Vector2 size = _style.CalcSize(guide);
            Rect area = new Rect(12f, 12f, size.x + 28f, size.y + 20f);

            Color previous = GUI.color;
            GUI.color = new Color(0f, 0f, 0f, 0.55f);
            GUI.Box(area, GUIContent.none, _boxStyle);
            GUI.color = previous;
            GUI.Label(new Rect(area.x + 14f, area.y + 10f, size.x, size.y), guide, _style);
        }

        private GUIStyle CreateStyle() => new GUIStyle(GUI.skin.label)
        {
            font = font,
            fontSize = 22,
            richText = true,
            wordWrap = false,
            normal = { textColor = Color.white }
        };
    }
}
