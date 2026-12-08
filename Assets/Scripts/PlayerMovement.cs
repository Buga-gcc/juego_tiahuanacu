using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace CoinAdventure3D
{
    /* GUÍA PARA EXPONER
     * Responsabilidad: lee teclado/mando, calcula movimiento relativo a la cámara,
     * aplica gravedad y salto, y entrega el desplazamiento final al CharacterController.
     * Qué modificar: moveSpeed aumenta/disminuye la velocidad; rotationSpeed cambia qué tan
     * rápido mira hacia la dirección de avance; jumpHeight eleva el salto; gravity negativa
     * más grande hace caer más rápido. Cambiar el orden movimiento-gravedad altera la física.
     */
    /// <summary>
    /// Controla el movimiento en 3D del personaje utilizando CharacterController.
    /// Soporta entrada con teclado (WASD y flechas), salto con espacio y gravedad realista.
    /// Compatible con el New Input System de Unity y con orientación relativa a la cámara.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class PlayerMovement : MonoBehaviour
    {
        [Header("Configuración de Movimiento")]
        [Tooltip("Velocidad de desplazamiento del personaje al caminar/correr.")]
        [SerializeField] private float moveSpeed = 7.0f;

        [Tooltip("Velocidad de rotación al orientarse hacia la dirección de movimiento.")]
        [SerializeField] private float rotationSpeed = 14.0f;

        [Header("Salto y Gravedad")]
        [Tooltip("Altura máxima del salto en metros.")]
        [SerializeField] private float jumpHeight = 1.8f;

        [Tooltip("Fuerza de la gravedad aplicada verticalmente.")]
        [SerializeField] private float gravity = -20.0f;

        [Header("Referencias")]
        [Tooltip("Cámara de referencia para mover al personaje relativo a su perspectiva.")]
        [SerializeField] private Transform cameraTransform;

        // Componentes y variables internas
        private CharacterController characterController;
        private Vector3 verticalVelocity;
        private bool isGrounded;

        public bool IsGrounded => isGrounded;

        private void Awake()
        {
            characterController = GetComponent<CharacterController>();

            // Si no se asignó la cámara manualmente, buscar la Main Camera automáticamente
            if (cameraTransform == null && Camera.main != null)
            {
                cameraTransform = Camera.main.transform;
            }
        }

        private void Update()
        {
            HandleGroundCheck();

            // 1. Velocidad horizontal según la entrada del usuario
            Vector3 horizontalVelocity = CalculateHorizontalVelocity();

            // 2. Salto y gravedad (modifican verticalVelocity)
            HandleJumpAndGravity();

            // 3. Un único desplazamiento al CharacterController por fotograma
            Vector3 totalVelocity = horizontalVelocity + verticalVelocity;
            characterController.Move(totalVelocity * Time.deltaTime);
        }

        /// <summary>
        /// Comprueba el contacto con el suelo y estabiliza la velocidad vertical.
        /// </summary>
        private void HandleGroundCheck()
        {
            isGrounded = characterController.isGrounded;

            // Mantener una pequeña fuerza hacia abajo cuando está en el suelo para evitar micro-rebotes
            if (isGrounded && verticalVelocity.y < 0f)
            {
                verticalVelocity.y = -2.0f;
            }
        }

        /// <summary>
        /// Lee la entrada del usuario (WASD / Flechas / Stick), orienta el personaje
        /// y devuelve su velocidad horizontal en el mundo.
        /// </summary>
        private Vector3 CalculateHorizontalVelocity()
        {
            float horizontal = 0f;
            float vertical = 0f;

            // 1. Lectura con New Input System (sistema principal del proyecto)
#if ENABLE_INPUT_SYSTEM
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null)
            {
                // Movimiento vertical: W / Flecha Arriba (+) o S / Flecha Abajo (-)
                if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) vertical += 1f;
                if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) vertical -= 1f;

                // Movimiento horizontal: D / Flecha Derecha (+) o A / Flecha Izquierda (-)
                if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) horizontal += 1f;
                if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) horizontal -= 1f;
            }

            Gamepad gamepad = Gamepad.current;
            if (gamepad != null)
            {
                Vector2 stick = gamepad.leftStick.ReadValue();
                horizontal += stick.x;
                vertical += stick.y;
            }
