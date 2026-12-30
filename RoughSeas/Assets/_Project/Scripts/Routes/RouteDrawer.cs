using UnityEngine;
using UnityEngine.InputSystem;

namespace RoughSeas.Routes
{
    /// <summary>
    /// Turns the mouse into routes: press on a ship and drag. The ship already follows the line while it is being drawn.
    /// </summary>
    public class RouteDrawer : MonoBehaviour
    {
        [SerializeField] private InputActionReference drawAction;
        [SerializeField] private InputActionReference pointAction;
        [SerializeField] private Camera mainCamera;
        [SerializeField] private LayerMask shipLayers;
        [Tooltip("How far from a ship a click still selects it.")]
        [SerializeField] private float selectionRadius = 1f;
        [SerializeField] private float pointSpacing = 0.3f;
        [SerializeField] private int smoothing = 2;

        private readonly Plane water = new Plane(Vector3.up, Vector3.zero);

        private IRouteFollower selected;
        private Route route;
        private Vector3 lastPoint;

        private void OnEnable()
        {
            drawAction.action.performed += OnDrawStarted;
            drawAction.action.canceled += OnDrawFinished;
            drawAction.action.Enable();
            pointAction.action.Enable();
        }

        private void OnDisable()
        {
            // Disabling the action while the button is down raises canceled, which finishes the route.
            drawAction.action.Disable();
            pointAction.action.Disable();
            drawAction.action.performed -= OnDrawStarted;
            drawAction.action.canceled -= OnDrawFinished;
        }

        private void Update()
        {
            // The mouse still works on the pause screen, but there it must not draw.
            if (selected == null || Time.timeScale == 0f)
            {
                return;
            }

            Vector3 point = GetWaterPoint();
            if (Vector3.Distance(lastPoint, point) < pointSpacing)
            {
                return;
            }

            if (route == null)
            {
                // Not before the mouse moves, so that a simple click keeps the old route.
                // It starts at the mouse and not at the ship, which may have already sailed past the first points.
                route = new Route(lastPoint);
                selected.SetRoute(route);
            }

            route.AddPoint(point);
            lastPoint = point;
        }

        private void OnDrawStarted(InputAction.CallbackContext context)
        {
            lastPoint = GetWaterPoint();
            selected = FindClosestShip(lastPoint);
        }

        private void OnDrawFinished(InputAction.CallbackContext context)
        {
            route?.Smooth(smoothing);
            route = null;
            selected = null;
        }

        /// <summary>
        /// The ship closest to a point, because there can be several within reach.
        /// </summary>
        private IRouteFollower FindClosestShip(Vector3 point)
        {
            IRouteFollower closest = null;
            float closestDistance = Mathf.Infinity;

            foreach (Collider hull in Physics.OverlapSphere(point, selectionRadius, shipLayers, QueryTriggerInteraction.Collide))
            {
                float distance = Vector3.Distance(point, hull.ClosestPoint(point));
                if (distance < closestDistance && hull.TryGetComponent(out IRouteFollower ship))
                {
                    closest = ship;
                    closestDistance = distance;
                }
            }

            return closest;
        }

        private Vector3 GetWaterPoint()
        {
            Ray ray = mainCamera.ScreenPointToRay(pointAction.action.ReadValue<Vector2>());

            // Above the horizon there is no water to point at.
            return water.Raycast(ray, out float distance) ? ray.GetPoint(distance) : lastPoint;
        }
    }
}
