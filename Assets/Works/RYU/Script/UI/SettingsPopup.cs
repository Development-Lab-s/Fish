using UnityEngine;
using UnityEngine.UI;
using Works.BK._00_Script.SO;
using Works.RYU.Script.Stage;

namespace Works.RYU.Script.UI
{
    public class SettingsPopup : MonoBehaviour
    {
        [SerializeField] private StageApplier stage;
        [SerializeField] private GameObject root;
        [SerializeField] private Button openButton;
        [SerializeField] private Button closeButton;
        [SerializeField] private Toggle vibrationToggle;
        [SerializeField] private Slider volumeSlider;
        [SerializeField] private Toggle muteToggle;
        [SerializeField] private Image muteIcon;
        [SerializeField] private Sprite soundOnIcon;
        [SerializeField] private Sprite soundOffIcon;
        [SerializeField] private Toggle debugToggle;
        [SerializeField] private GameObject debugGroup;
        [SerializeField] private Behaviour keyGuide;

        private PlayerSaveSO Save => stage.Save;

        private void Start()
        {
            vibrationToggle.SetIsOnWithoutNotify(Save.vibrationOn);
            volumeSlider.SetValueWithoutNotify(Save.soundVolume);
            muteToggle.SetIsOnWithoutNotify(Save.soundMuted);
            debugToggle.SetIsOnWithoutNotify(Save.showDebug);
            Apply();

            openButton.onClick.AddListener(() => root.SetActive(true));
            closeButton.onClick.AddListener(() => root.SetActive(false));
            vibrationToggle.onValueChanged.AddListener(on => { Save.vibrationOn = on; Changed(); });
            volumeSlider.onValueChanged.AddListener(value => { Save.soundVolume = value; Changed(); });
            muteToggle.onValueChanged.AddListener(on => { Save.soundMuted = on; Changed(); });
            debugToggle.onValueChanged.AddListener(on => { Save.showDebug = on; Changed(); });
            root.SetActive(false);
        }

        private void Changed()
        {
            Apply();
            Save.Save();
        }

        private void Apply()
        {
            Vibration.Enabled = Save.vibrationOn;
            AudioListener.volume = Save.soundMuted ? 0f : Save.soundVolume;
            muteIcon.sprite = Save.soundMuted ? soundOffIcon : soundOnIcon;
            debugGroup.SetActive(Save.showDebug);
            keyGuide.enabled = Save.showDebug;
        }
    }
}
