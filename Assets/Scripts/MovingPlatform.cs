using System.Collections.Generic;
using UnityEngine;

namespace CoinAdventure3D
{
    /* GUÍA PARA EXPONER
     * Responsabilidad: desplaza una plataforma entre pointA y pointB y transporta al jugador.
     * Qué modificar: separar los puntos alarga el recorrido; speed cambia velocidad.
     * El cálculo del delta es importante: si se elimina, la plataforma se mueve pero el
     * personaje resbala porque no recibe el desplazamiento adicional.
     */
    /// <summary>
    /// Plataforma que se desplaza de ida y vuelta entre dos puntos.
    /// Arrastra con ella a los jugadores que estén encima, de modo que se puede
    /// usar para cruzar fosos y huecos del escenario.
    /// El objeto raíz debe tener el collider Trigger que actúa de zona de pasajeros;
    /// la malla sólida de la plataforma va como hijo.
    /// </summary>
    public class MovingPlatform : MonoBehaviour
    {
        [Header("Ruta")]
        [Tooltip("Punto de inicio del recorrido (posición en el mundo).")]
        [SerializeField] private Vector3 pointA;
        [Tooltip("Punto final del recorrido (posición en el mundo).")]
        [SerializeField] private Vector3 pointB;

        [Header("Movimiento")]
        [Tooltip("Velocidad de desplazamiento en metros por segundo.")]
        [SerializeField] private float speed = 2.5f;

        private readonly HashSet<CharacterController> riders = new HashSet<CharacterController>();
        private Vector3 previousPosition;

        private void Start()
        {
            previousPosition = transform.position;
        }

        private void Update()
        {
            Vector3 route = pointB - pointA;
            float routeLength = route.magnitude;
            if (routeLength < 0.01f) return;

            // Recorrido de ida y vuelta continuo (ping-pong)
            float travelled = Mathf.PingPong(Time.time * speed, routeLength);
            transform.position = pointA + route.normalized * travelled;

            Vector3 delta = transform.position - previousPosition;
            previousPosition = transform.position;

            if (delta.sqrMagnitude <= 0f) return;

            // Mover a los pasajeros junto con la plataforma
            foreach (CharacterController rider in riders)
            {
                if (rider != null && rider.enabled)
                {
                    rider.Move(delta);
                }
            }
        }

        /// <summary>
        /// Define la ruta de la plataforma desde el generador de escena.
        /// </summary>
        public void Configure(Vector3 start, Vector3 end, float movementSpeed)
        {
            pointA = start;
            pointB = end;
            speed = movementSpeed;
            transform.position = start;
            previousPosition = start;
        }

        private void OnTriggerEnter(Collider other)
        {
            CharacterController controller = other.GetComponent<CharacterController>();
            if (controller != null)
            {
                riders.Add(controller);
            }
        }

        private void OnTriggerExit(Collider other)
        {
            CharacterController controller = other.GetComponent<CharacterController>();
            if (controller != null)
            {
                riders.Remove(controller);
            }
        }
    }
}
