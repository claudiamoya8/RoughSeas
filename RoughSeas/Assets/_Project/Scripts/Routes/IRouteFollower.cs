using RoughSeas.Common;
using UnityEngine;

namespace RoughSeas.Routes
{
    /// <summary>
    /// Anything that can follow a route.
    /// </summary>
    public interface IRouteFollower
    {
        Vector3 GetPosition();
        IslandColor GetRouteColor();

        /// <summary>
        /// Replaces the current route, if there is one.
        /// </summary>
        void SetRoute(Route route);
    }
}
