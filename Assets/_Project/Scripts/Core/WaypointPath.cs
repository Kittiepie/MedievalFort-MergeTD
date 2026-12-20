using System;
using System.Collections.Generic;
using UnityEngine;

namespace MedievalFort.Core
{
    /// <summary>
    /// The route enemies walk: a chain of straight segments between waypoints.
    /// Enemies don't store their position directly; they store how far they have
    /// walked ("distance") and ask the path where that puts them. This makes
    /// "who is furthest along?" (turret targeting) a simple number comparison.
    /// Plain C# with no scene references, so it can be unit tested.
    /// </summary>
    public sealed class WaypointPath
    {
        private readonly Vector3[] points;

        // cumulative[i] = distance from the start of the path to points[i].
        private readonly float[] cumulative;

        public WaypointPath(IReadOnlyList<Vector3> waypoints)
        {
            if (waypoints == null || waypoints.Count < 2)
            {
                throw new ArgumentException("A path needs at least 2 waypoints.", nameof(waypoints));
            }

            points = new Vector3[waypoints.Count];
            cumulative = new float[waypoints.Count];

            for (int i = 0; i < waypoints.Count; i++)
            {
                points[i] = waypoints[i];
                if (i == 0)
                {
                    continue;
                }

                float segmentLength = Vector3.Distance(points[i - 1], points[i]);
                if (segmentLength < 0.0001f)
                {
                    // Two waypoints on the same spot is almost always a placement mistake
                    // (e.g. a duplicated waypoint that was never moved), so fail loudly.
                    throw new ArgumentException($"Waypoints {i - 1} and {i} are at the same position.", nameof(waypoints));
                }

                cumulative[i] = cumulative[i - 1] + segmentLength;
            }
        }

        public int WaypointCount => points.Length;

        public Vector3 this[int index] => points[index];

        /// <summary>Total walking distance from the first to the last waypoint.</summary>
        public float Length => cumulative[cumulative.Length - 1];

        /// <summary>World position after walking <paramref name="distance"/> along the path (clamped to the ends).</summary>
        public Vector3 GetPosition(float distance)
        {
            distance = Mathf.Clamp(distance, 0f, Length);
            int segment = FindSegment(distance);
            float segmentStart = cumulative[segment];
            float segmentLength = cumulative[segment + 1] - segmentStart;
            float t = (distance - segmentStart) / segmentLength;
            return Vector3.Lerp(points[segment], points[segment + 1], t);
        }

        /// <summary>Normalized walking direction at <paramref name="distance"/>, used to turn enemies to face where they go.</summary>
        public Vector3 GetDirection(float distance)
        {
            distance = Mathf.Clamp(distance, 0f, Length);
            int segment = FindSegment(distance);
            return (points[segment + 1] - points[segment]).normalized;
        }

        // Returns i so that the distance lies on the segment from points[i] to points[i + 1].
        // Paths have around ten waypoints, so a simple loop is fast enough.
        private int FindSegment(float distance)
        {
            for (int i = 0; i < cumulative.Length - 2; i++)
            {
                if (distance < cumulative[i + 1])
                {
                    return i;
                }
            }

            return cumulative.Length - 2;
        }
    }
}
