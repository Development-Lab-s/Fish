using UnityEngine;
using Works.BK._00_Script;

namespace Works.RYU.Script.Quest
{
    public enum QuestType
    {
        Count,
        Total
    }
    
    
    [CreateAssetMenu(fileName = "SO", menuName = "SO/RYU/QuestDataSO", order = 0)]
    public class QuestDataSO : ScriptableObject
    {
        public string questName;
        public QuestType type;
        public int questId;
        public string description;
        public bool isClear;
        public int reward;
        public int progress;
        public FishGrade grade;

    }
}