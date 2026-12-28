using System.Collections.Generic;
using UnityEngine;

namespace RoughSeas.Routes
{
    /// <summary>
    /// The points a ship still has to go through, in order.
    /// </summary>
    public class Route
    {
        private readonly List<Vector3> points = new List<Vector3>();
        private Vector3 lastPassed;

        public Route(Vector3 start)
        {
            lastPassed = start;
        }

        public void AddPoint(Vector3 point)
        {
            points.Add(point);
        }

        public List<Vector3> GetRemainingPoints()
        {
            return new List<Vector3>(points);
        }

        public bool IsFinished()
        {
            return points.Count == 0;
        }
    }
}
