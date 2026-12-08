using UnityEngine;

namespace CoinAdventure3D
{
    /* GUÍA PARA EXPONER
     * Responsabilidad: anima el avatar por código usando velocidad y estado del jugador,
     * sin depender de un Animator Controller. Mueve brazos, piernas y cuerpo proceduralmente.
     * Qué modificar: strideLength cambia la amplitud del paso y fullSpeed define a qué
     * velocidad se alcanza la animación máxima. Valores excesivos deforman el personaje.
     */
    /// <summary>
    /// Anima por código el esqueleto del avatar: caminar/correr según la velocidad del Player,
    /// pose de salto en el aire y respiración en reposo. No necesita Animator ni clips.
    /// Convención: los huesos se crearon con rotación identidad; girar en +X lleva una pierna hacia atrás.
    /// </summary>
    public class AvatarProceduralAnimator : MonoBehaviour
    {
        [Header("Huesos")]
        public Transform hips, spine, chest, neck, head;
        public Transform upperLegL, lowerLegL, footL, upperLegR, lowerLegR, footR;
        public Transform upperArmL, lowerArmL, upperArmR, lowerArmR;

        [Header("Ajustes")]
        [Tooltip("Metros recorridos por ciclo completo de pasos.")]
        [SerializeField] private float strideLength = 3.2f;
        [Tooltip("Velocidad a la que la animación de caminar llega a su amplitud máxima.")]
        [SerializeField] private float fullSpeed = 6f;
        [SerializeField, Range(0f, 60f)] private float legSwing = 38f;
        [SerializeField, Range(0f, 90f)] private float kneeBend = 60f;
        [Tooltip("Grados que el brazo entero (desde el hombro) va hacia adelante a máxima velocidad (hacia atrás va un 75 % de esto).")]
        [SerializeField, Range(0f, 80f)] private float armSwing = 34f;
        [Tooltip("Grados que se bajan los brazos desde la pose A del modelo para pegarlos al cuerpo.")]
        [Range(0f, 45f)] public float armLower = 31f;
        [Tooltip("Suavizado de los brazos: más bajo = movimiento más suave y con más retraso.")]
        [SerializeField, Range(2f, 30f)] private float armSmoothing = 9f;

        private CharacterController controller;
        private PlayerMovement movement;
        private Vector3 hipsBase;
        private float phase, walk, air, groundTimer;
        // Estado suavizado de cada brazo: [0] = derecho, [1] = izquierdo
        private readonly float[] armPitch = new float[2], armDown = new float[2], armElbow = new float[2];
        private bool armsInitialized;
        private Vector3 lastPosition;

        private void Awake()
        {
            controller = GetComponentInParent<CharacterController>();
            movement = GetComponentInParent<PlayerMovement>();
            if (hips != null) hipsBase = hips.localPosition;
            lastPosition = transform.position;
        }

        private void LateUpdate()
        {
            float dt = Time.deltaTime;
            if (dt <= 0f || hips == null) return;

            // Velocidad horizontal real (sirve también con plataformas móviles y empujes)
            Vector3 delta = (transform.position - lastPosition) / dt;
            lastPosition = transform.position;
            float verticalSpeed = delta.y;
            delta.y = 0f;
            float speed = controller != null ? new Vector3(controller.velocity.x, 0f, controller.velocity.z).magnitude
                                             : delta.magnitude;

            bool grounded = movement != null && movement.enabled ? movement.IsGrounded
                                                                 : controller == null || controller.isGrounded;
            // isGrounded parpadea un frame en bajadas: solo cuenta "en el aire" tras 0,1 s
            groundTimer = grounded ? 0f : groundTimer + dt;
            float airTarget = groundTimer > 0.1f ? 1f : 0f;
            air = Mathf.MoveTowards(air, airTarget, dt * (airTarget > air ? 8f : 6f));

            float walkTarget = Mathf.Clamp01(speed / fullSpeed) * (1f - air);
            walk = Mathf.Lerp(walk, walkTarget, 1f - Mathf.Exp(-12f * dt));
            phase = Mathf.Repeat(phase + speed * dt / strideLength * Mathf.PI * 2f, Mathf.PI * 2f);
            if (walk < 0.02f && air < 0.01f) phase = Mathf.Lerp(phase, 0f, dt * 2f);

            float s = Mathf.Sin(phase), c = Mathf.Cos(phase);
            float breathe = Mathf.Sin(Time.time * 1.8f) * (1f - walk) * (1f - air);

            // Subiendo: piernas recogidas. Cayendo: piernas se estiran para aterrizar.
            float rising = Mathf.Clamp01(verticalSpeed / 4f);

            // ---- Piernas ----
            SetLeg(upperLegR, lowerLegR, footR, phase, rising);
            SetLeg(upperLegL, lowerLegL, footL, phase + Mathf.PI, rising);

            // ---- Brazos (opuestos a las piernas) ----
            // El suavizado de los brazos atrasa y achica la oscilación: se compensa adelantando la fase
            // para que sigan sincronizados con las piernas y lleguen a la amplitud configurada
            float omega = speed / strideLength * Mathf.PI * 2f;
            float lead = Mathf.Atan2(omega, armSmoothing);
            float gain = Mathf.Sqrt(armSmoothing * armSmoothing + omega * omega) / armSmoothing;
            float armWave = Mathf.Clamp(Mathf.Sin(phase + lead) * gain, -1.6f, 1.6f);
            SetArm(upperArmR, lowerArmR, 0, +1f, armWave, dt);
            SetArm(upperArmL, lowerArmL, 1, -1f, -armWave, dt);
            armsInitialized = true;

            // ---- Tronco ----
            float bob = walk * 0.045f * (Mathf.Abs(c) - 0.6f);
            hips.localPosition = hipsBase + new Vector3(0f, bob, 0f);
            hips.localRotation = Quaternion.Euler(0f, 6f * s * walk, 2f * c * walk);
            spine.localRotation = Quaternion.Euler(4f * walk + 1.2f * breathe, 0f, 0f);
            chest.localRotation = Quaternion.Euler(5f * walk - 6f * air * rising, -10f * s * walk, 0f);
            if (neck != null) neck.localRotation = Quaternion.Euler(-4f * walk, 4f * s * walk, 0f);
            if (head != null) head.localRotation = Quaternion.Euler(-2f * walk + 3f * air * (1f - rising), 0f, 0f);
        }

