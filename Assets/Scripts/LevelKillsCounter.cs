using TMPro;
using UnityEngine;

namespace MyGame
{
    public class LevelKillsCounter : MonoBehaviour
    {
        public static LevelKillsCounter Instance { get; private set; }

        [Header("UI")]
        [Tooltip("Текстовое поле для отображения формата 'убито/всего', например 1/10.")]
        public TextMeshProUGUI counterText;

        [Tooltip("Префикс перед числами, если нужен (например 'Kills: '). Можно оставить пустым.")]
        public string prefix = "";

        private int totalEnemies;
        private int killedEnemies;

        public bool AllEnemiesDefeated => totalEnemies > 0 && killedEnemies >= totalEnemies;
        public int RemainingEnemies => Mathf.Max(0, totalEnemies - killedEnemies);

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        private void Start()
        {
            SimpleEnemy[] enemies = FindObjectsByType<SimpleEnemy>(FindObjectsSortMode.None);
            totalEnemies = enemies.Length;
            killedEnemies = 0;

            UpdateUI();
        }

        public void RegisterEnemyKill()
        {
            killedEnemies++;
            if (killedEnemies > totalEnemies)
            {
                killedEnemies = totalEnemies;
            }

            UpdateUI();
        }

        public void AddEnemiesToTotal(int count = 1)
        {
            if (count <= 0) return;
            totalEnemies += count;
            UpdateUI();
        }

        private void UpdateUI()
        {
            if (counterText != null)
            {
                counterText.text = $"{prefix}{killedEnemies}/{totalEnemies}";
            }
        }
    }
}