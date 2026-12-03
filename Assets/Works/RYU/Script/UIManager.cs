using System;
using TMPro;
using UnityEngine;
using Works.RYU.Script.EventChannel;
using Works.RYU.Script.EventChannel.SO;
using Works.RYU.Script.FSM;

namespace Works.RYU.Script
{
   public class UIManager : MonoBehaviour
   {
      public static UIManager Instance;

      [SerializeField] private FailReasonEventSO failEvent;
      
      [SerializeField] private TextMeshProUGUI gyroText;
      [SerializeField] private TextMeshProUGUI angleText;
      [SerializeField] private TextMeshProUGUI onTuchText;
      [SerializeField] private TextMeshProUGUI noticeText;
      [SerializeField] private TextMeshProUGUI stateText;

      private void Awake()
      {
         if (Instance == null)
            Instance = this;
         else
          Destroy(gameObject);
      }

      private void OnEnable()
      {
         failEvent.OnEventRaised += HandleFailEvent;
      }

      private void OnDisable()
      {
         failEvent.OnEventRaised -= HandleFailEvent;
      }

      private void HandleFailEvent(FailReason obj)
      {
         switch (obj)
         {
            case FailReason.CastFail:
               noticeText.SetText("던지기 실패");
               break;
            case FailReason.Escape:
               noticeText.SetText("물고기 탈출");
               break;
            case FailReason.Miss:
               noticeText.SetText("놓쳤어! 큰 진동이 오면 바로 폰을 확 들어");
               break;
            case FailReason.EarlyStrike:
               noticeText.SetText("빈 바늘… 너무 일찍 챘어! 크게 \"쿵\" 올 때까지 기다려");
               break;
            case FailReason.YankFail:
               noticeText.SetText("타이밍을 놓쳤어. 엄청 큰 진동이 오면 바로 뒤로 제쳐!");
               break;
               
         }
      }

      public void SetGyroText(float x, float y, float z)
      {
         gyroText.SetText($"x: {x} , y: {y}, z: {z}" );
      }

      public void SetAngleText(float angle)
      {
         angleText.SetText("각도: " + angle);
      }


      public void SetonTuchText(string text)
      {
         onTuchText.SetText(text);
      }

      public void SetnoticeText(string text)
      {
         noticeText.SetText(text);
      }

      public void SetStateText(string text)
      {
         stateText.SetText("상태: " + text);
      }
      
      
      
   }
}