#endif

            // 2. Fallback de compatibilidad con Legacy Input si estuviera habilitado
#if ENABLE_LEGACY_INPUT_MANAGER
            if (Mathf.Approximately(horizontal, 0f) && Mathf.Approximately(vertical, 0f))
            {
                horizontal = Input.GetAxisRaw("Horizontal");
                vertical = Input.GetAxisRaw("Vertical");
            }
#endif

            // Construir vector de entrada plano (máximo 1 para no ir más rápido en diagonal)
            Vector3 inputDirection = new Vector3(horizontal, 0f, vertical);
            float inputMagnitude = Mathf.Clamp01(inputDirection.magnitude);
            if (inputMagnitude <= 0.001f)
            {
                return Vector3.zero;
            }

            Vector3 moveDirection;

            // Calcular dirección final en el mundo relativa a la cámara
            if (cameraTransform != null)
            {
                Vector3 camForward = cameraTransform.forward;
                Vector3 camRight = cameraTransform.right;
                camForward.y = 0f;
                camRight.y = 0f;
                camForward.Normalize();
                camRight.Normalize();

                moveDirection = (camForward * inputDirection.z + camRight * inputDirection.x).normalized;
            }
            else
            {
                moveDirection = inputDirection.normalized;
            }

            // Rotar el personaje suavemente hacia la dirección en la que camina
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);

            // Conservar la intensidad del stick para un control analógico real
            return moveDirection * (moveSpeed * inputMagnitude);
        }

        /// <summary>
        /// Aplica la lógica de salto mediante la barra espaciadora y la aceleración de gravedad.
        /// </summary>
        private void HandleJumpAndGravity()
        {
            bool jumpPressed = false;

#if ENABLE_INPUT_SYSTEM
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && keyboard.spaceKey.wasPressedThisFrame)
            {
                jumpPressed = true;
            }

            Gamepad gamepad = Gamepad.current;
            if (gamepad != null && gamepad.buttonSouth.wasPressedThisFrame)
            {
                jumpPressed = true;
            }
#endif

#if ENABLE_LEGACY_INPUT_MANAGER
            if (!jumpPressed && Input.GetButtonDown("Jump"))
            {
                jumpPressed = true;
            }
#endif

            // Salto: calcular velocidad vertical inicial requerida v = sqrt(2 * |g| * h)
            if (jumpPressed && isGrounded)
            {
                verticalVelocity.y = Mathf.Sqrt(jumpHeight * -2.0f * gravity);
                GameAudioManager.Play(GameAudioManager.Cue.Jump, 0.85f);
            }

            // Aplicar aceleración por gravedad en cada fotograma
            verticalVelocity.y += gravity * Time.deltaTime;
        }

        /// <summary>
        /// Restablece la velocidad vertical acumulada (útil tras reapariciones o daño).
        /// </summary>
        public void ResetVelocity()
        {
            verticalVelocity = Vector3.zero;
        }

        /// <summary>
        /// Velocidad vertical actual (negativa al caer).
        /// </summary>
        public float VerticalVelocity => verticalVelocity.y;

        /// <summary>
        /// Aplica un impulso vertical inmediato (por ejemplo, al pisar a un enemigo).
        /// </summary>
        public void Bounce(float force)
        {
            verticalVelocity.y = force;
        }

        /// <summary>
        /// Permite asignar externamente la referencia de la cámara si se instancia dinámicamente.
        /// </summary>
        public void SetCameraTransform(Transform camTransform)
        {
            cameraTransform = camTransform;
        }
    }
}
