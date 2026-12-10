using DG.Tweening;
using TMPro;
using UnityEngine;
using Works.RYU.Script.EventChannel;
using Works.RYU.Script.EventChannel.SO;
using Works.RYU.Script.FSM;
using Works.RYU.Script.UI;

namespace Works.RYU.Script
{
   public class UIManager : MonoBehaviour
   {
      public static UIManager Instance;

      [SerializeField] private UIConfigSO config;
      [SerializeField] private FailReasonEventSO failEvent;
      [SerializeField] private GameObject noticeRoot;
      
      [SerializeField] private TextMeshProUGUI gyroText;
      [SerializeField] private TextMeshProUGUI angleText;
      [SerializeField] private TextMeshProUGUI onTuchText;
      [SerializeField] private TextMeshProUGUI noticeText;
      [SerializeField] private TextMeshProUGUI stateText;

      private Tween _noticeHide;

      public UIConfigSO Config => config;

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

      private void Start()
      {
         SetnoticeText("");
      }

      private void OnDisable()
      {
         failEvent.OnEventRaised -= HandleFailEvent;
         _noticeHide?.Kill();
      }

      private void HandleFailEvent(FailReason obj)
      {
         SetnoticeText(config.failMessages[(int)obj]);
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
         noticeRoot.SetActive(text != "");
         _noticeHide?.Kill();
         _noticeHide = DOVirtual.DelayedCall(3f, () => noticeRoot.SetActive(false));
      }

      public void SetStateText(string text)
      {
         stateText.SetText("상태: " + text);
      }
      
      
      
   }
}
