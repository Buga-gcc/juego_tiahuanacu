using System.Collections;
using UnityEngine;
using UnityEngine.Pool;

namespace CoinAdventure3D
{
    /* GUÍA PARA EXPONER
     * Responsabilidad: convierte un Enemy en centinela con detección, línea de visión,
     * anticipación luminosa y disparo de proyectiles reutilizables.
     * Qué modificar: detectionRange amplía alcance; chargeDuration da más/menos reacción;
     * attackCooldown cambia frecuencia; projectileSpeed cambia dificultad; projectileDamage
     * cambia vidas perdidas. CanSeeTarget evita disparar a través de obstáculos.
     */
    /// <summary>
    /// Especializacion de guardián que anuncia y dispara proyectiles de piedra.
    /// Se instala automáticamente en los guardianes con espinas de los niveles existentes.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Enemy))]
    public sealed class RangedSentinel : MonoBehaviour
    {
        [Header("Deteccion")]
        [SerializeField] private float detectionRange = 16f;
        [SerializeField] private float verticalTolerance = 5f;

        [Header("Ataque")]
        [SerializeField] private float attackCooldown = 3f;
        [SerializeField] private float chargeDuration = 0.75f;
        [SerializeField] private float projectileSpeed = 8f;
        [SerializeField] private int projectileDamage = 1;

        private readonly RaycastHit[] sightHits = new RaycastHit[24];
        private Enemy enemy;
        private PlayerHealth target;
        private Transform muzzle;
        private Light chargeLight;
        private Material glowMaterial;
        private IObjectPool<SentinelProjectile> projectilePool;
        private Coroutine attackRoutine;
        private float nextAttackTime;
        private bool shuttingDown;

        private void Awake()
        {
            enemy = GetComponent<Enemy>();
            BuildMuzzle();
            projectilePool = new ObjectPool<SentinelProjectile>(
                CreateProjectile,
                projectile => projectile.gameObject.SetActive(true),
                projectile => projectile.gameObject.SetActive(false),
                projectile =>
                {
                    if (projectile != null) Destroy(projectile.gameObject);
                },
                true, 4, 8);
        }

        private void Start()
        {
            target = FindAnyObjectByType<PlayerHealth>();
            nextAttackTime = Time.time + 1.2f;
        }

        private void Update()
        {
            if (enemy == null || enemy.IsDead || target == null || target.IsDead) return;
            if (PuzzleManager.IsCombatSuppressed)
            {
                CancelAttack();
                return;
            }
            if (attackRoutine != null || Time.time < nextAttackTime) return;
            if (!CanSeeTarget()) return;

            attackRoutine = StartCoroutine(AttackSequence());
        }

        private bool CanSeeTarget()
        {
            Vector3 origin = muzzle.position;
            Vector3 destination = target.transform.position + Vector3.up * 0.75f;
            Vector3 offset = destination - origin;
            if (Mathf.Abs(offset.y) > verticalTolerance || offset.sqrMagnitude > detectionRange * detectionRange)
                return false;

            int hitCount = Physics.RaycastNonAlloc(origin, offset.normalized, sightHits,
                offset.magnitude, ~0, QueryTriggerInteraction.Ignore);
            float closestDistance = float.MaxValue;
            Transform closest = null;

            for (int i = 0; i < hitCount; i++)
            {
                Transform hitTransform = sightHits[i].transform;
                if (hitTransform == transform || hitTransform.IsChildOf(transform)) continue;
                if (sightHits[i].distance >= closestDistance) continue;
                closestDistance = sightHits[i].distance;
                closest = hitTransform;
            }

            return closest != null && closest.GetComponentInParent<PlayerHealth>() == target;
        }

