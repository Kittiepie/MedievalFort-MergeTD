using MedievalFort.Core;
using MedievalFort.Data;
using UnityEngine;
using UnityEngine.Pool;

namespace MedievalFort.Views
{
    /// <summary>
    /// Goes on the root of a turret prefab. Each frame it asks its <see cref="TurretModel"/>
    /// whether to fire, turns the weapon toward the target, and launches pooled projectiles.
    /// </summary>
    public sealed class TurretView : MonoBehaviour
    {
        [Header("Setup")]
        [SerializeField]
        private TurretDefinition definition;

        [SerializeField, Tooltip("The EnemySpawner in the scene (the turret asks it which enemies exist).")]
        private EnemySpawner enemySource;

        [SerializeField, Min(0.01f), Tooltip("GDD 'D0'. Placeholder until the economy config exists.")]
        private float baseDamage = 10f;

        [Header("Parts")]
        [SerializeField, Tooltip("The part that turns to face the target (usually holds the weapon model).")]
        private Transform aimPivot;

        [SerializeField, Tooltip("Where projectiles appear (an empty object at the barrel tip).")]
        private Transform muzzle;

        [SerializeField, Tooltip("How fast the weapon turns, in degrees per second.")]
        private float turnSpeed = 360f;

        private TurretModel model;
        private ObjectPool<ProjectileView> projectilePool;

        private void Awake()
        {
            if (definition == null || enemySource == null || definition.ProjectilePrefab == null
                || definition.ProjectilePrefab.GetComponent<ProjectileView>() == null)
            {
                Debug.LogError("TurretView: assign Definition, Enemy Source, and a projectile prefab with a ProjectileView.", this);
                enabled = false;
                return;
            }

            // Projectiles are created at the scene root (no parent) so they never inherit
            // the turret's rotation or scale.
            projectilePool = new ObjectPool<ProjectileView>(
                createFunc: () => Instantiate(definition.ProjectilePrefab).GetComponent<ProjectileView>(),
                actionOnGet: projectile => projectile.gameObject.SetActive(true),
                actionOnRelease: projectile => projectile.gameObject.SetActive(false),
                actionOnDestroy: projectile => Destroy(projectile.gameObject),
                defaultCapacity: 8);
        }

        private void Start()
        {
            model = new TurretModel(
                transform.position,
                baseDamage * definition.DamageMultiplier,
                definition.Range,
                definition.FireInterval,
                new FirstTargeting());
        }

        private void Update()
        {
            EnemyModel fireAt = model.Tick(Time.deltaTime, enemySource.ActiveEnemies);

            if (model.CurrentTarget != null)
            {
                AimAt(model.CurrentTarget.Position);
            }

            if (fireAt != null)
            {
                Vector3 from = muzzle != null ? muzzle.position : transform.position + Vector3.up * 0.5f;
                ProjectileView projectile = projectilePool.Get();
                projectile.Launch(from, fireAt, model.Damage, definition.ProjectileSpeed, projectilePool.Release);
            }
        }

        // Turns only around the vertical axis, so the weapon never tilts into the ground.
        private void AimAt(Vector3 targetPosition)
        {
            if (aimPivot == null)
            {
                return;
            }

            Vector3 direction = targetPosition - aimPivot.position;
            direction.y = 0f;
            if (direction.sqrMagnitude < 0.0001f)
            {
                return;
            }

            Quaternion facing = Quaternion.LookRotation(direction);
            aimPivot.rotation = Quaternion.RotateTowards(aimPivot.rotation, facing, turnSpeed * Time.deltaTime);
        }

        // Draws the range as a circle on the ground when the turret is selected (editor only).
        private void OnDrawGizmosSelected()
        {
            if (definition == null)
            {
                return;
            }

            const int segments = 48;
            Gizmos.color = new Color(1f, 0.5f, 0f);
            Vector3 center = transform.position;
            Vector3 previous = center + new Vector3(definition.Range, 0f, 0f);
            for (int i = 1; i <= segments; i++)
            {
                float angle = i * Mathf.PI * 2f / segments;
                Vector3 next = center + new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * definition.Range;
                Gizmos.DrawLine(previous, next);
                previous = next;
            }
        }
    }
}
