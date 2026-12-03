using UnityEngine;

namespace CoinAdventure3D
{
    /// <summary>
    /// Punto de control del nivel. Al tocarlo, el jugador reaparecerá aquí
    /// cuando reciba daño o caiga al vacío, en lugar de volver al inicio.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class Checkpoint : MonoBehaviour
    {
        [Header("Reaparición")]
        [Tooltip("Desplazamiento desde la base del punto de control hasta la posición segura de reaparición.")]
        [SerializeField] private Vector3 respawnOffset = new Vector3(0f, 1f, 0f);

        [Header("Indicador Visual")]
        [Tooltip("Renderer del indicador que cambia de color al activarse.")]
#pragma warning disable 0649 // Se asigna desde el generador de escena / Inspector
        [SerializeField] private Renderer indicatorRenderer;
#pragma warning restore 0649

        [Tooltip("Color que toma el indicador cuando el punto de control está activo.")]
        [SerializeField] private Color activeColor = new Color(0.25f, 0.95f, 0.4f);

        private bool isActivated;
        private Material indicatorMaterial;

        public bool IsActivated => isActivated;

        private void Awake()
        {
            // Instancia propia del material para no modificar el asset compartido
            if (indicatorRenderer != null)
            {
                indicatorMaterial = indicatorRenderer.material;
            }

            Collider trigger = GetComponent<Collider>();
            if (trigger != null)
            {
                trigger.isTrigger = true;
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            PlayerHealth playerHealth = other.GetComponentInParent<PlayerHealth>();
            if (playerHealth != null)
            {
                Activate(playerHealth);
            }
        }

        /// <summary>
        /// Activa el punto de control y actualiza el lugar de reaparición del jugador.
        /// </summary>
        public void Activate(PlayerHealth playerHealth)
        {
            if (isActivated || playerHealth == null) return;
            isActivated = true;

            playerHealth.SetRespawnPosition(transform.position + respawnOffset);

            if (indicatorMaterial != null)
            {
                indicatorMaterial.color = activeColor;
            }

            GameAudioManager.Play(GameAudioManager.Cue.Checkpoint);

            Debug.Log("[Checkpoint] Punto de control activado.");
        }
    }
}
