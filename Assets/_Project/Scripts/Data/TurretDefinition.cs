using UnityEngine;

namespace MedievalFort.Data
{
    /// <summary>
    /// One turret type from the GDD's Turrets table (Cannon, Trebuchet, ...), stored as an asset.
    /// </summary>
    [CreateAssetMenu(menuName = "Medieval Fort/Turret Definition", fileName = "Turret_New")]
    public sealed class TurretDefinition : ScriptableObject
    {
        [SerializeField]
        private string displayName = "Turret";

        [SerializeField, Tooltip("Turret prefab (root has a TurretView). Used by the summon system in Week 2.")]
        private GameObject prefab;

        [Header("Combat")]
        [SerializeField, Min(0.01f), Tooltip("Multiplier on base turret damage D0 (GDD: Cannon 1.0, Trebuchet 0.9, ...).")]
        private float damageMultiplier = 1f;

        [SerializeField, Min(0.1f), Tooltip("Range in tiles.")]
        private float range = 3.5f;

        [SerializeField, Min(0.05f), Tooltip("Seconds between shots.")]
        private float fireInterval = 0.6f;

        [Header("Projectile")]
        [SerializeField, Tooltip("Projectile prefab (root has a ProjectileView).")]
        private GameObject projectilePrefab;

        [SerializeField, Min(0.1f), Tooltip("Projectile flight speed in tiles per second.")]
        private float projectileSpeed = 8f;

        public string DisplayName => displayName;

        public GameObject Prefab => prefab;

        public float DamageMultiplier => damageMultiplier;

        public float Range => range;

        public float FireInterval => fireInterval;

        public GameObject ProjectilePrefab => projectilePrefab;

        public float ProjectileSpeed => projectileSpeed;
    }
}
