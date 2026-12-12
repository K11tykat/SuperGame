using UnityEngine;
using UnityEngine.UI;

namespace MyGame
{
    public class PlayerHealth : MonoBehaviour
    {
        [Header("Настройки хп")]
        [Tooltip("Максимум очков здоровья.")]
        public float maxHealth = 100f;
        
        [Tooltip("Текущие очки здоровья (Только для чтения).")]
        public float currentHealth;

        [Header("Ссылки UI")]
        [Tooltip("Сюда надо ползунок красной шкалы здоровья.")]
        public Slider healthSlider;

        void Start()
        {
            currentHealth = maxHealth;
            UpdateUI();
        }

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.H))
            {
                TakeDamage(10);
            }
        }
        
        public void TakeDamage(float damageAmount)
        {
            currentHealth -= damageAmount;
            
            if (currentHealth <= 0)
            {
                currentHealth = 0;
                Die();
            }

            UpdateUI();
        }

        void UpdateUI()
        {
            if (healthSlider != null)
            {
                healthSlider.value = currentHealth;
            }
        }

        void Die()
        {
            
            if (GameManager.instance != null)
            {
                GameManager.instance.GameOver();
            }
        }
        public bool Heal(float amount)
        {
            if (currentHealth >= maxHealth)
            {
                return false; 
            }
            
            currentHealth += amount;
            
            if (currentHealth > maxHealth)
            {
                currentHealth = maxHealth;
            }

            UpdateUI();
            
            return true;
        }
    }
}