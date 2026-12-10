using System;
using UnityEngine;
using Works.RYU.Script.EventChannel.SO;

namespace Works.RYU.Script.Quest
{
    public class QuestDataManager : MonoBehaviour
    {
        public static QuestDataManager Instance;
        [SerializeField] private BoolEventSO boolEvent;

        private void Awake()
        {
            if (Instance == null)
                Instance = this;
            else if (Instance != null)
                Destroy(gameObject);
        }

        private void Start()
        {
            boolEvent.OnEventRaised += GetGold;
        }

        private void GetGold(bool success)
        {
            if (success)
            {
                //대충 골드 얻음
            }
        }

        private void OnDestroy()
        {
            boolEvent.OnEventRaised -= GetGold;
        }
    }
}