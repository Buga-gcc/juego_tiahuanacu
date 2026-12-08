using System.Collections;
using UnityEngine;

namespace CoinAdventure3D
{
    /* GUÍA PARA EXPONER
     * Responsabilidad: añade armadura de dos golpes, aturdimiento, grietas y fragmentos al
     * guardián base. Enemy sigue gestionando patrulla/contacto y este componente resistencia.
     * Qué modificar: stompsRequired cambia golpes necesarios; staggerDuration cambia cuánto
     * permanece detenido. ReceiveStomp decide entre agrietar o llamar a Enemy.Die().
     */
    /// <summary>Armadura de piedra que convierte un enemigo normal en un guardián pesado.</summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Enemy))]
    public sealed class StoneGuardian : MonoBehaviour
    {
        [SerializeField] private int stompsRequired = 2;
        [SerializeField] private float staggerDuration = 0.75f;

        private Enemy enemy;
        private int stompsReceived;
        private bool isRecovering;
        private Vector3 baseScale;
        private GameObject crackMarks;
        private ParticleSystem debris;
        private Material stoneAccentMaterial;
        private Material crackMaterial;
        private Material particleMaterial;

        public int StompsRemaining => Mathf.Max(0, stompsRequired - stompsReceived);

        private void Awake()
        {
            enemy = GetComponent<Enemy>();
            baseScale = transform.localScale;
            stompsRequired = Mathf.Max(2, stompsRequired);
            BuildArmorVisuals();
            BuildDebrisEffect();
        }

        /// <summary>Devuelve true cuando el componente ha gestionado el pisotón.</summary>
        public bool ReceiveStomp()
        {
            if (enemy == null || enemy.IsDead || PuzzleManager.IsCombatSuppressed) return true;
            if (isRecovering) return true;

            stompsReceived++;
            if (stompsReceived >= stompsRequired)
            {
                debris.Emit(28);
                GameAudioManager.PlayAt(GameAudioManager.Cue.StoneGuardianBreak, transform.position, 1f);
                enemy.Die();
                return true;
            }

            StartCoroutine(StaggerRoutine());
            return true;
        }

        private IEnumerator StaggerRoutine()
        {
            isRecovering = true;
            enemy.SetMovementLocked(true);
            if (crackMarks != null) crackMarks.SetActive(true);
            debris.Emit(14);
            GameAudioManager.PlayAt(GameAudioManager.Cue.StoneGuardianCrack, transform.position, 1f);

            float elapsed = 0f;
            while (elapsed < staggerDuration)
            {
                elapsed += Time.deltaTime;
                float normalized = Mathf.Clamp01(elapsed / staggerDuration);
                float impact = Mathf.Sin(normalized * Mathf.PI);
                transform.localScale = new Vector3(
                    baseScale.x * (1f + impact * 0.12f),
                    baseScale.y * (1f - impact * 0.18f),
                    baseScale.z * (1f + impact * 0.12f));
                yield return null;
            }

            transform.localScale = baseScale;
            enemy.SetMovementLocked(false);
            isRecovering = false;
        }

        private void BuildArmorVisuals()
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            if (shader == null) return;

            stoneAccentMaterial = new Material(shader) { color = new Color(0.22f, 0.23f, 0.22f, 1f) };
            stoneAccentMaterial.SetFloat("_Smoothness", 0.12f);
            crackMaterial = new Material(shader) { color = new Color(0.88f, 0.34f, 0.16f, 1f) };
            crackMaterial.EnableKeyword("_EMISSION");
            crackMaterial.SetColor("_EmissionColor", new Color(0.75f, 0.16f, 0.05f) * 2f);

            CreateArmorPiece("StoneShoulder_Left", new Vector3(-0.52f, 0.65f, 0f), new Vector3(0.38f, 0.32f, 0.55f));
            CreateArmorPiece("StoneShoulder_Right", new Vector3(0.52f, 0.65f, 0f), new Vector3(0.38f, 0.32f, 0.55f));
            CreateArmorPiece("StoneCrown", new Vector3(0f, 1.02f, 0f), new Vector3(0.62f, 0.22f, 0.5f));

            crackMarks = new GameObject("CrackMarks");
            crackMarks.transform.SetParent(transform, false);
            CreateCrack(new Vector3(-0.12f, 0.62f, -0.48f), 28f);
            CreateCrack(new Vector3(0.14f, 0.48f, -0.49f), -32f);
            CreateCrack(new Vector3(0.02f, 0.76f, -0.5f), 4f);
            crackMarks.SetActive(false);
        }

        private void CreateArmorPiece(string name, Vector3 localPosition, Vector3 localScale)
        {
            GameObject piece = GameObject.CreatePrimitive(PrimitiveType.Cube);
            piece.name = name;
            piece.transform.SetParent(transform, false);
            piece.transform.localPosition = localPosition;
            piece.transform.localScale = localScale;
            piece.transform.localRotation = Quaternion.Euler(8f, 12f, 6f);
            Destroy(piece.GetComponent<Collider>());
            piece.GetComponent<Renderer>().sharedMaterial = stoneAccentMaterial;
        }

        private void CreateCrack(Vector3 localPosition, float rotationZ)
        {
            GameObject mark = GameObject.CreatePrimitive(PrimitiveType.Cube);
            mark.name = "Crack";
            mark.transform.SetParent(crackMarks.transform, false);
            mark.transform.localPosition = localPosition;
            mark.transform.localScale = new Vector3(0.055f, 0.38f, 0.035f);
            mark.transform.localRotation = Quaternion.Euler(0f, 0f, rotationZ);
            Destroy(mark.GetComponent<Collider>());
            mark.GetComponent<Renderer>().sharedMaterial = crackMaterial;
        }

        private void BuildDebrisEffect()
        {
            GameObject effectObject = new GameObject("StoneDebris");
            effectObject.transform.SetParent(transform, false);
            effectObject.transform.localPosition = new Vector3(0f, 0.7f, 0f);
            debris = effectObject.AddComponent<ParticleSystem>();
            debris.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            ParticleSystem.MainModule main = debris.main;
            main.loop = false;
            main.duration = 0.7f;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.35f, 0.7f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(1.6f, 3.4f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.07f, 0.16f);
            main.startColor = new ParticleSystem.MinMaxGradient(
                new Color(0.25f, 0.24f, 0.22f), new Color(0.78f, 0.35f, 0.16f));
            main.gravityModifier = 1.1f;
            main.maxParticles = 32;

            ParticleSystem.EmissionModule emission = debris.emission;
            emission.enabled = false;
            ParticleSystem.ShapeModule shape = debris.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.45f;

            Shader particleShader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
            if (particleShader == null) particleShader = Shader.Find("Particles/Standard Unlit");
            if (particleShader != null)
            {
                particleMaterial = new Material(particleShader) { color = Color.white };
                debris.GetComponent<ParticleSystemRenderer>().material = particleMaterial;
            }
        }

        private void OnDisable()
        {
            if (enemy != null) enemy.SetMovementLocked(false);
        }

        private void OnDestroy()
        {
            if (stoneAccentMaterial != null) Destroy(stoneAccentMaterial);
            if (crackMaterial != null) Destroy(crackMaterial);
            if (particleMaterial != null) Destroy(particleMaterial);
        }
    }
}
