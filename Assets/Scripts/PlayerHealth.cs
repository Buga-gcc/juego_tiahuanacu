using System.Collections;
using UnityEngine;

namespace CoinAdventure3D
{
    /* GUÍA PARA EXPONER
     * Responsabilidad: controla vidas, daño, caídas, respawn, invulnerabilidad y escudo.
     * Qué modificar: maxLives cambia las oportunidades; invulnerabilityDuration controla
     * cuánto tiempo no puede recibir otro golpe; fallThreshold define la altura de muerte;
     * respawnPosition cambia el punto seguro. TakeDamage es la entrada común de todo daño.
     */
    /// <summary>
    /// Gestiona las vidas del jugador, daño por obstáculos, caídas al vacío,
    /// reaparición (respawn), tiempo de invulnerabilidad y efectos visuales de impacto.
    /// </summary>
    [RequireComponent(typeof(PlayerMovement))]
    public class PlayerHealth : MonoBehaviour
    {
        [Header("Configuración de Vidas")]
        [Tooltip("Cantidad máxima de vidas al iniciar la partida.")]
        [SerializeField] private int maxLives = 3;

        [Tooltip("Vidas actuales del jugador.")]
        [SerializeField] private int currentLives = 3;

        [Header("Invulnerabilidad y Daño")]
        [Tooltip("Tiempo en segundos que el jugador permanece invulnerable tras recibir daño.")]
        [SerializeField] private float invulnerabilityDuration = 1.5f;

        [Tooltip("Color de parpadeo visual al recibir daño.")]
        [SerializeField] private Color damageFlashColor = new Color(1f, 0.2f, 0.2f, 1f);

        [Tooltip("Color del destello cuando el escudo ceremonial absorbe un golpe.")]
        [SerializeField] private Color shieldFlashColor = new Color(0.15f, 1f, 0.9f, 1f);

        [Header("Caída y Reaparición")]
        [Tooltip("Coordenada Y por debajo de la cual el jugador es considerado caído del escenario.")]
        [SerializeField] private float fallThreshold = -6.0f;

        [Tooltip("Usar la posición inicial del jugador como punto de reaparición.")]
        [SerializeField] private bool useStartPositionAsRespawn = true;

        [Tooltip("Posición a la que reaparece el jugador si no se usa la posición inicial.")]
        [SerializeField] private Vector3 respawnPosition = new Vector3(0f, 1f, 0f);

        // Componentes y estados internos
        private CharacterController characterController;
        private PlayerMovement playerMovement;
        private Renderer playerRenderer;
        private Material playerMaterial;
        private Color originalColor;
        private Coroutine invulnerabilityRoutine;
        private bool isInvulnerable;
        private bool isDead;

        public int CurrentLives => currentLives;
        public int MaxLives => maxLives;
        public bool IsDead => isDead;
        public bool IsInvulnerable => isInvulnerable;

        private void Awake()
        {
            characterController = GetComponent<CharacterController>();
            playerMovement = GetComponent<PlayerMovement>();
            playerRenderer = GetComponentInChildren<Renderer>();

            if (playerRenderer != null)
            {
                // Instanciar el material propio para modificar el color sin afectar a los assets
                playerMaterial = playerRenderer.material;
                originalColor = playerMaterial.color;
            }

            currentLives = Mathf.Max(1, maxLives);
        }

        private void Start()
        {
            // Registrar posición inicial como punto de reaparición si así se configuró
            if (useStartPositionAsRespawn)
            {
                respawnPosition = transform.position;
            }

            // Notificar al GameManager para inicializar la UI de vidas
            if (GameManager.Instance != null)
            {
                GameManager.Instance.UpdateLives(currentLives);
            }
        }

        private void Update()
        {
            // Detección de caída fuera del escenario
            if (!isDead && transform.position.y < fallThreshold)
            {
                HandleFall();
            }
        }

        /// <summary>
        /// Aplica daño al jugador, resta una vida y activa el período de invulnerabilidad.
        /// </summary>
        /// <param name="amount">Cantidad de vidas a restar (por defecto 1).</param>
        public void TakeDamage(int amount = 1)
        {
            if (isDead || isInvulnerable || amount <= 0) return;

            if (GameManager.Instance != null && GameManager.Instance.TryConsumeCeremonialShield())
            {
                invulnerabilityRoutine = StartCoroutine(ShieldAbsorbRoutine());
                return;
            }

            currentLives = Mathf.Max(0, currentLives - amount);
            Debug.Log($"[PlayerHealth] Daño recibido (-{amount}). Vidas restantes: {currentLives}/{maxLives}");

            if (currentLives > 0)
            {
                GameAudioManager.Play(GameAudioManager.Cue.Damage);
            }

            // Actualizar interfaz a través del GameManager
            if (GameManager.Instance != null)
            {
                GameManager.Instance.UpdateLives(currentLives);
            }

            // Comprobar si las vidas llegaron a cero
            if (currentLives <= 0)
            {
                Die();
                return;
            }

            // Reaparecer en la posición segura y activar efecto visual
            Respawn();
            invulnerabilityRoutine = StartCoroutine(InvulnerabilityRoutine());
        }

