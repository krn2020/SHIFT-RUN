using ShiftRun.Core;
using ShiftRun.Scoring;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ShiftRun.UI
{
    /// <summary>
    /// End-of-run overlay. Fills score, distance, shards, best values and the NEW BEST marker
    /// from <see cref="ScoreManager.RunFinalized"/>.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class ResultsPanel : MonoBehaviour
    {
        [SerializeField] private GameObject panelRoot;
        [SerializeField] private ScoreManager scoreManager;
        [SerializeField] private GameFlow gameFlow;
        [SerializeField] private TextMeshProUGUI titleText;
        [SerializeField] private TextMeshProUGUI scoreText;
        [SerializeField] private TextMeshProUGUI distanceText;
        [SerializeField] private TextMeshProUGUI shardsText;
        [SerializeField] private TextMeshProUGUI bestScoreText;
        [SerializeField] private TextMeshProUGUI bestDistanceText;
        [SerializeField] private GameObject newBestBadge;
        [SerializeField] private Button retryButton;
        [SerializeField] private Button menuButton;

        private bool _wired;
        private bool _subscribed;

        public bool IsOpen => panelRoot != null && panelRoot.activeSelf;

        private void Awake()
        {
            Wire();
            if (panelRoot != null)
            {
                panelRoot.SetActive(false);
            }
        }

        private void OnEnable()
        {
            if (scoreManager != null)
            {
                scoreManager.RunFinalized += HandleRunFinalized;
                _subscribed = true;
            }
        }

        private void OnDisable()
        {
            if (_subscribed && scoreManager != null)
            {
                scoreManager.RunFinalized -= HandleRunFinalized;
            }

            _subscribed = false;
        }

        private void OnDestroy()
        {
            if (!_wired)
            {
                return;
            }

            retryButton.onClick.RemoveListener(HandleRetry);
            menuButton.onClick.RemoveListener(HandleMenu);
        }

        private void Wire()
        {
            if (_wired || retryButton == null || menuButton == null)
            {
                return;
            }

            _wired = true;
            retryButton.onClick.AddListener(HandleRetry);
            menuButton.onClick.AddListener(HandleMenu);
        }

        private void HandleRunFinalized(RunResult result)
        {
            if (panelRoot == null)
            {
                return;
            }

            if (titleText != null)
            {
                switch (result.Reason)
                {
                    case RunEndReason.Completed:
                        titleText.text = "ЗАБЕГ ЗАВЕРШЁН";
                        break;
                    case RunEndReason.Fell:
                        titleText.text = "ПАДЕНИЕ";
                        break;
                    default:
                        titleText.text = "СТОЛКНОВЕНИЕ";
                        break;
                }
            }

            if (scoreText != null)
            {
                scoreText.SetText("{0}", result.Score);
            }

            if (distanceText != null)
            {
                distanceText.SetText("{0} М", Mathf.FloorToInt(result.Distance));
            }

            if (shardsText != null)
            {
                shardsText.SetText("{0}", result.Shards);
            }

            if (bestScoreText != null)
            {
                bestScoreText.SetText("{0}", result.BestScore);
            }

            if (bestDistanceText != null)
            {
                bestDistanceText.SetText("{0} М", Mathf.FloorToInt(result.BestDistance));
            }

            if (newBestBadge != null)
            {
                newBestBadge.SetActive(result.IsNewBestScore || result.IsNewBestDistance);
            }

            panelRoot.SetActive(true);
            PlaySfx(result.Reason == RunEndReason.Completed ? SfxId.Complete : SfxId.UiClick);
        }

        private void HandleRetry()
        {
            PlayClick();
            GameFlow flow = gameFlow != null ? gameFlow : GameFlow.Instance;
            if (flow != null)
            {
                flow.RestartRun();
            }
        }

        private void HandleMenu()
        {
            PlayClick();
            GameFlow flow = gameFlow != null ? gameFlow : GameFlow.Instance;
            if (flow != null)
            {
                flow.ReturnToMenu();
            }
        }

        private static void PlayClick()
        {
            PlaySfx(SfxId.UiClick);
        }

        private static void PlaySfx(SfxId id)
        {
            if (GameServices.Instance != null)
            {
                GameServices.Instance.Audio.PlaySfx(id);
            }
        }
    }
}
