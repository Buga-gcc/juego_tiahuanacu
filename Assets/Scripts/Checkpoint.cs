using System.Collections;
using UnityEngine;

namespace CoinAdventure3D
{
    /* GUÍA PARA EXPONER
     * Responsabilidad: cambia la posición de respawn y confirma activación con luz,
     * partículas, color, sonido y mensaje. Solo un checkpoint queda visualmente activo.
     * Qué modificar: respawnOffset evita reaparecer dentro del suelo; activeColor cambia toda
     * la señal visual; intensidades/rangos de BuildActivationEffects cambian visibilidad.
     */
    [RequireComponent(typeof(Collider))]
    public class Checkpoint : MonoBehaviour
    {
        [Header("Reaparicion")]
        [SerializeField] private Vector3 respawnOffset = new Vector3(0f, 1f, 0f);

        [Header("Indicador Visual")]
#pragma warning disable 0649
        [SerializeField] private Renderer indicatorRenderer;
#pragma warning restore 0649
        [SerializeField] private Color activeColor = new Color(0.15f, 0.9f, 0.82f);

        private static Checkpoint activeCheckpoint;
        private bool isActivated;
        private Material indicatorMaterial;
        private Color inactiveColor;
        private Light activationLight;
        private ParticleSystem activationParticles;
        private Material particleMaterial;
        private Coroutine pulseRoutine;

        public bool IsActivated => isActivated;

        private void Awake()
        {
            if (indicatorRenderer == null) indicatorRenderer = GetComponentInChildren<Renderer>();
            if (indicatorRenderer != null)
            {
                indicatorMaterial = indicatorRenderer.material;
                inactiveColor = indicatorMaterial.color;
            }

            Collider trigger = GetComponent<Collider>();
            if (trigger != null) trigger.isTrigger = true;
            BuildActivationEffects();
        }

        private void BuildActivationEffects()
        {
            GameObject lightObject = new GameObject("CheckpointLight");
            lightObject.transform.SetParent(transform, false);
            lightObject.transform.localPosition = new Vector3(0f, 1.4f, 0f);
            activationLight = lightObject.AddComponent<Light>();
            activationLight.type = LightType.Point;
            activationLight.color = activeColor;
            activationLight.range = 8f;
            activationLight.intensity = 0f;
            activationLight.shadows = LightShadows.None;

            GameObject particleObject = new GameObject("ActivationParticles");
            particleObject.transform.SetParent(transform, false);
            particleObject.transform.localPosition = new Vector3(0f, 0.55f, 0f);
            activationParticles = particleObject.AddComponent<ParticleSystem>();
            activationParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            ParticleSystem.MainModule main = activationParticles.main;
            main.loop = false;
            main.duration = 1f;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.65f, 1.15f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(1.3f, 2.8f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.08f, 0.18f);
            main.startColor = new ParticleSystem.MinMaxGradient(
                new Color(1f, 0.75f, 0.18f, 1f), activeColor);
            main.maxParticles = 48;
            main.simulationSpace = ParticleSystemSimulationSpace.World;

            ParticleSystem.EmissionModule emission = activationParticles.emission;
            emission.enabled = false;
            ParticleSystem.ShapeModule shape = activationParticles.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 20f;
            shape.radius = 0.55f;

            ParticleSystemRenderer particleRenderer = activationParticles.GetComponent<ParticleSystemRenderer>();
            Shader shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
            if (shader == null) shader = Shader.Find("Particles/Standard Unlit");
            if (shader != null)
            {
                particleMaterial = new Material(shader) { color = Color.white };
                particleRenderer.material = particleMaterial;
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            PlayerHealth playerHealth = other.GetComponentInParent<PlayerHealth>();
            if (playerHealth != null) Activate(playerHealth);
        }

        public void Activate(PlayerHealth playerHealth)
        {
            if (isActivated || playerHealth == null) return;

            if (activeCheckpoint != null && activeCheckpoint != this)
            {
                activeCheckpoint.SetInactiveVisual();
            }

            activeCheckpoint = this;
            isActivated = true;
            playerHealth.SetRespawnPosition(transform.position + respawnOffset);
            if (indicatorMaterial != null) indicatorMaterial.color = activeColor;

            activationParticles.Emit(42);
            if (pulseRoutine != null) StopCoroutine(pulseRoutine);
            pulseRoutine = StartCoroutine(ActivationPulse());
            GameAudioManager.PlayAt(GameAudioManager.Cue.Checkpoint, transform.position, 1f);
            GameplayNotificationController.Show(
                "PUNTO DE CONTROL ACTIVADO",
                "Reaparecerás aquí si caes.",
                activeColor);

            Debug.Log("[Checkpoint] Punto de control activado.");
        }

        private IEnumerator ActivationPulse()
        {
            const float duration = 1.2f;
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float normalized = Mathf.Clamp01(elapsed / duration);
                float pulse = Mathf.Sin(normalized * Mathf.PI);
                activationLight.intensity = Mathf.Lerp(1.4f, 5.2f, pulse);
                yield return null;
            }

            activationLight.intensity = 1.4f;
            pulseRoutine = null;
        }

        private void SetInactiveVisual()
        {
            isActivated = false;
            if (indicatorMaterial != null) indicatorMaterial.color = inactiveColor;
            if (activationLight != null) activationLight.intensity = 0f;
            if (pulseRoutine != null)
            {
                StopCoroutine(pulseRoutine);
                pulseRoutine = null;
            }
        }

        private void OnDestroy()
        {
            if (activeCheckpoint == this) activeCheckpoint = null;
            if (indicatorMaterial != null) Destroy(indicatorMaterial);
            if (particleMaterial != null) Destroy(particleMaterial);
        }
    }
}
