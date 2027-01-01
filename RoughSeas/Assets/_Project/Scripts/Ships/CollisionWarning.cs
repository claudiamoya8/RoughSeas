using UnityEngine;

namespace RoughSeas.Ships
{
    /// <summary>
    /// Highlights a merchant ship when it is about to collide with another one, if nothing changes.
    /// </summary>
    [RequireComponent(typeof(MerchantShip))]
    public class CollisionWarning : MonoBehaviour
    {
        private const int Samples = 6;

        [Tooltip("Seconds of notice before the collision.")]
        [SerializeField] private float warningTime = 1.5f;
        [Tooltip("Ships further away than this cannot collide within the warning time.")]
        [SerializeField] private float searchRadius = 8f;
        [SerializeField] private LayerMask shipLayers;
        [SerializeField] private Renderer highlight;

        private MerchantShip ship;
        private Collider hull;
        private float highlightedUntil;

        private void Awake()
        {
            ship = GetComponent<MerchantShip>();
            hull = GetComponent<Collider>();
        }

        private void OnDisable()
        {
            highlightedUntil = 0f;
            SetHighlighted(false);
        }

        private void FixedUpdate()
        {
            if (IsCollisionClose())
            {
                // When two ships only just touch, some checks miss it, and the ring would blink.
                highlightedUntil = Time.time + warningTime / Samples;
            }

            SetHighlighted(Time.time < highlightedUntil);
        }

        private bool IsCollisionClose()
        {
            Collider[] nearby = Physics.OverlapSphere(transform.position, searchRadius, shipLayers, QueryTriggerInteraction.Collide);
            foreach (Collider otherHull in nearby)
            {
                if (otherHull != hull && otherHull.TryGetComponent(out MerchantShip other) && WillCollide(other, otherHull))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Moves both ships forward in time, as if they kept sailing straight, and checks whether their hulls touch.
        /// </summary>
        private bool WillCollide(MerchantShip other, Collider otherHull)
        {
            for (int i = 1; i <= Samples; i++)
            {
                float time = warningTime * i / Samples;
                Vector3 position = transform.position + ship.GetVelocity() * time;
                Vector3 otherPosition = other.transform.position + other.GetVelocity() * time;
                if (Physics.ComputePenetration(hull, position, transform.rotation, otherHull, otherPosition, other.transform.rotation, out _, out _))
                {
                    return true;
                }
            }

            return false;
        }

        private void SetHighlighted(bool on)
        {
            highlight.enabled = on;
        }
    }
}
