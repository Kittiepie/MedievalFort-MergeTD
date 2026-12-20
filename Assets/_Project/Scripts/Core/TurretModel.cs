using System;
using System.Collections.Generic;
using UnityEngine;

namespace MedievalFort.Core
{
    /// <summary>
    /// The rules for one deployed turret: its stats, its reload timer, and target choice.
    /// <c>TurretView</c> handles everything visible (aiming the model, spawning cannonballs).
    /// </summary>
    public sealed class TurretModel
    {
        private readonly ITargetingStrategy targeting;
        private float cooldown;

        public TurretModel(Vector3 position, float damage, float range, float fireInterval, ITargetingStrategy targeting)
        {
            if (damage <= 0f || range <= 0f || fireInterval <= 0f)
            {
                throw new ArgumentOutOfRangeException(nameof(damage), "Damage, range and fire interval must all be above 0.");
            }

            this.targeting = targeting ?? throw new ArgumentNullException(nameof(targeting));
            Position = position;
            Damage = damage;
            Range = range;
            FireInterval = fireInterval;
        }

        public Vector3 Position { get; }

        public float Damage { get; }

        /// <summary>Range in tiles (1 tile = 1 world unit).</summary>
        public float Range { get; }

        /// <summary>Seconds between shots.</summary>
        public float FireInterval { get; }

        /// <summary>The enemy the turret is currently aiming at (null when none is in range).</summary>
        public EnemyModel CurrentTarget { get; private set; }

        /// <summary>
        /// Call once per frame. Updates the aim and returns the enemy to fire at this frame,
        /// or null when the turret is reloading or has nothing in range.
        /// </summary>
        public EnemyModel Tick(float deltaTime, IReadOnlyList<EnemyModel> enemies)
        {
            cooldown = Mathf.Max(0f, cooldown - deltaTime);
            CurrentTarget = targeting.SelectTarget(Position, Range, enemies);

            if (CurrentTarget == null || cooldown > 0f)
            {
                return null;
            }

            cooldown = FireInterval;
            return CurrentTarget;
        }
    }
}
