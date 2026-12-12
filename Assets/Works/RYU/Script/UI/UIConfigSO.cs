using System;
using UnityEngine;
using Works.BK._00_Script;

namespace Works.RYU.Script.UI
{
    [CreateAssetMenu(fileName = "UIConfig", menuName = "SO/RYU/UIConfigSO")]
    public class UIConfigSO : ScriptableObject
    {
        [Serializable]
        public struct GradeStyle
        {
            public string name;
            public Color color;
        }

        public GradeStyle[] grades;
        public Color unknownColor;
        public Color[] stateColors;

        [TextArea] public string[] failMessages;
        public string tiltGuide;
        public string yankGuide;

        public string unknownName = "???";
        public string moneyFormat = "{0:N0}원";
        public string soldFormat = "+{0:N0}원";
        public string equippedLabel = "장착 중";
        public string equipLabel = "장착";
        public string hereLabel = "낚시 중";
        public string moveLabel = "이동";
        public string lockedLabel = "잠김";
        public string lockedReason = "이전 지역을 먼저 열어야 해요";

        public GradeStyle Grade(FishGrade grade) => grades[(int)grade];

        public string Money(int value) => string.Format(moneyFormat, value);
    }
}