        private IEnumerator AttackSequence()
        {
            enemy.SetMovementLocked(true);
            GameAudioManager.PlayAt(GameAudioManager.Cue.SentinelCharge, muzzle.position, 0.8f);
            float elapsed = 0f;

            while (elapsed < chargeDuration)
            {
                if (target == null || enemy.IsDead || PuzzleManager.IsCombatSuppressed) break;
                elapsed += Time.deltaTime;
                Vector3 flatDirection = target.transform.position - transform.position;
                flatDirection.y = 0f;
                if (flatDirection.sqrMagnitude > 0.01f)
                    transform.rotation = Quaternion.LookRotation(flatDirection.normalized, Vector3.up);

                float normalized = Mathf.Clamp01(elapsed / chargeDuration);
                float pulse = 0.55f + Mathf.Sin(normalized * Mathf.PI * 8f) * 0.2f;
                muzzle.localScale = Vector3.one * Mathf.Lerp(0.22f, 0.5f, normalized + pulse * 0.08f);
                chargeLight.intensity = Mathf.Lerp(0.5f, 4.5f, normalized);
                yield return null;
            }

            if (target != null && !enemy.IsDead && !PuzzleManager.IsCombatSuppressed && CanSeeTarget()) Fire();
            muzzle.localScale = Vector3.one * 0.22f;
            chargeLight.intensity = 0.35f;
            enemy.SetMovementLocked(false);
            nextAttackTime = Time.time + attackCooldown;
            attackRoutine = null;
        }

        private void CancelAttack()
        {
            if (attackRoutine != null)
            {
                StopCoroutine(attackRoutine);
                attackRoutine = null;
            }

            if (muzzle != null) muzzle.localScale = Vector3.one * 0.22f;
            if (chargeLight != null) chargeLight.intensity = 0.35f;
            if (enemy != null) enemy.SetMovementLocked(false);
            nextAttackTime = Mathf.Max(nextAttackTime, Time.time + 1.25f);
        }

        private void Fire()
        {
            Vector3 targetPosition = target.transform.position + Vector3.up * 0.75f;
            Vector3 direction = (targetPosition - muzzle.position).normalized;
            SentinelProjectile projectile = projectilePool.Get();
            projectile.Launch(muzzle.position + direction * 0.65f, direction, projectileSpeed,
                projectileDamage, transform, ReleaseProjectile);
            GameAudioManager.PlayAt(GameAudioManager.Cue.SentinelShoot, muzzle.position, 1f);
            chargeLight.intensity = 6f;
        }

        private SentinelProjectile CreateProjectile()
        {
            GameObject projectileObject = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            projectileObject.name = "SentinelStoneProjectile";
            projectileObject.transform.localScale = Vector3.one * 0.42f;
            SentinelProjectile projectile = projectileObject.AddComponent<SentinelProjectile>();

            Renderer renderer = projectileObject.GetComponent<Renderer>();
            if (glowMaterial != null) renderer.sharedMaterial = glowMaterial;

            TrailRenderer trail = projectileObject.AddComponent<TrailRenderer>();
            trail.time = 0.32f;
            trail.startWidth = 0.22f;
            trail.endWidth = 0f;
            trail.minVertexDistance = 0.08f;
            trail.material = glowMaterial;
            trail.startColor = new Color(0.15f, 0.95f, 0.82f, 0.85f);
            trail.endColor = new Color(0.15f, 0.95f, 0.82f, 0f);
            projectile.SetTrail(trail);
            projectileObject.SetActive(false);
            return projectile;
        }

        private void ReleaseProjectile(SentinelProjectile projectile)
        {
            if (shuttingDown || projectile == null) return;
            projectilePool.Release(projectile);
        }

        private void BuildMuzzle()
        {
            GameObject muzzleObject = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            muzzleObject.name = "SentinelCore";
            muzzleObject.transform.SetParent(transform, false);
            muzzleObject.transform.localPosition = new Vector3(0f, 0.78f, 0.58f);
            muzzleObject.transform.localScale = Vector3.one * 0.22f;
            Destroy(muzzleObject.GetComponent<Collider>());
            muzzle = muzzleObject.transform;

            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            if (shader != null)
            {
                glowMaterial = new Material(shader);
                Color turquoise = new Color(0.08f, 0.8f, 0.72f, 1f);
                glowMaterial.color = turquoise;
                glowMaterial.EnableKeyword("_EMISSION");
                glowMaterial.SetColor("_EmissionColor", turquoise * 3.2f);
                muzzleObject.GetComponent<Renderer>().sharedMaterial = glowMaterial;
            }

            chargeLight = muzzleObject.AddComponent<Light>();
            chargeLight.type = LightType.Point;
            chargeLight.color = new Color(0.12f, 0.9f, 0.8f);
            chargeLight.range = 6f;
            chargeLight.intensity = 0.35f;
            chargeLight.shadows = LightShadows.None;
        }

        private void OnDisable()
        {
            CancelAttack();
        }

        private void OnDestroy()
        {
            shuttingDown = true;
            projectilePool?.Clear();
            if (glowMaterial != null) Destroy(glowMaterial);
        }
    }
}
