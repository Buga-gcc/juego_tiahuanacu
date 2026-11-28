using UnityEngine;

namespace CoinAdventure3D
{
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
            isTriggered = true;

            if (GameManager.Instance != null)
            {
                GameManager.Instance.LevelCompleted();
            }
        }
    }
}
