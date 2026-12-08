using System;
using UnityEngine;

namespace CoinAdventure3D
{
    /* GUÍA PARA EXPONER
     * Responsabilidad: mueve una roca disparada, detecta impacto y vuelve al pool.
     * Qué modificar: el radio del SphereCollider cambia facilidad de impacto; la vida de 4 s
     * limita distancia máxima. FixedUpdate se usa para mantener movimiento ligado a física.
     * No se destruye al impactar: Release permite reutilizarla y reduce asignaciones de memoria.
     */
    /// <summary>Proyectil reutilizable disparado por un centinela.</summary>
    [RequireComponent(typeof(SphereCollider), typeof(Rigidbody))]
    public sealed class SentinelProjectile : MonoBehaviour
    {
        private Vector3 direction;
        private float speed;
        private float remainingLifetime;
        private int damage;
        private Transform owner;
        private Action<SentinelProjectile> releaseAction;
        private Rigidbody projectileBody;
        private TrailRenderer trail;

        private void Awake()
        {
            SphereCollider hitbox = GetComponent<SphereCollider>();
            hitbox.isTrigger = true;
            hitbox.radius = 0.32f;

            projectileBody = GetComponent<Rigidbody>();
            projectileBody.isKinematic = true;
            projectileBody.useGravity = false;
            projectileBody.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
        }

        public void Launch(Vector3 position, Vector3 shotDirection, float shotSpeed,
            int damageAmount, Transform shotOwner, Action<SentinelProjectile> onRelease)
        {
            transform.position = position;
            direction = shotDirection.normalized;
            speed = shotSpeed;
            damage = Mathf.Max(1, damageAmount);
            owner = shotOwner;
            releaseAction = onRelease;
            remainingLifetime = 4f;
            if (trail != null) trail.Clear();
        }

        public void SetTrail(TrailRenderer newTrail)
        {
            trail = newTrail;
        }

        private void FixedUpdate()
        {
            if (PuzzleManager.IsCombatSuppressed)
            {
                Release();
                return;
            }

            if (remainingLifetime <= 0f)
            {
                Release();
                return;
            }

            remainingLifetime -= Time.fixedDeltaTime;
            projectileBody.MovePosition(projectileBody.position + direction * (speed * Time.fixedDeltaTime));
        }

        private void OnTriggerEnter(Collider other)
        {
            if (PuzzleManager.IsCombatSuppressed)
            {
                Release();
                return;
            }

            if (owner != null && (other.transform == owner || other.transform.IsChildOf(owner))) return;

            PlayerHealth player = other.GetComponentInParent<PlayerHealth>();
            if (player != null)
            {
                player.TakeDamage(damage);
                GameAudioManager.PlayAt(GameAudioManager.Cue.SentinelImpact, transform.position, 0.85f);
                Release();
                return;
            }

            if (!other.isTrigger)
            {
                GameAudioManager.PlayAt(GameAudioManager.Cue.SentinelImpact, transform.position, 0.45f);
                Release();
            }
        }

        private void Release()
        {
            if (!gameObject.activeSelf) return;
            releaseAction?.Invoke(this);
        }
    }
}
