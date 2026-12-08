using UnityEngine;

namespace CoinAdventure3D
{
    /* GUÍA PARA EXPONER
     * Responsabilidad: anima y recoge una chakana, reproduce sonido y suma valor al GameManager.
     * Qué modificar: rotationSpeed cambia giro; bobbingHeight/bobbingSpeed cambian flotación;
     * coinValue carga más puntos/energía; collectionDelay retrasa la recogida. Desactivar el
     * collider antes de sumar evita contabilizar dos veces la misma chakana.
     */
    /// <summary>
    /// Chakana coleccionable en 3D (hereda el comportamiento de las antiguas monedas).
    /// Rota continuamente sobre su eje, flota suavemente y al ser tocada por el jugador
    /// suma puntos al GameManager y desaparece de la escena sin duplicar recolecciones.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class Coin : MonoBehaviour
    {
        [Header("Animación")]
        [Tooltip("Velocidad de rotación continua sobre su eje (grados por segundo).")]
        [SerializeField] private float rotationSpeed = 120.0f;

        [Tooltip("Amplitud del efecto de levitación/flotación.")]
        [SerializeField] private float bobbingHeight = 0.15f;

        [Tooltip("Frecuencia o velocidad de la oscilación vertical.")]
        [SerializeField] private float bobbingSpeed = 2.5f;

        [Header("Puntuación")]
        [Tooltip("Puntos que otorga esta moneda al ser recogida.")]
        [SerializeField] private int coinValue = 1;
        [Header("Tiempo de recolección")]
        [Tooltip("Tiempo de espera antes de poder recoger la chakana.")]
        [SerializeField] private float collectionDelay = 0f;

        private float spawnTime;

        // Variables de control
        private Vector3 initialLocalPosition;
        private Collider coinCollider;
        private bool isCollected = false;

        public int CoinValue => coinValue;

        private void Awake()
        {
            spawnTime = Time.time;
            coinCollider = GetComponent<Collider>();
            if (coinCollider != null)
            {
                // Asegurar que el collider actúe como Trigger
                coinCollider.isTrigger = true;
            }

            // Se usa la posición local para no romperse si la moneda cuelga de un objeto móvil
            initialLocalPosition = transform.localPosition;
        }

        private void Update()
        {
            // 1. Rotación continua sobre el eje Y (giro sobre sí misma)
            transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime, Space.World);

            // 2. Efecto suave de flotación vertical (senoidal)
            float newY = initialLocalPosition.y + Mathf.Sin(Time.time * bobbingSpeed) * bobbingHeight;
            transform.localPosition = new Vector3(initialLocalPosition.x, newY, initialLocalPosition.z);
        }

        private void OnTriggerEnter(Collider other)
        {
            TryCollect(other);
        }

        private void OnTriggerStay(Collider other)
        {
            TryCollect(other);
        }

        private void TryCollect(Collider other)
        {
            if (isCollected || other == null) return;

            if (Time.time - spawnTime < collectionDelay) return;

            if (other.CompareTag("Player") ||
                other.GetComponentInParent<PlayerMovement>() != null)
            {
                Collect();
            }
        }

        /// <summary>
        /// Ejecuta la recolección de la moneda de forma segura (sin duplicaciones).
        /// </summary>
        public void Collect()
        {
            if (isCollected) return;
            isCollected = true;

            // Desactivar el collider inmediatamente para evitar dobles llamadas en el mismo fotograma
            if (coinCollider != null)
            {
                coinCollider.enabled = false;
            }

            GameAudioManager.Play(GameAudioManager.Cue.Pickup);

            // Notificar al GameManager
            if (GameManager.Instance != null)
            {
                GameManager.Instance.AddCoin(coinValue);
            }
            else
            {
                Debug.LogWarning("[Coin] GameManager no encontrado en la escena. Suma no registrada.");
            }

            // Destruir el objeto de la moneda
            Destroy(gameObject);
        }
    }
}
