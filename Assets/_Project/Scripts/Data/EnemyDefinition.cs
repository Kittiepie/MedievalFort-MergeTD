using UnityEngine;

namespace MedievalFort.Data
{
    /// <summary>
    /// One enemy type from the GDD's Enemies table (Zombie, Skeleton, ...), stored as an asset.
    /// Designers tune these numbers in the Inspector; no code changes needed.
    /// </summary>
    [CreateAssetMenu(menuName = "Medieval Fort/Enemy Definition", fileName = "Enemy_New")]
    public sealed class EnemyDefinition : ScriptableObject
    {
        [SerializeField]
        private string displayName = "Enemy";

        [SerializeField, Tooltip("Enemy prefab to spawn. Its root needs an EnemyView component.")]
        private GameObject prefab;

        [SerializeField, Min(0.01f), Tooltip("Multiplier on the level's base enemy HP (GDD: Zombie 1.0, Skeleton 0.7, ...).")]
        private float hpMultiplier = 1f;

        [SerializeField, Min(0.01f), Tooltip("Walking speed in tiles per second.")]
        private float tilesPerSecond = 1f;

        public string DisplayName => displayName;

        public GameObject Prefab => prefab;

        public float HpMultiplier => hpMultiplier;

        public float TilesPerSecond => tilesPerSecond;
    }
}
