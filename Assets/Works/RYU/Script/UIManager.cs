using System;
using TMPro;
using UnityEngine;

namespace Works.RYU.Script
{
   public class UIManager : MonoBehaviour
   {
      public static UIManager Instance;
      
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
