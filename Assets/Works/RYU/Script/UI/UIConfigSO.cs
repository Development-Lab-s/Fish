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
        [TextArea] public string[] tutorialSteps;
        public string tiltGuide;
        public string yankGuide;

        public string unknownName = "???";
        public string moneyFormat = "{0:N0}원";
        public string sizeFormat = "{0}cm";
        public string sellOneFormat = "바로 팔기 · {0:N0}원";
        public string soldFormat = "+{0:N0}원";
        public string newBadge = "새로 발견!";
        public string recordBadge = "최대 기록!";
        public string equippedLabel = "장착 중";
        public string equipLabel = "장착";
        public string hereLabel = "낚시 중";
        public string moveLabel = "이동";
        public string lockedLabel = "잠김";
        public string lockedReason = "이전 지역을 먼저 열어야 해요";
        public string regionDetailFormat = "물고기 {0}/{1}종";
        public string dexInfoFormat = "{0}/{1}종 발견";
        public string dexHeaderFormat = "{0}  {1}/{2}";
        public string buyConfirmFormat = "{0}\n{1:N0}원에 살까요?";
        public string dexCardFormat = "{0}\n최대 {1}cm";
        [TextArea] public string dexDetailFormat = "최대 기록 {0}cm\n크기 {1}~{2}cm\n가격 {3:N0}~{4:N0}원\n{5}";

        public GradeStyle Grade(FishGrade grade) => grades[(int)grade];

        public string Money(int value) => string.Format(moneyFormat, value);
    }
}
