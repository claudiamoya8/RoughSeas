using System;
using RoughSeas.Common;
using RoughSeas.Routes;
using RoughSeas.World;
using UnityEngine;

namespace RoughSeas.Ships
{
    /// <summary>
    /// A ship the player guides to the port of its colour.
    /// </summary>
    public class MerchantShip : Ship, IPoolable, IRouteFollower
    {
        [SerializeField] private ShipType type;
        [SerializeField] private IslandColor destination;
        [SerializeField] private IslandPalette palette;
        [SerializeField] private RouteView routeView;

        private Route route;
        private GameObject model;

        public event Action<MerchantShip> OnDelivered;
        public event Action<MerchantShip, SinkCause> OnSunk;

        public void Setup(ShipType type, IslandColor destination)
        {
            // A ship from the pool that comes back as the same type keeps its model.
            bool needsModel = model == null || this.type != type;

            this.type = type;
            this.destination = destination;

            if (needsModel)
            {
                ReplaceModel();
            }

            PaintModel();
        }

        public void Dock()
        {
            if (IsAfloat())
            {
                gameObject.SetActive(false);
                OnDelivered?.Invoke(this);
            }
        }

        public void Sink(SinkCause cause)
        {
            if (IsAfloat())
            {
                gameObject.SetActive(false);
                OnSunk?.Invoke(this, cause);
            }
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
            routeView.Show(route, destination);
        }

        public void OnTakenFromPool()
        {
            route = null;
            routeView.Hide();
        }

        public void OnReturnedToPool()
        {
        }

        protected override Vector3 GetDesiredHeading()
        {
            if (route == null)
            {
                return Heading;
            }

            Vector3 nextPoint = route.GetNextPoint(transform.position);
            return route.IsFinished() ? Heading : nextPoint - transform.position;
        }

        protected override float GetTargetSpeed()
        {
            return type.Speed;
        }

        protected override float GetTurnRate()
        {
            return type.TurnRate;
        }

        private void Start()
        {
            // Ships placed by hand in a test scene have not been set up by the factory.
            if (model == null)
            {
                Setup(type, destination);
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.TryGetComponent(out Port port) && IsDestination(port))
            {
                Dock();
            }
            else if (other.TryGetComponent(out Hazard _))
            {
                Sink(SinkCause.Hazard);
            }
            else if (other.TryGetComponent(out MerchantShip _))
            {
                Sink(SinkCause.ShipCollision);
            }
        }

        private bool IsDestination(Port port)
        {
            return port.Kind == PortKind.Arrival && port.Color == destination;
        }

        private bool IsAfloat()
        {
            // Ships can touch two things at the same time, but they only dock or sink once.
            return gameObject.activeSelf;
        }

        private void ReplaceModel()
        {
            if (model != null)
            {
                Destroy(model);
            }

            model = Instantiate(type.Model, transform);
            transform.localScale = Vector3.one * type.Size;
        }

        private void PaintModel()
        {
            foreach (Renderer part in model.GetComponentsInChildren<Renderer>())
            {
                part.sharedMaterial = palette.GetMaterial(destination);
            }
        }
    }
}
