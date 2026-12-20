using System.Collections.Generic;
using UnityEngine;

namespace MedievalFort.Core
{
    /// <summary>
    /// GDD default rule: shoot the enemy furthest along the path that is within range ("first").
    /// It is the enemy closest to reaching the fort, so it is the most dangerous one.
    /// </summary>
    public sealed class FirstTargeting : ITargetingStrategy
    {
        public EnemyModel SelectTarget(Vector3 turretPosition, float range, IReadOnlyList<EnemyModel> enemies)
        {
            EnemyModel best = null;
            float rangeSquared = range * range;

            for (int i = 0; i < enemies.Count; i++)
            {
                EnemyModel enemy = enemies[i];
                if (!enemy.IsActive)
                {
                    continue;
                }

                // Range is measured flat on the ground (X/Z), so height differences don't matter.
                Vector3 offset = enemy.Position - turretPosition;
                offset.y = 0f;
                if (offset.sqrMagnitude > rangeSquared)
                {
                    continue;
                }

                if (best == null || enemy.Distance > best.Distance)
                {
                    best = enemy;
                }
            }

            return best;
        }
    }
}
