using System.Collections.Generic;
using UnityEngine;

namespace MedievalFort.Core
{
    /// <summary>
    /// How a turret picks which enemy to shoot (Strategy pattern). Each rule is its own class,
    /// so the trebuchet's "air first" rule can be added later without touching the turret code.
    /// </summary>
    public interface ITargetingStrategy
    {
        /// <returns>The enemy to shoot, or null when nothing valid is in range.</returns>
        EnemyModel SelectTarget(Vector3 turretPosition, float range, IReadOnlyList<EnemyModel> enemies);
    }
}
