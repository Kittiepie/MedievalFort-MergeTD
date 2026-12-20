using System;
using MedievalFort.Core;
using UnityEngine;

namespace MedievalFort.Views
{
    /// <summary>
    /// Goes on the root of a projectile prefab. Flies toward its target and deals the damage on
    /// arrival. If the target dies or reaches the fort first, it finishes at the last known
    /// position without dealing damage. When done, it hands itself back to the turret's pool.
    /// </summary>
    public sealed class ProjectileView : MonoBehaviour
    {
        [SerializeField, Tooltip("Height above the enemy's feet to aim at (roughly its chest).")]
        private float aimHeight = 0.4f;

        [SerializeField, Tooltip("How close counts as a hit, in world units.")]
        private float hitDistance = 0.15f;

        private EnemyModel target;
        private Vector3 aimPoint;
        private float damage;
        private float speed;
        private Action<ProjectileView> onFinished;

        /// <summary>Starts a flight. <paramref name="finished"/> is called once when the flight ends.</summary>
        public void Launch(Vector3 from, EnemyModel enemy, float hitDamage, float flightSpeed, Action<ProjectileView> finished)
        {
            transform.position = from;
            target = enemy;
            damage = hitDamage;
            speed = flightSpeed;
            onFinished = finished;
            aimPoint = enemy.Position + Vector3.up * aimHeight;
        }

        private void Update()
        {
            // Follow the enemy while it is alive; otherwise keep flying to where it was.
            if (target != null && target.IsActive)
            {
                aimPoint = target.Position + Vector3.up * aimHeight;
            }

            transform.position = Vector3.MoveTowards(transform.position, aimPoint, speed * Time.deltaTime);

            if ((transform.position - aimPoint).sqrMagnitude <= hitDistance * hitDistance)
            {
                if (target != null && target.IsActive)
                {
                    target.TakeDamage(damage);
                }

                Finish();
            }
        }

        private void Finish()
        {
            target = null;

            // Clear the callback before calling it, so a pooled projectile can never finish twice.
            Action<ProjectileView> callback = onFinished;
            onFinished = null;
            callback?.Invoke(this);
        }
    }
}
