using UnityEngine;

namespace CoinAdventure3D
{
    /* GUÍA PARA EXPONER
     * Responsabilidad: mantiene la cámara detrás del jugador y suaviza su desplazamiento.
     * Qué modificar: offset cambia distancia/altura; lookAtHeight cambia el punto al que mira;
     * smoothSpeed alto sigue casi instantáneamente y bajo produce una cámara más flotante.
     * LateUpdate evita que la cámara se adelante al movimiento calculado en Update.
     */
    /// <summary>
    /// Controla la cámara en tercera persona siguiendo con suavidad al personaje (Player).
    /// Mantiene una distancia y ángulo óptimos para juegos de plataformas 3D.
    /// </summary>
    public class CameraFollow : MonoBehaviour
    {
        [Header("Objetivo a Seguir")]
        [Tooltip("Transform del personaje a seguir.")]
        [SerializeField] private Transform target;

        [Header("Posicionamiento Relativo")]
        [Tooltip("Distancia y altura de la cámara respecto al personaje.")]
        [SerializeField] private Vector3 offset = new Vector3(0f, 4.5f, -7.5f);

        [Tooltip("Altura sobre el origen del personaje a la que apunta la cámara (ej. pecho/cabeza).")]
        [SerializeField] private float lookAtHeight = 1.3f;

        [Header("Suavizado")]
        [Tooltip("Velocidad de interpolación de la posición.")]
        [SerializeField] private float smoothSpeed = 7.0f;

        private void Start()
        {
            // Si no se asignó en el Inspector, buscar por la etiqueta Player
            if (target == null)
            {
                GameObject player = GameObject.FindGameObjectWithTag("Player");
                if (player != null)
                {
                    target = player.transform;
                }
            }

            // Si el objetivo ya existe al inicio, posicionar de inmediato para evitar saltos bruscos
            if (target != null)
            {
                transform.position = target.position + offset;
                Vector3 lookTarget = target.position + Vector3.up * lookAtHeight;
                transform.LookAt(lookTarget);
            }
        }

        private void LateUpdate()
        {
            if (target == null) return;

            // Posición objetivo calculada a partir del personaje y el offset
            Vector3 desiredPosition = target.position + offset;

            // Interpolación suave e independiente del framerate (sin sobrepasar el objetivo)
            float smoothing = 1f - Mathf.Exp(-smoothSpeed * Time.deltaTime);
            transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothing);

            // Orientar la cámara de forma continua hacia el objetivo
            Vector3 lookTarget = target.position + Vector3.up * lookAtHeight;
            transform.LookAt(lookTarget);
        }

        /// <summary>
        /// Permite reasignar el objetivo dinámicamente si se requiere.
        /// </summary>
        public void SetTarget(Transform newTarget)
        {
            target = newTarget;
        }
    }
}
