using System.Collections;
using UnityEngine;

namespace MyGame
{
    public class ExplosiveBarrel : MonoBehaviour
    {
        [Header("Параметры бочки и взрыва")]
        [Tooltip("Запас прочности бочки до взрыва.")]
        public float health = 30f;

        [Tooltip("Радиус поражения и взрывной волны.")]
        public float explosionRadius = 6f;

        [Tooltip("Максимальный урон в центре взрыва.")]
        public float explosionDamage = 50f;

        [Tooltip("Сила отбрасывания для Rigidbody.")]
        public float explosionForce = 700f;

        [Tooltip("Вертикальное смещение точки взрыва относительно центра бочки.")]
        public float upwardModifier = 0.5f;

        [Tooltip("Задержка перед взрывом в секундах (0 — взрыв мгновенный).")]
        public float explosionDelay = 0f;

        [Tooltip("Задержка при цепном подрыве соседних бочек.")]
        public float chainDelay = 0.08f;

        [Header("Эффект и слои")]
        [Tooltip("Префаб эффекта взрыва.")]
        public GameObject explosionEffectPrefab;

        [Tooltip("Какие слои затрагивает взрыв.")]
        public LayerMask affectedLayers = ~0;

        private bool hasExploded;
        private bool isScheduled;

        public void TakeDamage(float amount)
        {
            if (hasExploded || amount <= 0f)
            {
                return;
            }

            health -= amount;
            if (health <= 0f)
            {
                TriggerExplosion(explosionDelay);
            }
        }

        public void TriggerExplosion(float delay = 0f)
        {
            if (hasExploded)
            {
                return;
            }

            if (delay > 0f)
            {
                if (!isScheduled)
                {
                    isScheduled = true;
                    StartCoroutine(ExplodeAfterDelay(delay));
                }
                return;
            }

            Explode();
        }

        private IEnumerator ExplodeAfterDelay(float delay)
        {
            yield return new WaitForSeconds(delay);
            Explode();
        }

        private void Explode()
        {
            if (hasExploded)
            {
                return;
            }

            hasExploded = true;
            Vector3 origin = transform.position + Vector3.up * 0.5f;

            if (explosionEffectPrefab != null)
            {
                Instantiate(explosionEffectPrefab, origin, Quaternion.identity);
            }

            Collider[] hits = Physics.OverlapSphere(origin, explosionRadius, affectedLayers, QueryTriggerInteraction.Ignore);

            foreach (Collider hit in hits)
            {
                if (hit.gameObject == gameObject)
                {
                    continue;
                }

                float distance = Vector3.Distance(origin, hit.ClosestPoint(origin));
                float falloff = Mathf.Clamp01(1f - (distance / explosionRadius));
                float finalDamage = explosionDamage * falloff;

                SimpleEnemy enemy = hit.GetComponentInParent<SimpleEnemy>();
                if (enemy != null)
                {
                    enemy.TakeDamage(finalDamage);
                }

                ExplosiveBarrel otherBarrel = hit.GetComponentInParent<ExplosiveBarrel>();
                if (otherBarrel != null && !otherBarrel.hasExploded)
                {
                    otherBarrel.TriggerExplosion(chainDelay);
                }

                Rigidbody rb = hit.attachedRigidbody;
                if (rb != null && !rb.isKinematic)
                {
                    rb.AddExplosionForce(explosionForce, origin, explosionRadius, upwardModifier, ForceMode.Impulse);
                }
            }

            Destroy(gameObject);
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(1f, 0.35f, 0.1f, 0.35f);
            Gizmos.DrawWireSphere(transform.position + Vector3.up * 0.5f, explosionRadius);
        }
    }
}