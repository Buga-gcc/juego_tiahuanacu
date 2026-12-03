using System.Collections;
using UnityEngine;

namespace CoinAdventure3D
{
    /// <summary>
    /// Enemigo que patrulla de un lado a otro del escenario y daña al jugador al tocarlo.
    /// Si el jugador le cae encima desde arriba, el enemigo muere y el jugador rebota.
    /// Algunos enemigos (con pinchos) no se pueden pisar y siempre hacen daño.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class Enemy : MonoBehaviour
    {
        [Header("Patrulla")]
        [Tooltip("Velocidad de desplazamiento del enemigo.")]
        [SerializeField] private float moveSpeed = 2f;

        [Tooltip("Distancia máxima de patrulla a cada lado del punto inicial.")]
        [SerializeField] private float patrolDistance = 4f;

        [Tooltip("Dirección inicial: 1 hacia la derecha, -1 hacia la izquierda.")]
        [SerializeField] private int initialDirection = 1;
        [Header("Limites personalizados de patrulla")]
        [SerializeField] private bool useCustomPatrolLimits = false;

        [SerializeField] private float minPatrolX = -12f;

        [SerializeField] private float maxPatrolX = 12f;

        [Header("Combate")]
        [Tooltip("Vidas que resta al tocar al jugador.")]
        [SerializeField] private int damageAmount = 1;

        [Tooltip("Si está activo, el jugador puede derrotarlo cayendo encima.")]
        [SerializeField] private bool canBeStomped = true;

        [Tooltip("Impulso vertical que recibe el jugador al pisar al enemigo.")]
        [SerializeField] private float stompBounceForce = 9f;

        [Header("Recompensa")]
        [Tooltip("Prefab de la chakana que suelta el enemigo al morir.")]
        [SerializeField] private GameObject chakanaRewardPrefab;

        [Tooltip("Altura a la que aparece la recompensa.")]
        [SerializeField] private float rewardHeight = 1.2f;
        private Vector3 startPosition;
        private int direction;
        private bool isDead;
        private Collider trigger;

        public bool IsDead => isDead;
        public bool CanBeStomped => canBeStomped;
        public int RewardCoinValue
        {
            get
            {
                if (!canBeStomped || chakanaRewardPrefab == null)
                    return 0;

                Coin rewardCoin = chakanaRewardPrefab.GetComponent<Coin>();

                return rewardCoin != null
                    ? Mathf.Max(0, rewardCoin.CoinValue)
                    : 0;
            }
        }

        private void Awake()
        {
            startPosition = transform.position;
            direction = initialDirection >= 0 ? 1 : -1;

            trigger = GetComponent<Collider>();
            if (trigger != null)
            {
                trigger.isTrigger = true;
            }
        }

        private void Update()
        {
            if (isDead) return;

            Patrol();
        }

        /// <summary>
        /// Recorre el escenario de izquierda a derecha, girando en los bordes y en las paredes.
        /// </summary>

        private void Patrol()
        {
            float minX = useCustomPatrolLimits
                ? minPatrolX
                : startPosition.x - patrolDistance;

            float maxX = useCustomPatrolLimits
                ? maxPatrolX
                : startPosition.x + patrolDistance;

            if (direction > 0 && transform.position.x >= maxX)
            {
                direction = -1;
            }
            else if (direction < 0 && transform.position.x <= minX)
            {
                direction = 1;
            }

            // Comprobar que hay suelo delante.
            Vector3 groundProbe = transform.position
                + Vector3.right * (direction * 0.7f)
                + Vector3.up * 0.4f;

            bool hasGroundAhead = Physics.Raycast(
                groundProbe, Vector3.down, 1.0f,
                ~0, QueryTriggerInteraction.Ignore);

            if (!hasGroundAhead)
            {
                direction *= -1;
                return;
            }

            // Comprobar paredes delante.
            Vector3 wallProbe = transform.position
                + Vector3.up * 0.4f;

            if (Physics.Raycast(
                wallProbe, Vector3.right * direction,
                0.6f, ~0, QueryTriggerInteraction.Ignore))
            {
                direction *= -1;
                return;
            }

            transform.position += Vector3.right
                * (direction * moveSpeed * Time.deltaTime);

            transform.rotation = Quaternion.Euler(
                0f, direction > 0 ? 0f : 180f, 0f);
        }


        /// <summary>
        /// Configura el enemigo desde el generador de escena.
        /// </summary>
        public void Configure(float speed, float distance, int startDirection, bool stompable)
        {
            moveSpeed = speed;
            patrolDistance = distance;
            initialDirection = startDirection;
            canBeStomped = stompable;
        }

        private void OnTriggerEnter(Collider other)
        {
            TryHitPlayer(other);
        }

        private void OnTriggerStay(Collider other)
        {
            TryHitPlayer(other);
        }

        private void TryHitPlayer(Collider other)
        {
            if (isDead) return;

            PlayerHealth playerHealth = other.GetComponentInParent<PlayerHealth>();
            if (playerHealth == null) return;

            PlayerMovement playerMovement = other.GetComponentInParent<PlayerMovement>();

            // Pisar solo cuenta si los pies del jugador están por encima y va cayendo
            bool isAboveEnemy = other.bounds.min.y >= transform.position.y + 0.4f;
            bool isFalling = playerMovement == null || playerMovement.VerticalVelocity <= 0.5f;

            if (canBeStomped && isAboveEnemy && isFalling)
            {
                if (playerMovement != null)
                {
                    playerMovement.Bounce(stompBounceForce);
                }

                Die();
            }
            else
            {
                playerHealth.TakeDamage(damageAmount);
            }
        }

        /// <summary>
        /// Derrota al enemigo con una animación de aplastado.
        /// </summary>
        public void Die()
        {
            if (isDead) return;
            isDead = true;

            GameAudioManager.Play(GameAudioManager.Cue.EnemyDefeated);

            if (trigger != null)
            {
                trigger.enabled = false;
            }

            // Generar chakana como recompensa
            if (canBeStomped && chakanaRewardPrefab != null)
            {
                Vector3 rewardPosition =
                    transform.position + Vector3.up * rewardHeight;

                Instantiate(
                    chakanaRewardPrefab,
                    rewardPosition,
                    Quaternion.identity
                );
            }

            StartCoroutine(SquashRoutine());
        }

        private IEnumerator SquashRoutine()
        {
            Vector3 initialScale = transform.localScale;
            const float duration = 0.18f;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float remaining = Mathf.Clamp01(1f - elapsed / duration);
                transform.localScale = new Vector3(
                    initialScale.x,
                    Mathf.Max(0.05f, initialScale.y * remaining),
                    initialScale.z);
                yield return null;
            }

            Destroy(gameObject);
        }
    }
}
