using System.Collections.Generic;
using UnityEngine;

namespace RoughSeas.Routes
{
    /// <summary>
    /// The points a ship still has to go through, in order. The ones it leaves behind are forgotten.
    /// </summary>
    public class Route
    {
        private const float ReachDistance = 0.5f;

        private List<Vector3> points = new List<Vector3>();
        private Vector3 lastPassed;

        public Route(Vector3 start)
        {
            lastPassed = start;
        }

        public void AddPoint(Vector3 point)
        {
            points.Add(point);
        }

        /// <summary>
        /// Rounds the corners with Chaikin's algorithm: each iteration replaces every corner with two softer ones.
        /// </summary>
        public void Smooth(int iterations)
        {
            for (int i = 0; i < iterations; i++)
            {
                points = CutCorners(points);
            }
        }

        /// <summary>
        /// The point to head for from a position. When the route is finished, it is that same position.
        /// </summary>
        public Vector3 GetNextPoint(Vector3 position)
        {
            while (!IsFinished() && HasPassed(points[0], position))
            {
                lastPassed = points[0];
                points.RemoveAt(0);
            }

            return IsFinished() ? position : points[0];
        }

        public List<Vector3> GetRemainingPoints()
        {
            return new List<Vector3>(points);
        }

        public bool IsFinished()
        {
            return points.Count == 0;
        }

        private bool HasPassed(Vector3 point, Vector3 position)
        {
            Vector3 fromPoint = position - point;

            // Ships need room to turn and may miss a point, so leaving it behind also counts.
            return fromPoint.magnitude < ReachDistance || Vector3.Dot(fromPoint, point - lastPassed) > 0f;
        }

        private static List<Vector3> CutCorners(List<Vector3> corners)
        {
            if (corners.Count < 3)
            {
                return corners;
            }

            var softer = new List<Vector3> { corners[0] };
            for (int i = 1; i < corners.Count; i++)
            {
                softer.Add(Vector3.Lerp(corners[i - 1], corners[i], 0.25f));
                softer.Add(Vector3.Lerp(corners[i - 1], corners[i], 0.75f));
            }

            softer.Add(corners[corners.Count - 1]);
            return softer;
        }
    }
}
