using MedievalFort.Core;
using UnityEngine;

namespace MedievalFort.Views
{
    /// <summary>
    /// Goes on the root of an enemy prefab. Every frame it copies the model's position onto
    /// the 3D object and turns it to face the walking direction. It never decides anything
    /// itself; the rules live in <see cref="EnemyModel"/>.
    /// </summary>
    public sealed class EnemyView : MonoBehaviour
    {
        [SerializeField, Tooltip("How fast the enemy turns at corners, in degrees per second.")]
        private float turnSpeed = 540f;

        public EnemyModel Model { get; private set; }

        /// <summary>Connects this view to a model and snaps it to the model's start position.</summary>
        public void Bind(EnemyModel model)
        {
            Model = model;
            transform.SetPositionAndRotation(model.Position, Quaternion.LookRotation(model.Direction));
        }

        // LateUpdate runs after every Update, so the spawner has already moved the model this frame.
        private void LateUpdate()
        {
            if (Model == null)
            {
                return;
            }

            transform.position = Model.Position;
            Quaternion facing = Quaternion.LookRotation(Model.Direction);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, facing, turnSpeed * Time.deltaTime);
        }
    }
}
