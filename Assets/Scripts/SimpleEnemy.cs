using UnityEngine;
using UnityEngine.AI;

namespace MyGame
{
    [RequireComponent(typeof(NavMeshAgent))]
    public class SimpleEnemy : MonoBehaviour
    {
        [Header("Характеристики врага")]
        [Tooltip("Объём урона, наносимого игроку за одну атаку.")]
        public float damage = 10f;

        [Tooltip("Минимальное расстояние, необходимое для атаки игрока.")]
        public float attackRange = 1.5f;

        [Tooltip("Текущие очки здоровья противника.")]
        public float enemyHealth = 30f;

        [Tooltip("Время в секундах между атаками.")]
        public float attackCooldown = 1f;

        [Tooltip("Задержка в секундах перед уничтожением объекта после начала анимации смерти.")]
        public float destroyDelay = 2f;

        [Header("Настройки зрения")]
        [Tooltip("Максимальная дистанция, на которой враг замечает игрока.")]
        public float viewRadius = 15f;

        [Tooltip("Угол обзора в градусах (120 = по 60 градусов влево и вправо от взгляда).")]
        [Range(0f, 360f)]
        public float viewAngle = 120f;

        [Tooltip("Высота глаз врага и точки цели для проверки прямой видимости.")]
        public float eyeHeight = 1.5f;

        [Tooltip("Слои препятствий (стены, укрытия), которые перекрывают обзор.")]
        public LayerMask obstacleMask;

        [Tooltip("Сколько секунд враг продолжает преследовать игрока после потери из виду.")]
        public float loseTargetDelay = 3f;

        [Header("Ссылки")]
        [Tooltip("Цель, которую нужно преследовать (обычно — игрок). Если оставить поле пустым, система автоматически найдет объект с тегом 'Player'")]
        public Transform player;

        [Header("Параметры анимации")]
        public string moveBoolName = "isMoving";
        public string attackTriggerName = "Attack";
        public string dieTriggerName = "Die";

        private NavMeshAgent agent;
        private Animator animator;
        private PlayerHealth cachedPlayerHealth;
        private float nextAttackTime = 0f;
        private float lastTimeSawPlayer = -999f;
        private bool isDead = false;

        void Start()
        {
            agent = GetComponent<NavMeshAgent>();
            animator = GetComponentInChildren<Animator>();

            if (animator == null)
            {
                Debug.LogWarning("SimpleEnemy: Компонент Animator не найден среди дочерних объектов! Убедитесь, что модель зомби, содержащая Animator, является дочерним объектом для этого объекта.");
            }

            if (player == null)
            {
                GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
                if (playerObj != null)
                {
                    player = playerObj.transform;
                }
                else
                {
                    Debug.LogWarning("SimpleEnemy: Игрок не найден! Убедитесь, что объект игрока имеет тег 'Player'.");
                }
            }

            if (player != null)
            {
                cachedPlayerHealth = player.GetComponent<PlayerHealth>();
            }
        }

        void Update()
        {
            if (isDead || player == null) return;

            if (CanSeePlayer())
            {
                lastTimeSawPlayer = Time.time;
            }

            bool isChasing = (Time.time - lastTimeSawPlayer) <= loseTargetDelay;

            if (isChasing)
            {
                if (agent != null && agent.enabled && agent.isOnNavMesh)
                {
                    agent.isStopped = false;
                    agent.SetDestination(player.position);
                }

                float distance = Vector3.Distance(transform.position, player.position);

                if (distance <= attackRange && Time.time >= nextAttackTime)
                {
                    AttackPlayer();
                    nextAttackTime = Time.time + attackCooldown;
                }
            }
            else
            {
                if (agent != null && agent.enabled && agent.isOnNavMesh)
                {
                    agent.isStopped = true;
                    agent.ResetPath();
                }
            }

            bool isMoving = agent != null && agent.enabled && agent.isOnNavMesh && !agent.isStopped && agent.velocity.magnitude > 0.1f;
            if (animator != null && !string.IsNullOrEmpty(moveBoolName))
            {
                animator.SetBool(moveBoolName, isMoving);
            }
        }

        bool CanSeePlayer()
        {
            Vector3 eyePosition = transform.position + Vector3.up * eyeHeight;
            Vector3 targetPosition = player.position + Vector3.up * eyeHeight;
            Vector3 directionToTarget = targetPosition - eyePosition;
            float distanceToTarget = directionToTarget.magnitude;

            if (distanceToTarget > viewRadius) return false;

            Vector3 flatDirection = new Vector3(directionToTarget.x, 0f, directionToTarget.z).normalized;
            if (flatDirection.sqrMagnitude > 0.0001f && Vector3.Angle(transform.forward, flatDirection) > viewAngle * 0.5f)
            {
                return false;
            }

            if (distanceToTarget > 0.0001f && Physics.Raycast(eyePosition, directionToTarget / distanceToTarget, distanceToTarget, obstacleMask))
            {
                return false;
            }

            return true;
        }

        void AttackPlayer()
        {
            if (isDead) return;

            if (animator != null && !string.IsNullOrEmpty(attackTriggerName))
            {
                animator.SetTrigger(attackTriggerName);
            }

            if (cachedPlayerHealth == null && player != null)
            {
                cachedPlayerHealth = player.GetComponent<PlayerHealth>();
            }

            if (cachedPlayerHealth != null)
            {
                cachedPlayerHealth.TakeDamage(damage);
            }
        }

        public void TakeDamage(float amount)
        {
            if (isDead) return;
            
            lastTimeSawPlayer = Time.time;

            enemyHealth -= amount;

            if (enemyHealth <= 0f)
            {
                enemyHealth = 0f;
                Die();
            }
        }

        void Die()
        {
            if (isDead) return;
            isDead = true;
            
            LevelKillsCounter.Instance?.RegisterEnemyKill();

            if (agent != null)
            {
                if (agent.enabled && agent.isOnNavMesh)
                {
                    agent.isStopped = true;
                    agent.ResetPath();
                }
                agent.enabled = false;
            }

            Collider col = GetComponent<Collider>();
            if (col != null)
            {
                col.enabled = false;
            }

            if (animator != null)
            {
                if (!string.IsNullOrEmpty(moveBoolName))
                {
                    animator.SetBool(moveBoolName, false);
                }
                if (!string.IsNullOrEmpty(dieTriggerName))
                {
                    animator.SetTrigger(dieTriggerName);
                }
            }

            Destroy(gameObject, destroyDelay);
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, viewRadius);

            Vector3 leftBoundary = Quaternion.Euler(0f, -viewAngle * 0.5f, 0f) * transform.forward * viewRadius;
            Vector3 rightBoundary = Quaternion.Euler(0f, viewAngle * 0.5f, 0f) * transform.forward * viewRadius;

            Gizmos.color = Color.red;
            Gizmos.DrawLine(transform.position, transform.position + leftBoundary);
            Gizmos.DrawLine(transform.position, transform.position + rightBoundary);
        }
    }
}