        /// <summary>
        /// Gestiona la caída al vacío. Si el jugador está invulnerable no pierde vida,
        /// pero aun así se le devuelve al punto de reaparición para evitar caídas infinitas.
        /// </summary>
        private void HandleFall()
        {
            if (isInvulnerable)
            {
                Respawn();
                return;
            }

            Debug.Log("[PlayerHealth] ¡El jugador cayó fuera del escenario!");
            TakeDamage(1);
        }

        /// <summary>
        /// Teletransporta al jugador de forma segura a la posición de reaparición.
        /// </summary>
        public void Respawn()
        {
            // Desactivar temporalmente el CharacterController para permitir el cambio de posición
            if (characterController != null)
            {
                characterController.enabled = false;
            }

            transform.position = respawnPosition;

            // Restablecer la inercia y gravedad del movimiento
            if (playerMovement != null)
            {
                playerMovement.ResetVelocity();
            }

            if (characterController != null)
            {
                characterController.enabled = true;
            }
        }

        /// <summary>
        /// Detecta el choque contra un obstáculo sólido. El CharacterController no genera
        /// eventos OnCollisionEnter, por eso el daño se resuelve aquí.
        /// </summary>
        private void OnControllerColliderHit(ControllerColliderHit hit)
        {
            if (hit.collider == null) return;

            Obstacle obstacle = hit.collider.GetComponentInParent<Obstacle>();
            if (obstacle != null)
            {
                obstacle.ApplyDamage(this);
            }
        }

        /// <summary>
        /// Rutina que genera el parpadeo visual del material durante el tiempo de invulnerabilidad.
        /// </summary>
        private IEnumerator InvulnerabilityRoutine()
        {
            isInvulnerable = true;
            float elapsed = 0f;
            const float blinkInterval = 0.15f;

            while (elapsed < invulnerabilityDuration)
            {
                if (playerMaterial != null)
                {
                    playerMaterial.color = damageFlashColor;
                }

                yield return new WaitForSeconds(blinkInterval);

                if (playerMaterial != null)
                {
                    playerMaterial.color = originalColor;
                }

                yield return new WaitForSeconds(blinkInterval);
                elapsed += blinkInterval * 2f;
            }

            // Restaurar color original y finalizar invulnerabilidad
            if (playerMaterial != null)
            {
                playerMaterial.color = originalColor;
            }

            isInvulnerable = false;
            invulnerabilityRoutine = null;
        }

        private IEnumerator ShieldAbsorbRoutine()
        {
            isInvulnerable = true;
            const float duration = 0.8f;
            const float pulse = 0.1f;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                if (playerMaterial != null) playerMaterial.color = shieldFlashColor;
                yield return new WaitForSeconds(pulse);
                if (playerMaterial != null) playerMaterial.color = originalColor;
                yield return new WaitForSeconds(pulse);
                elapsed += pulse * 2f;
            }

            if (playerMaterial != null) playerMaterial.color = originalColor;
            isInvulnerable = false;
            invulnerabilityRoutine = null;
        }

        /// <summary>
        /// Procesa la derrota del jugador y notifica al GameManager para mostrar Game Over.
        /// </summary>
        private void Die()
        {
            if (isDead) return;
            isDead = true;

            Debug.Log("[PlayerHealth] ¡Sin vidas restantes! Game Over.");

            // Detener el parpadeo de invulnerabilidad si seguía activo
            if (invulnerabilityRoutine != null)
            {
                StopCoroutine(invulnerabilityRoutine);
                invulnerabilityRoutine = null;
            }

            // Desactivar movimiento del personaje
            if (playerMovement != null)
            {
                playerMovement.enabled = false;
            }

            if (GameManager.Instance != null)
            {
                GameManager.Instance.GameOver();
            }
        }

        /// <summary>
        /// Permite definir una nueva posición de respawn (ej. puntos de control).
        /// </summary>
        public void SetRespawnPosition(Vector3 newRespawnPos)
        {
            respawnPosition = newRespawnPos;
            useStartPositionAsRespawn = false;
        }

        private void OnDestroy()
        {
            // Limpieza de memoria de la instancia del material
            if (playerMaterial != null)
            {
                Destroy(playerMaterial);
            }
        }
    }
}
