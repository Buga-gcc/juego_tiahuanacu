using UnityEngine;

namespace CoinAdventure3D
{
    /* GUÍA PARA EXPONER
     * Responsabilidad: representa trampas que dañan al PlayerHealth y opcionalmente giran.
     * Qué modificar: damageAmount cambia vidas restadas; rotateObstacle activa movimiento;
     * rotationSpeed cambia grados por segundo. El daño utiliza el mismo sistema de escudo.
     */
    /// <summary>
    /// Representa un obstáculo peligroso en el escenario.
    /// Al colisionar con el jugador, le resta una vida mediante PlayerHealth.
    /// Soporta tanto colliders sólidos como triggers y rotación decorativa opcional.
    /// </summary>
    public class Obstacle : MonoBehaviour
    {
        [Header("Daño")]
        [Tooltip("Cantidad de vidas que resta este obstáculo.")]
        [SerializeField] private int damageAmount = 1;

        [Header("Movimiento / Animación Opcional")]
        [Tooltip("Si está activado, el obstáculo girará continuamente sobre el eje Y.")]
        [SerializeField] private bool rotateObstacle = false;

        [Tooltip("Velocidad de rotación en grados por segundo.")]
        [SerializeField] private float rotationSpeed = 60.0f;

        public int DamageAmount => damageAmount;

        /// <summary>
        /// Configura el obstáculo desde el generador de escena.
        /// </summary>
        public void Configure(int damage, bool rotate, float speed)
        {
            damageAmount = damage;
            rotateObstacle = rotate;
            rotationSpeed = speed;
        }

        private void Update()
        {
            if (rotateObstacle)
            {
                transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime, Space.Self);
            }
        }

        /// <summary>
        /// Aplica el daño de este obstáculo a un jugador concreto.
        /// Se usa también desde PlayerHealth para los choques con CharacterController,
        /// que no generan eventos OnCollisionEnter.
        /// </summary>
        public void ApplyDamage(PlayerHealth playerHealth)
        {
            if (playerHealth == null) return;

            playerHealth.TakeDamage(damageAmount);
        }

        private void OnTriggerEnter(Collider other)
        {
            TryDamagePlayer(other);
        }

        private void OnCollisionEnter(Collision collision)
        {
            TryDamagePlayer(collision.collider);
        }

        /// <summary>
        /// Comprueba si el objeto que colisiona es el jugador y le aplica el daño.
        /// </summary>
        private void TryDamagePlayer(Collider other)
        {
            if (other == null) return;

            // Intentar obtener PlayerHealth en el propio collider o en sus componentes padres
            PlayerHealth playerHealth = other.GetComponentInParent<PlayerHealth>();
            if (playerHealth != null)
            {
                ApplyDamage(playerHealth);
            }
        }
    }
}
