using System.Collections;
using UnityEngine;

namespace CoinAdventure3D
{
    /* GUÍA PARA EXPONER
     * Responsabilidad: una pieza/cilindro del acertijo; guarda estado y anima cada rotación.
     * Qué modificar: turnDuration cambia suavidad; degreesPerStep cambia ángulo por opción;
     * stateCount cambia cantidad de símbolos. Rotate avanza estado y Update interpola el giro.
     */
    /// <summary>
    /// Piedra giratoria de un acertijo. Cada giro de 90° avanza un estado (0..3).
    /// Es un componente reutilizable: cualquier acertijo puede colocar varias piedras
    /// y consultar su <see cref="State"/> actual.
    /// </summary>
    public class PuzzleBlock : MonoBehaviour
    {
        [Header("Giro")]
        [Tooltip("Pieza que gira. Si se deja vacía se gira este mismo objeto.")]
        [SerializeField] private Transform rotatingPart;

        [Tooltip("Duración aproximada del giro de 90°, en segundos.")]
        [SerializeField] private float turnDuration = 0.32f;

        [Tooltip("Grados que avanza la piedra en cada paso.")]
        [SerializeField] private float degreesPerStep = 90f;

        [Tooltip("Número de orientaciones distintas de la piedra.")]
        [SerializeField] private int stateCount = 4;

        private int state;
        private float currentAngle;
        private float targetAngle;
        private float angularVelocity;
        private Quaternion baseRotation;
        private Vector3 baseScale;
        private bool isSolved;

        /// <summary>Orientación actual de la piedra (0 .. StateCount - 1).</summary>
        public int State => state;

        public float TurnDuration => turnDuration;

        /// <summary>Número de orientaciones posibles.</summary>
        public int StateCount => Mathf.Max(1, stateCount);

        private void Awake()
        {
            if (rotatingPart == null)
            {
                rotatingPart = transform;
            }

            baseRotation = rotatingPart.localRotation;
            baseScale = transform.localScale;
        }

        /// <summary>
        /// Configura la piedra desde el generador de escena o desde otro script.
        /// </summary>
        public void Configure(Transform part, int totalStates)
        {
            rotatingPart = part != null ? part : transform;
            stateCount = Mathf.Max(1, totalStates);
            baseRotation = rotatingPart.localRotation;
            baseScale = transform.localScale;
        }

        /// <summary>
        /// Fija el estado sin animación (útil para reiniciar el acertijo).
        /// </summary>
        public void SetStateImmediate(int newState)
        {
            state = Mathf.Clamp(newState, 0, StateCount - 1);
            currentAngle = AngleForState(state);
            targetAngle = currentAngle;
            angularVelocity = 0f;

            if (rotatingPart != null)
            {
                rotatingPart.localRotation = baseRotation * Quaternion.Euler(0f, currentAngle, 0f);
            }
        }

        /// <summary>
        /// Gira la piedra un paso. El giro se anima suavemente en <see cref="Update"/>.
        /// </summary>
        public void Rotate()
        {
            if (isSolved)
            {
                return;
            }

            state = (state + 1) % StateCount;
            targetAngle = AngleForState(state);
        }

        /// <summary>
        /// Efecto visual de resolución: brillo dorado y un pequeño pulso de escala.
        /// </summary>
        public void MarkSolved(Material glowMaterial)
        {
            if (isSolved)
            {
                return;
            }

            isSolved = true;

            if (glowMaterial != null)
            {
                Transform target = rotatingPart != null ? rotatingPart : transform;
                foreach (Renderer piece in target.GetComponentsInChildren<Renderer>())
                {
                    piece.sharedMaterial = glowMaterial;
                }
            }

            StartCoroutine(SolvedPulse());
        }

        private void Update()
        {
            if (rotatingPart == null)
            {
                return;
            }

            if (Mathf.Abs(Mathf.DeltaAngle(currentAngle, targetAngle)) < 0.05f)
            {
                return;
            }

            float smoothTime = Mathf.Max(0.02f, turnDuration * 0.35f);
            currentAngle = Mathf.SmoothDampAngle(currentAngle, targetAngle, ref angularVelocity, smoothTime);
            rotatingPart.localRotation = baseRotation * Quaternion.Euler(0f, currentAngle, 0f);
        }

        private float AngleForState(int value)
        {
            // Gira en sentido negativo para que el sello del estado actual mire
            // hacia el jugador (lado -Z) cuando la animación termina.
            return -value * degreesPerStep;
        }

        private IEnumerator SolvedPulse()
        {
            float duration = 0.5f;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float k = Mathf.Sin(Mathf.Clamp01(elapsed / duration) * Mathf.PI);
                transform.localScale = baseScale * (1f + 0.08f * k);
                yield return null;
            }

            transform.localScale = baseScale;
        }
    }
}
