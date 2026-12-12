using UnityEngine;
using UnityEngine.SceneManagement;

namespace MyGame
{
    public class LevelExitPlatform : MonoBehaviour
    {
        [Header("UI и сцены")]
        [Tooltip("Панель с выбором: перейти на следующий уровень или начать сначала.")]
        public GameObject levelCompleteUI;

        [Tooltip("Точное название следующей сцены.")]
        public string nextSceneName;

        [Tooltip("Если включено, откроет следующую сцену по buildIndex + 1, когда nextSceneName пустое.")]
        public bool useNextBuildIndex = true;
        
        [Header("Главное меню")]
        [Tooltip("Точное название сцены главного меню.")]
        public string mainMenuSceneName = "MainMenu";

        [Header("Проверка игрока")]
        [Tooltip("Тег объекта игрока.")]
        public string playerTag = "Player";

        private bool triggered = false;

        private void Start()
        {
            if (levelCompleteUI != null)
            {
                levelCompleteUI.SetActive(false);
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (triggered) return;
            if (!other.CompareTag(playerTag)) return;
            
            if (LevelKillsCounter.Instance != null && !LevelKillsCounter.Instance.AllEnemiesDefeated)
            {
                Debug.Log($"Сначала убейте всех врагов! Осталось: {LevelKillsCounter.Instance.RemainingEnemies}");
                return;
            }

            triggered = true;
            ShowLevelCompleteMenu();
        }

        private void ShowLevelCompleteMenu()
        {
            if (levelCompleteUI != null)
            {
                levelCompleteUI.SetActive(true);
            }

            Time.timeScale = 0f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        public void LoadNextLevel()
        {
            Time.timeScale = 1f;

            if (!string.IsNullOrWhiteSpace(nextSceneName))
            {
                SceneManager.LoadScene(nextSceneName);
                return;
            }

            if (useNextBuildIndex)
            {
                int nextIndex = SceneManager.GetActiveScene().buildIndex + 1;
                if (nextIndex < SceneManager.sceneCountInBuildSettings)
                {
                    SceneManager.LoadScene(nextIndex);
                }
                else
                {
                    Debug.LogWarning("Следующая сцена не найдена в Build Settings — перезапуск текущей.");
                    SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
                }
            }
        }

        public void RestartLevel()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
        
        public void ReturnToMainMenu()
        {
            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            if (!string.IsNullOrWhiteSpace(mainMenuSceneName))
            {
                SceneManager.LoadScene(mainMenuSceneName);
            }
            else
            {
                SceneManager.LoadScene(0);
            }
        }
    }
}