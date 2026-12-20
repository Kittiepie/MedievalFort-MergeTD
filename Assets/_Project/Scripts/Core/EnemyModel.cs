using System;
using UnityEngine;

namespace MedievalFort.Core
{
    /// <summary>
    /// The rules for one enemy: health, speed, and how far along the path it has walked.
    /// It knows nothing about 3D models or the scene; <c>EnemyView</c> displays it.
    /// </summary>
    public sealed class EnemyModel
    {
        private readonly WaypointPath path;

        public EnemyModel(WaypointPath path, float maxHp, float speed)
        {
            if (maxHp <= 0f)
            {
                throw new ArgumentOutOfRangeException(nameof(maxHp), "Max HP must be above 0.");
            }

            if (speed <= 0f)
            {
                throw new ArgumentOutOfRangeException(nameof(speed), "Speed must be above 0.");
            }

            this.path = path ?? throw new ArgumentNullException(nameof(path));
            MaxHp = maxHp;
            Hp = maxHp;
            Speed = speed;
        }

        /// <summary>Raised once when HP drops to 0.</summary>
        public event Action<EnemyModel> Died;

        /// <summary>Raised once when the enemy walks into the defense base.</summary>
        public event Action<EnemyModel> ReachedEnd;

        public float MaxHp { get; }

        public float Hp { get; private set; }

        /// <summary>Walking speed in world units per second (1 unit = 1 tile).</summary>
        public float Speed { get; }

        /// <summary>How far the enemy has walked along the path. Turrets target the highest value.</summary>
        public float Distance { get; private set; }

        public bool IsDead => Hp <= 0f;

        public bool HasReachedEnd { get; private set; }

        /// <summary>Still on the battlefield: neither dead nor arrived at the base.</summary>
        public bool IsActive => !IsDead && !HasReachedEnd;

        public Vector3 Position => path.GetPosition(Distance);

        public Vector3 Direction => path.GetDirection(Distance);

        /// <summary>Advances the enemy along the path. Call once per frame with the frame time.</summary>
        public void Tick(float deltaTime)
        {
            if (!IsActive)
            {
                return;
            }

            Distance = Mathf.Min(Distance + Speed * deltaTime, path.Length);
            if (Distance >= path.Length)
            {
                HasReachedEnd = true;
                ReachedEnd?.Invoke(this);
            }
        }

        public void TakeDamage(float amount)
        {
            if (!IsActive || amount <= 0f)
            {
                return;
            }

            Hp = Mathf.Max(0f, Hp - amount);
            if (IsDead)
            {
                Died?.Invoke(this);
            }
        }
    }
}
