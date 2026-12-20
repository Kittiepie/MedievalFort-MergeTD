using System;
using MedievalFort.Core;
using NUnit.Framework;
using UnityEngine;

namespace MedievalFort.Tests
{
    public class WaypointPathTests
    {
        // An L-shaped path: 3 units forward (+Z), then 4 units right (+X). Total length 7.
        private static WaypointPath CreateLPath() => new WaypointPath(new[]
        {
            new Vector3(0f, 0f, 0f),
            new Vector3(0f, 0f, 3f),
            new Vector3(4f, 0f, 3f),
        });

        [Test]
        public void Constructor_WithFewerThanTwoWaypoints_Throws()
        {
            Assert.Throws<ArgumentException>(() => new WaypointPath(new[] { Vector3.zero }));
        }

        [Test]
        public void Constructor_WithTwoWaypointsAtSamePosition_Throws()
        {
            Assert.Throws<ArgumentException>(() => new WaypointPath(new[] { Vector3.zero, Vector3.zero, Vector3.one }));
        }

        [Test]
        public void Length_IsSumOfAllSegments()
        {
            Assert.That(CreateLPath().Length, Is.EqualTo(7f).Within(0.0001f));
        }

        [Test]
        public void GetPosition_AtStart_IsFirstWaypoint()
        {
            AssertNear(new Vector3(0f, 0f, 0f), CreateLPath().GetPosition(0f));
        }

        [Test]
        public void GetPosition_PastTheCorner_IsOnSecondSegment()
        {
            // 3 units reach the corner, 2 more go right along X.
            AssertNear(new Vector3(2f, 0f, 3f), CreateLPath().GetPosition(5f));
        }

        [Test]
        public void GetPosition_OutsideThePath_IsClampedToTheEnds()
        {
            WaypointPath path = CreateLPath();
            AssertNear(new Vector3(0f, 0f, 0f), path.GetPosition(-10f));
            AssertNear(new Vector3(4f, 0f, 3f), path.GetPosition(100f));
        }

        [Test]
        public void GetDirection_FollowsTheCurrentSegment()
        {
            WaypointPath path = CreateLPath();
            AssertNear(Vector3.forward, path.GetDirection(1f));
            AssertNear(Vector3.right, path.GetDirection(5f));
        }

        private static void AssertNear(Vector3 expected, Vector3 actual)
        {
            Assert.That(Vector3.Distance(expected, actual), Is.LessThan(0.0001f), $"Expected {expected} but was {actual}");
        }
    }
}
