using TMPro;
using UnityEngine;
using Works.RYU.Script.EventChannel;
using Works.RYU.Script.EventChannel.SO;
using Works.RYU.Script.FSM;
using Works.RYU.Script.Stage;
using Works.RYU.Script.UI;

namespace Works.RYU.Script.Tutorial
{
    public class TutorialManager : MonoBehaviour
    {
        [SerializeField] private UIConfigSO config;
        [SerializeField] private StageApplier stage;
        [SerializeField] private GameObject root;
        [SerializeField] private TextMeshProUGUI stepText;
        [SerializeField] private GameEventSO castEvent;
        [SerializeField] private GameEventSO hookEvent;
        [SerializeField] private BoolEventSO reelResultEvent;
        [SerializeField] private GameEventSO catchEvent;
        [SerializeField] private FailReasonEventSO failEvent;

        private void Start()
        {
            if (stage.Save.tutorialDone)
            {
                gameObject.SetActive(false);
                return;
            }

            castEvent.OnEventRaised += ShowBite;
            hookEvent.OnEventRaised += ShowReel;
            reelResultEvent.OnEventRaised += ShowYank;
            catchEvent.OnEventRaised += Finish;
            failEvent.OnEventRaised += Restart;
            ShowStep(0);
        }

        private void OnDestroy() => Unsubscribe();

        private void Unsubscribe()
        {
            castEvent.OnEventRaised -= ShowBite;
            hookEvent.OnEventRaised -= ShowReel;
            reelResultEvent.OnEventRaised -= ShowYank;
            catchEvent.OnEventRaised -= Finish;
            failEvent.OnEventRaised -= Restart;
        }

        private void ShowStep(int step)
        {
            root.SetActive(true);
            stepText.SetText(config.tutorialSteps[step]);
        }

        private void ShowBite() => ShowStep(1);

        private void ShowReel() => ShowStep(2);

        private void ShowYank(bool success)
        {
            if (success) ShowStep(3);
        }

        private void Restart(FailReason reason) => ShowStep(0);

        private void Finish()
        {
            stage.Save.tutorialDone = true;
            stage.Save.Save();
            Unsubscribe();
            root.SetActive(false);
        }
    }
}
