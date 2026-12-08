using System.Collections;
using UnityEngine;

namespace CoinAdventure3D
{
    /* GUÍA PARA EXPONER
     * Responsabilidad: abre la puerta de piedra con movimiento, vibración, luces y runas.
     * Qué modificar: openOffset indica destino; openDuration cambia velocidad; rumbleAmplitude
     * cambia temblor; runeLightIntensity cambia brillo. Al terminar se desactiva el collider
     * para permitir el paso del jugador.
     */
    /// <summary>
    /// Puerta de piedra accionada por un acertijo. Desciende lentamente, vibra,
    /// enciende sus runas y desactiva sus colisionadores al terminar.
    /// Es reutilizable: cualquier <see cref="PuzzleManager"/> puede abrirla.
    /// </summary>
    public class PuzzleGate : MonoBehaviour
    {
        [Header("Apertura")]
        [Tooltip("Desplazamiento final de la puerta al abrirse (normalmente hacia abajo).")]
        [SerializeField] private Vector3 openOffset = new Vector3(0f, -4.9f, 0f);

        [Tooltip("Duración de la apertura, en segundos.")]
        [SerializeField] private float openDuration = 2.8f;

        [Tooltip("Vibración de la piedra durante la apertura.")]
        [SerializeField] private float rumbleAmplitude = 0.05f;

        [Header("Runas")]
        [Tooltip("Luces que se encienden al abrirse la puerta.")]
        [SerializeField] private Light[] runeLights;

        [Tooltip("Piezas que cambian al material encendido al abrirse la puerta.")]
        [SerializeField] private Renderer[] runeRenderers;

        [Tooltip("Material emisivo de las runas encendidas.")]
        [SerializeField] private Material runeOnMaterial;

        [Tooltip("Intensidad final de las luces de las runas.")]
        [SerializeField] private float runeLightIntensity = 3.2f;

        [Header("Sonido")]
        [Tooltip("Genera un retumbo grave por código, sin necesidad de archivos de audio.")]
        [SerializeField] private bool generateRumble = true;

        private Vector3 closedPosition;
        private Collider[] gateColliders;
        private AudioSource audioSource;
        private bool isOpen;

        /// <summary>Indica si la puerta ya se está abriendo o está abierta.</summary>
        public bool IsOpen => isOpen;

        private void Awake()
        {
            closedPosition = transform.position;
            gateColliders = GetComponentsInChildren<Collider>(true);

            if (runeLights != null)
            {
                foreach (Light runeLight in runeLights)
                {
                    if (runeLight != null)
                    {
                        runeLight.intensity = 0f;
                    }
                }
            }
        }

        /// <summary>
        /// Vincula las runas que se encenderán al abrirse la puerta.
        /// Se llama desde el generador de escena.
        /// </summary>
        public void Configure(Light[] lights, Renderer[] renderers, Material onMaterial)
        {
            runeLights = lights;
            runeRenderers = renderers;
            runeOnMaterial = onMaterial;
        }

        /// <summary>
        /// Inicia la apertura de la puerta. Es idempotente.
        /// </summary>
        public void Open()
        {
            if (isOpen)
            {
                return;
            }

            isOpen = true;
            StartCoroutine(OpenRoutine());
        }

        private IEnumerator OpenRoutine()
        {
            if (generateRumble)
            {
                PlayRumble();
            }

            float elapsed = 0f;
            while (elapsed < openDuration)
            {
                elapsed += Time.deltaTime;
                float k = Mathf.Clamp01(elapsed / openDuration);
                float eased = k * k * (3f - 2f * k); // suavizado de entrada y salida

                Vector3 shake = Vector3.zero;
                if (k < 0.65f)
                {
                    shake = Random.insideUnitSphere * (rumbleAmplitude * (1f - k));
                }

                transform.position = closedPosition + openOffset * eased + shake;
                SetRuneGlow(Mathf.Clamp01(k / 0.7f));
                yield return null;
            }

            transform.position = closedPosition + openOffset;
            SetRuneGlow(1f);

            // La puerta ya no bloquea el paso.
            if (gateColliders != null)
            {
                foreach (Collider gateCollider in gateColliders)
                {
                    if (gateCollider != null)
                    {
                        gateCollider.enabled = false;
                    }
                }
            }
        }

        private void SetRuneGlow(float amount)
        {
            if (runeLights != null)
            {
                foreach (Light runeLight in runeLights)
                {
                    if (runeLight != null)
                    {
                        runeLight.intensity = runeLightIntensity * amount;
                    }
                }
            }

            if (amount >= 0.999f && runeOnMaterial != null && runeRenderers != null)
            {
                foreach (Renderer runeRenderer in runeRenderers)
                {
                    if (runeRenderer != null)
                    {
                        runeRenderer.sharedMaterial = runeOnMaterial;
                    }
                }
            }
        }

        /// <summary>
        /// Genera un retumbo grave procedural (sin archivos externos) para acompañar
        /// el movimiento de la piedra.
        /// </summary>
        private void PlayRumble()
        {
            if (audioSource == null)
            {
                audioSource = gameObject.AddComponent<AudioSource>();
            }

            audioSource.playOnAwake = false;
            audioSource.spatialBlend = 1f;
            audioSource.rolloffMode = AudioRolloffMode.Linear;
            audioSource.minDistance = 2f;
            audioSource.maxDistance = 32f;
            audioSource.volume = 0.82f;

            const int sampleRate = 44100;
            int length = Mathf.RoundToInt(sampleRate * openDuration);
            if (length <= 0)
            {
                return;
            }

            AudioClip clip = AudioClip.Create("Retumbo_Tiwanaku", length, 1, sampleRate, false);
            float[] samples = new float[length];
            var random = new System.Random(7331);
            float filtered = 0f;

            for (int i = 0; i < length; i++)
            {
                float time = i / (float)sampleRate;
                float normalized = i / (float)Mathf.Max(1, length - 1);
                float noise = (float)(random.NextDouble() * 2.0 - 1.0);
                filtered = Mathf.Lerp(filtered, noise, 0.055f);

                float movementEnvelope = Mathf.Pow(Mathf.Sin(Mathf.PI * normalized), 0.42f);
                float scrapePulse = 0.65f + 0.35f * Mathf.Sin(2f * Mathf.PI * 7.5f * time);
                float stoneScrape = filtered * scrapePulse * 1.8f;
                float lowRumble =
                    Mathf.Sin(2f * Mathf.PI * 43f * time) * 0.18f +
                    Mathf.Sin(2f * Mathf.PI * 67f * time) * 0.09f;

                float openingImpact = Mathf.Exp(-normalized * 32f) *
                    Mathf.Sin(2f * Mathf.PI * 82f * time) * 0.28f;
                float closingTime = Mathf.Max(0f, time - (openDuration - 0.22f));
                float closingImpact = normalized > 0.9f
                    ? Mathf.Exp(-closingTime * 18f) * Mathf.Sin(2f * Mathf.PI * 58f * closingTime) * 0.32f
                    : 0f;

                float edgeFade = Mathf.Min(1f, Mathf.Min(time, openDuration - time) / 0.005f);
                samples[i] = ((stoneScrape + lowRumble) * movementEnvelope +
                    openingImpact + closingImpact) * edgeFade;
            }

            clip.SetData(samples, 0);
            audioSource.PlayOneShot(clip);
            Destroy(clip, openDuration + 0.25f);
        }
    }
}