        private void SetLeg(Transform upper, Transform lower, Transform foot, float p, float rising)
        {
            if (upper == null) return;
            float sp = Mathf.Sin(p), cp = Mathf.Cos(p);
            // Caminar: el muslo oscila y la rodilla se dobla mientras la pierna avanza
            float thighWalk = -legSwing * sp;
            float kneeWalk = 6f + kneeBend * Mathf.Max(0f, cp) * Mathf.Max(0f, cp);
            // Aire: rodillas al pecho al subir, piernas más estiradas al caer
            float thighAir = Mathf.Lerp(-22f, -48f, rising) + 8f * sp;
            float kneeAir = Mathf.Lerp(35f, 85f, rising);

            float thigh = Mathf.Lerp(thighWalk * walk, thighAir, air);
            float knee = Mathf.Lerp(Mathf.Lerp(3f, kneeWalk, walk), kneeAir, air);
            upper.localRotation = Quaternion.Euler(thigh, 0f, 0f);
            lower.localRotation = Quaternion.Euler(knee, 0f, 0f);
            if (foot != null) foot.localRotation = Quaternion.Euler(-(thigh + knee) * 0.35f, 0f, 0f);
        }

        private void SetArm(Transform upper, Transform lower, int i, float side, float swing, float dt)
        {
            if (upper == null) return;
            // El modelo está en pose "A": primero se bajan los brazos junto al cuerpo
            // (en el aire se separan un poco del cuerpo para equilibrar el salto)
            float downTarget = Mathf.Lerp(armLower, armLower - 18f, air);
            // Oscilación adelante/atrás (negativo = adelante): hacia adelante algo más que hacia atrás,
            // y solo una leve oscilación de reposo cuando está quieto
            float shaped = swing < 0f ? swing : swing * 0.75f;
            float pitchTarget = armSwing * shaped * walk + 1.5f * (1f - walk) * Mathf.Sin(Time.time * 1.2f + side);
            pitchTarget = Mathf.Lerp(pitchTarget, -12f, air);
            // Codo: casi fijo (el movimiento lo hace el hombro); solo se dobla un poco más al ir adelante
            float forward = Mathf.Clamp01(-swing);
            float elbowTarget = Mathf.Lerp(12f, 24f + 10f * forward, walk);
            elbowTarget = Mathf.Lerp(elbowTarget, 30f, air);

            // Suavizado exponencial: los brazos siguen al cuerpo con un pequeño retraso, sin tirones
            float k = armsInitialized ? 1f - Mathf.Exp(-armSmoothing * dt) : 1f;
            armDown[i] = Mathf.Lerp(armDown[i], downTarget, k);
            armPitch[i] = Mathf.Lerp(armPitch[i], pitchTarget, k);
            armElbow[i] = Mathf.Lerp(armElbow[i], elbowTarget, k);

            // Al ir hacia adelante el brazo se cierra un poco hacia el centro del cuerpo (giro en Y), como al correr
            float inward = -side * 10f * Mathf.Clamp01(-armPitch[i] / Mathf.Max(armSwing, 1f)) * walk;
            upper.localRotation = Quaternion.AngleAxis(inward, Vector3.up) *
                                  Quaternion.AngleAxis(armPitch[i], Vector3.right) *
                                  Quaternion.AngleAxis(-side * armDown[i], Vector3.forward);
            if (lower != null) lower.localRotation = Quaternion.Euler(-armElbow[i], 0f, 0f);
        }
    }
}
