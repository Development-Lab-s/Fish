using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

namespace Works.RYU.Script.UI
{
    public class TutorialPlayer : MonoBehaviour
    {
        [SerializeField] private Button openButton;
        [SerializeField] private Button skipButton;
        [SerializeField] private GameObject screen;
        [SerializeField] private VideoPlayer player;

        private void Awake() => screen.SetActive(false);

        private void OnEnable()
        {
            openButton.onClick.AddListener(Open);
            skipButton.onClick.AddListener(Close);
            player.loopPointReached += OnFinished;
        }

        private void OnDisable()
        {
            openButton.onClick.RemoveListener(Open);
            skipButton.onClick.RemoveListener(Close);
            player.loopPointReached -= OnFinished;
        }

        private void Open()
        {
            screen.SetActive(true);
            player.Play();
        }

        private void Close()
        {
            player.Stop();
            screen.SetActive(false);
        }

        private void OnFinished(VideoPlayer _) => Close();
    }
}
