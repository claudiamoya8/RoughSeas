using System;
using RoughSeas.Common;
using RoughSeas.Routes;
using UnityEngine;

namespace RoughSeas.Ships
{
    /// <summary>
    /// A ship the player guides to the port of its colour.
    /// </summary>
    public class MerchantShip : Ship, IPoolable, IRouteFollower
    {
        private ShipType type;
        private IslandColor destination;
        private Route route;

        public event Action<MerchantShip> OnDelivered;
        public event Action<MerchantShip, SinkCause> OnSunk;

        public void Setup(ShipType type, IslandColor destination)
        {
            this.type = type;
            this.destination = destination;
        }

        public void Dock()
        {
            OnDelivered?.Invoke(this);
        }

        public void Sink(SinkCause cause)
        {
            OnSunk?.Invoke(this, cause);
        }

        public Vector3 GetPosition()
        {
            return transform.position;
        }

        public IslandColor GetRouteColor()
        {
            return destination;
        }

        public void SetRoute(Route route)
        {
            this.route = route;
        }

        public void OnTakenFromPool()
        {
            route = null;
        }

        public void OnReturnedToPool()
        {
        }
    }
}
