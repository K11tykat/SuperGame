using UnityEngine;
using UnityEngine.SceneManagement;

namespace MyGame
{
    public class GameManager : MonoBehaviour
    {
        [Header("Ссылки UI")]
        [Tooltip("Панель окончания игры, которая открывается при смерти игрока.")]
        public GameObject gameOverUI;

        [Tooltip("Панель паузы, которая открывается по нажатию Esc.")]
        public GameObject pauseUI;
        
        [Header("Главное меню")]
        [Tooltip("Точное название сцены главного меню.")]
        public string mainMenuSceneName = "MainMenu";

        public static GameManager instance;

        private bool isPaused = false;
        private bool isGameOver = false;

        void Awake()
        {
            instance = this;
        }

        void Start()
        {
            Time.timeScale = 1f;
            isPaused = false;
            isGameOver = false;

            if (pauseUI != null)
            {
                pauseUI.SetActive(false);
            }
        }

        void Update()
        {
            if (isGameOver) return;

            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (isPaused)
                {
                    ResumeGame();
                }
                else
                {
                    PauseGame();
                }
            }
        }

        public void PauseGame()
        {
            if (isGameOver) return;

            isPaused = true;
            Time.timeScale = 0f;

            if (pauseUI != null)
            {
                pauseUI.SetActive(true);
            }

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        public void ResumeGame()
        {
            isPaused = false;
            Time.timeScale = 1f;

            if (pauseUI != null)
            {
                pauseUI.SetActive(false);
            }

            if (!isGameOver)
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
        }

        public void GameOver()
        {
            isGameOver = true;
            isPaused = false;

            if (pauseUI != null)
            {
                pauseUI.SetActive(false);
            }

            if (gameOverUI != null)
            {
                gameOverUI.SetActive(true);
            }

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            Time.timeScale = 0f;
        }

        public void RestartGame()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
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