using UnityEngine;
using UnityEngine.SceneManagement;

namespace MyGame
{
    public class MainMenu : MonoBehaviour
    {
        [Header("Панели меню")]
        [Tooltip("Основная панель главного меню (с кнопками Играть, Выбор уровня, Выход).")]
        public GameObject mainMenuPanel;

        [Tooltip("Панель выбора уровней.")]
        public GameObject levelSelectPanel;
        
        [Tooltip("Панель настроек.")]
        public GameObject settingsPanel;

        [Header("Сцена игры")]
        [Tooltip("Точное название сцены первого уровня.")]
        public string firstLevelSceneName = "";

        [Tooltip("Использовать следующий по порядку индекс сцены.")]
        public bool useNextSceneIndex = true;

        private void Start()
        {
            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            OpenMainMenu();
        }

        public void PlayGame()
        {
            Time.timeScale = 1f;

            if (!string.IsNullOrWhiteSpace(firstLevelSceneName))
            {
                SceneManager.LoadScene(firstLevelSceneName);
                return;
            }

            if (useNextSceneIndex)
            {
                int nextIndex = SceneManager.GetActiveScene().buildIndex + 1;
                if (nextIndex < SceneManager.sceneCountInBuildSettings)
                {
                    SceneManager.LoadScene(nextIndex);
                }
                else
                {
                    Debug.LogWarning("Не добавлена сцена уровня после главного меню в Build Settings!");
                }
            }
        }

        public void OpenLevelSelect()
        {
            if (mainMenuPanel != null)
            {
                mainMenuPanel.SetActive(false);
            }

            if (levelSelectPanel != null)
            {
                levelSelectPanel.SetActive(true);
            }
        }
        
        public void OpenSettings()
        {
            if (mainMenuPanel != null)
            {
                mainMenuPanel.SetActive(false);
            }

            if (levelSelectPanel != null)
            {
                levelSelectPanel.SetActive(false);
            }

            if (settingsPanel != null)
            {
                settingsPanel.SetActive(true);
            }
        }

        public void OpenMainMenu()
        {
            if (levelSelectPanel != null)
            {
                levelSelectPanel.SetActive(false);
            }

            if (settingsPanel != null)
            {
                settingsPanel.SetActive(false);
            }

            if (mainMenuPanel != null)
            {
                mainMenuPanel.SetActive(true);
            }
        }

        public void LoadLevelByName(string sceneName)
        {
            if (string.IsNullOrWhiteSpace(sceneName))
            {
                Debug.LogWarning("Не указано имя сцены для загрузки!");
                return;
            }

            Time.timeScale = 1f;
            SceneManager.LoadScene(sceneName);
        }

        public void QuitGame()
        {
            Debug.Log("Выход из игры");
            Application.Quit();
        }
    }
}