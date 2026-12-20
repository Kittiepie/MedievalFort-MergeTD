using System.Collections.Generic;
using MedievalFort.Core;
using UnityEngine;

namespace MedievalFort.Views
{
    /// <summary>
    /// Put this on the "Waypoints" object. It turns the child objects, in Hierarchy order,
    /// into a <see cref="WaypointPath"/>, and draws the route in the Scene view so you can
    /// check the order and direction while editing.
    /// </summary>
    public sealed class WaypointPathSource : MonoBehaviour
    {
        [SerializeField, Tooltip("Color of the route lines in the Scene view (editor only).")]
        private Color gizmoColor = Color.yellow;

        /// <summary>Reads the children's current world positions into a new path.</summary>
        public WaypointPath BuildPath()
        {
            var positions = new List<Vector3>(transform.childCount);
            foreach (Transform child in transform)
            {
                positions.Add(child.position);
            }

            return new WaypointPath(positions);
        }

        // Unity calls this in the editor to draw helper graphics; it never runs in a build.
        private void OnDrawGizmos()
        {
            if (transform.childCount < 2)
            {
                return;
            }

            Gizmos.color = gizmoColor;
            for (int i = 0; i < transform.childCount - 1; i++)
            {
                Vector3 from = transform.GetChild(i).position;
                Vector3 to = transform.GetChild(i + 1).position;
                Gizmos.DrawLine(from, to);
                DrawArrowHead((from + to) * 0.5f, to - from);
            }
        }

        // A small "V" in the middle of each segment pointing the way enemies walk.
        private static void DrawArrowHead(Vector3 tip, Vector3 direction)
        {
            if (direction.sqrMagnitude < 0.0001f)
            {
                return;
            }

            Vector3 back = -direction.normalized * 0.35f;
            Gizmos.DrawLine(tip, tip + Quaternion.Euler(0f, 30f, 0f) * back);
            Gizmos.DrawLine(tip, tip + Quaternion.Euler(0f, -30f, 0f) * back);
        }
    }
}
