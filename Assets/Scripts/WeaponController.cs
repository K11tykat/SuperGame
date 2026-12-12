using UnityEngine;
using TMPro;

namespace MyGame
{
    public class WeaponController : MonoBehaviour
    {
        [Header("Характеристики оружия")]
        [Tooltip("Величина урона, наносимого за один выстрел.")]
        public float damage = 10f;

        [Tooltip("Максимальная дальность стрельбы.")]
        public float range = 100f;

        [Tooltip("Выстрелы в секунду.")]
        public float fireRate = 10f;

        [Header("Система патронов")]
        [Tooltip("Ёмкость одного магазина.")]
        public int maxAmmo = 30;

        [Tooltip("Общий запас боеприпасов (в рюкзаке).")]
        public int totalAmmo = 90;

        [Tooltip("Текущее количество патронов в магазине (Только для чтения)")]
        [SerializeField] private int currentAmmo;

        [Tooltip("Время перезарядки в секундах.")]
        public float reloadTime = 1.5f;

        private bool isReloading = false;

        [Header("Ссылки")]
        [Tooltip("Ссылка на камеру от первого лица.")]
        public Camera fpsCamera;

        [Tooltip("Ссылка на UI-компонент TextMeshPro для отображения количества патронов.")]
        public TextMeshProUGUI ammoText;

        private float nextTimeToFire = 0f;

        void Start()
        {
            currentAmmo = maxAmmo;
            UpdateAmmoUI();
        }

        void OnEnable()
        {
            isReloading = false;
        }

        void Update()
        {
            if (isReloading) return;

            if ((currentAmmo < maxAmmo && totalAmmo > 0) && (Input.GetKeyDown(KeyCode.R) || currentAmmo <= 0))
            {
                StartCoroutine(Reload());
                return;
            }

            if (Input.GetButton("Fire1") && Time.time >= nextTimeToFire)
            {
                if (currentAmmo > 0)
                {
                    nextTimeToFire = Time.time + (1f / fireRate);
                    Shoot();
                }
                else
                {
                    Debug.Log("Патроны кончились!");
                }
            }
        }

        System.Collections.IEnumerator Reload()
        {
            isReloading = true;
            Debug.Log("Перезаряжаемся...");

            if (ammoText != null) ammoText.text = "Reloading...";

            yield return new WaitForSeconds(reloadTime);

            int ammoNeeded = maxAmmo - currentAmmo;

            if (totalAmmo >= ammoNeeded)
            {
                totalAmmo -= ammoNeeded;
                currentAmmo += ammoNeeded;
            }
            else
            {
                currentAmmo += totalAmmo;
                totalAmmo = 0;
            }

            isReloading = false;
            UpdateAmmoUI();
        }

        void Shoot()
        {
            currentAmmo--;
            UpdateAmmoUI();

            if (fpsCamera == null) return;

            RaycastHit hit;
            if (Physics.Raycast(fpsCamera.transform.position, fpsCamera.transform.forward, out hit, range))
            {
                Debug.Log("Попадание: " + hit.transform.name);

                SimpleEnemy enemy = hit.transform.GetComponentInParent<SimpleEnemy>();
                if (enemy != null)
                {
                    enemy.TakeDamage(damage);
                }

                ExplosiveBarrel barrel = hit.transform.GetComponentInParent<ExplosiveBarrel>();
                if (barrel != null)
                {
                    barrel.TakeDamage(damage);
                }
            }
        }

        void UpdateAmmoUI()
        {
            if (ammoText != null)
            {
                ammoText.text = currentAmmo + " / " + totalAmmo;
            }
        }

        public void AddAmmo(int amount)
        {
            totalAmmo += amount;
            UpdateAmmoUI();
        }
    }
}