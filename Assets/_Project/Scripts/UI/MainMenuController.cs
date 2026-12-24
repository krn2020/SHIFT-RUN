using ShiftRun.Core;
using ShiftRun.Save;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace ShiftRun.UI
{
    /// <summary>Main menu: shows local best records, starts the Prototype Run and opens settings.</summary>
    [DisallowMultipleComponent]
    public sealed class MainMenuController : MonoBehaviour
    {
        [SerializeField] private string gameplaySceneName = "NeonDistrict_Prototype";
        [SerializeField] private Button startButton;
        [SerializeField] private Button settingsButton;
        [SerializeField] private SettingsPanel settingsPanel;
        [SerializeField] private TextMeshProUGUI bestScoreText;
        [SerializeField] private TextMeshProUGUI bestDistanceText;

        private void Start()
        {
            Time.timeScale = 1f;
            RefreshBest();
            if (startButton != null)
            {
                startButton.onClick.AddListener(HandleStart);
            }

            if (settingsButton != null)
            {
                settingsButton.onClick.AddListener(HandleSettings);
            }
        }

        private void OnDestroy()
        {
            if (startButton != null)
            {
                startButton.onClick.RemoveListener(HandleStart);
            }

            if (settingsButton != null)
            {
                settingsButton.onClick.RemoveListener(HandleSettings);
            }
        }

        private void RefreshBest()
        {
            ISaveService save = GameServices.Instance != null ? GameServices.Instance.Save : null;
            int bestScore = save != null ? save.GetInt(SaveKeys.BestScore, 0) : 0;
            float bestDistance = save != null ? save.GetFloat(SaveKeys.BestDistance, 0f) : 0f;

            if (bestScoreText != null)
            {
                bestScoreText.text = bestScore.ToString();
            }

            if (bestDistanceText != null)
            {
                bestDistanceText.text = Mathf.FloorToInt(bestDistance) + " М";
            }
        }

        private void HandleStart()
        {
            PlayClick();
            Time.timeScale = 1f;
            SceneManager.LoadScene(gameplaySceneName);
        }

        private void HandleSettings()
        {
            PlayClick();
            if (settingsPanel != null)
            {
                settingsPanel.Open();
            }
        }

        private static void PlayClick()
        {
            if (GameServices.Instance != null)
            {
                GameServices.Instance.Audio.PlaySfx(SfxId.UiClick);
            }
        }
    }
}
