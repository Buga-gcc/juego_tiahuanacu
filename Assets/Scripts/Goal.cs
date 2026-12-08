using UnityEngine;

namespace CoinAdventure3D
{
    /* GUÍA PARA EXPONER
     * Responsabilidad: detecta que el jugador llegó a la meta y solicita completar el nivel.
     * Qué modificar: la condición consultada al GameManager decide si la puerta/meta acepta
     * al jugador. El trigger no mueve escenas directamente: delega el estado al GameManager.
     */
    /// <summary>
    /// Meta del nivel. Al entrar en su zona se completa la partida.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class Goal : MonoBehaviour
    {
        private bool isTriggered;

        private void Awake()
        {
            Collider trigger = GetComponent<Collider>();
            if (trigger != null)
            {
                trigger.isTrigger = true;
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.GetComponentInParent<PlayerHealth>() != null)
            {
                Trigger();
            }
        }

        /// <summary>
        /// Completa el nivel la primera vez que se alcanza la meta.
        /// </summary>
        public void Trigger()
        {
            if (isTriggered) return;

            GameManager manager = GameManager.Instance;

            if (manager == null) return;

            if (manager.IsGameOver || manager.IsLevelComplete)
                return;

            // Verificar las condiciones para completar el nivel
            if (!manager.CanCompleteLevel)
            {
                Debug.Log(
                    "[Goal] Debes resolver todos los acertijos " +
                    "o recoger todas las chakanas.");
                return;
            }

            isTriggered = true;

            manager.LevelCompleted();
        }
    }
}
