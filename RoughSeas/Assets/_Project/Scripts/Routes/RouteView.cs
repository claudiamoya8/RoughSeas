using System.Collections.Generic;
using RoughSeas.Common;
using UnityEngine;

namespace RoughSeas.Routes
{
    /// <summary>
    /// Draws on the water what is left of a route, from the ship that follows it.
    /// </summary>
    public class RouteView : MonoBehaviour
    {
        // With points closer than the width of the line, Unity makes it thinner or does not draw it.
        private const float MinSpacing = 0.15f;

        [SerializeField] private LineRenderer line;
        [SerializeField] private IslandPalette palette;
        [Tooltip("How far above the water the line is drawn.")]
        [SerializeField] private float height = 0.08f;

        private Route route;

        public void Show(Route route, IslandColor color)
        {
            this.route = route;
            line.sharedMaterial = palette.GetMaterial(color);
        }

        public void Hide()
        {
            route = null;
            line.positionCount = 0;
        }

        private void LateUpdate()
        {
            if (route == null)
            {
                return;
            }

            List<Vector3> points = GetVisiblePoints();
            line.positionCount = points.Count;
            for (int i = 0; i < points.Count; i++)
            {
                line.SetPosition(i, points[i] + Vector3.up * height);
            }
        }

        private List<Vector3> GetVisiblePoints()
        {
            var points = new List<Vector3> { transform.position };
            foreach (Vector3 point in route.GetRemainingPoints())
            {
                if (Vector3.Distance(points[points.Count - 1], point) >= MinSpacing)
                {
                    points.Add(point);
                }
            }

            return points;
        }
    }
}
