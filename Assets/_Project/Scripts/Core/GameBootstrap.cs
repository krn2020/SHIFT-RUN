using UnityEngine;
using UnityEngine.SceneManagement;

namespace ShiftRun.Core
{
    /// <summary>Entry scene behaviour: forwards the player to the main menu.</summary>
    public sealed class GameBootstrap : MonoBehaviour
    {
        [SerializeField] private string mainMenuSceneName = "MainMenu";

        private void Start()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(mainMenuSceneName);
        }
    }
}
