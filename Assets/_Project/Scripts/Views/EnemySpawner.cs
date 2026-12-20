using System.Collections;
using System.Collections.Generic;
using MedievalFort.Core;
using MedievalFort.Data;
using UnityEngine;
using UnityEngine.Pool;

namespace MedievalFort.Views
{
    /// <summary>
    /// Week 1 test spawner: sends waves of one enemy type down the path, forever.
    /// It creates an <see cref="EnemyModel"/> per enemy, moves all models each frame,
    /// and reuses enemy objects through a pool instead of destroying and re-creating them.
    /// The real wave rules (level scaling, enemy mix, bosses) will replace this later.
    /// </summary>
    public sealed class EnemySpawner : MonoBehaviour
    {
        [Header("Scene")]
        [SerializeField, Tooltip("The Waypoints object.")]
        private WaypointPathSource pathSource;

        [Header("Enemy")]
        [SerializeField]
        private EnemyDefinition enemy;

        [SerializeField, Min(1f), Tooltip("GDD 'H0'. Placeholder until the economy config exists.")]
        private float baseEnemyHp = 30f;

        [Header("Waves")]
        [SerializeField, Min(1)]
        private int enemiesPerWave = 20;

        [SerializeField, Min(0.05f)]
        private float secondsBetweenSpawns = 1f;

        [SerializeField, Min(0f), Tooltip("Pause after a wave is cleared before the next one starts.")]
        private float secondsBetweenWaves = 3f;

        // Two lists kept in step: views (for the pool) and their models (for turrets to read).
        private readonly List<EnemyView> activeEnemies = new List<EnemyView>();
        private readonly List<EnemyModel> activeModels = new List<EnemyModel>();
        private WaypointPath path;
        private ObjectPool<EnemyView> pool;

        /// <summary>Enemies currently on the battlefield. Turrets pick their targets from this list.</summary>
        public IReadOnlyList<EnemyModel> ActiveEnemies => activeModels;

        private void Awake()
        {
            if (pathSource == null || enemy == null || enemy.Prefab == null || enemy.Prefab.GetComponent<EnemyView>() == null)
            {
                Debug.LogError("EnemySpawner: assign Path Source and an Enemy whose prefab has an EnemyView component.", this);
                enabled = false; // Unity then skips Start and Update for this component.
                return;
            }

            path = pathSource.BuildPath();
            pool = new ObjectPool<EnemyView>(
                createFunc: () => Instantiate(enemy.Prefab, transform).GetComponent<EnemyView>(),
                actionOnGet: view => view.gameObject.SetActive(true),
                actionOnRelease: view => view.gameObject.SetActive(false),
                actionOnDestroy: view => Destroy(view.gameObject),
                defaultCapacity: enemiesPerWave);
        }

        // Start can be a coroutine: Unity runs it step by step, pausing at each "yield".
        private IEnumerator Start()
        {
            while (true)
            {
                for (int i = 0; i < enemiesPerWave; i++)
                {
                    SpawnEnemy();
                    yield return new WaitForSeconds(secondsBetweenSpawns);
                }

                yield return new WaitUntil(() => activeEnemies.Count == 0);
                yield return new WaitForSeconds(secondsBetweenWaves);
            }
        }

        private void Update()
        {
            float deltaTime = Time.deltaTime;

            // Loop backwards so removing an enemy doesn't skip the next one.
            for (int i = activeEnemies.Count - 1; i >= 0; i--)
            {
                EnemyView view = activeEnemies[i];
                view.Model.Tick(deltaTime);
                if (view.Model.IsActive)
                {
                    continue;
                }

                if (view.Model.HasReachedEnd)
                {
                    Debug.Log($"{enemy.DisplayName} reached the fort!");
                }

                activeEnemies.RemoveAt(i);
                activeModels.RemoveAt(i);
                pool.Release(view);
            }
        }

        private void SpawnEnemy()
        {
            var model = new EnemyModel(path, baseEnemyHp * enemy.HpMultiplier, enemy.TilesPerSecond);
            EnemyView view = pool.Get();
            view.Bind(model);
            activeEnemies.Add(view);
            activeModels.Add(model);
        }
    }
}
