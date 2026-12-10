using System;
using UnityEngine;
using Works.RYU.Script.EventChannel;

namespace Works.RYU.Script.Tutorial
{
    public class TutorialManager : MonoBehaviour
    {
        public static TutorialManager Instance;

        [SerializeField] private GameEventSO thorwRow;
        [SerializeField] private GameEventSO raise;
        [SerializeField] private GameEventSO playMinigame;
        //구조 어떻게 갈꺼냐면 튜토리얼 보여줄게 일단 낚싯대 던지기.
        // 핸드폰 낚아 올리기
        // 미니게임 진행
        // 마지막에 또 낚아 올리기.

        private void Awake()
        {
            if (Instance == null)
                Instance = this;
            else if (Instance != null)
                Destroy(gameObject);
        }

        private void Start()
        {
            thorwRow.OnEventRaised += ShowVideoThorwRow;
           // raise.OnEventRaised += 
        }

        public void ShowVideoThorwRow()
        {
            
        }
    }
}