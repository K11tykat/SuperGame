using UnityEngine;

namespace MyGame
{
    public class ItemPickup : MonoBehaviour
    {
        public enum PickupType { HealthPack, AmmoBox }
        
        [Header("Настройки пикапа")]
        [Tooltip("Выберите тип элемента, который представляет данный объект.")]
        public PickupType type; 

        [Tooltip("Количество здоровья или боеприпасов, которое будет восстановлено.")]
        public int amount = 20;

        [Header("Эффекты (необязательно)")]
        [Tooltip("Звук подбора предмета")]
        public AudioClip pickupSound; 

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                PickUp(other.gameObject);
            }
        }

        private void PickUp(GameObject player)
        {
            switch (type)
            {
               case PickupType.HealthPack:
                    PlayerHealth healthScript = player.GetComponent<PlayerHealth>();
                    
                    if (healthScript != null)
                    {
                        if (healthScript.Heal(amount))
                        {
                            Destroy(gameObject); 
                        }
                    }
                    break;

                case PickupType.AmmoBox:
                    WeaponController weaponScript = player.GetComponentInChildren<WeaponController>();
                    
                    if (weaponScript != null)
                    {
                        weaponScript.AddAmmo(amount);
                        Destroy(gameObject); 
                    }
                    break;
            }
        }
    }
}