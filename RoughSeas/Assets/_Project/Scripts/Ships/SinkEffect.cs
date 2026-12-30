using UnityEngine;

namespace RoughSeas.Ships
{
    /// <summary>
    /// Shows an explosion where a merchant ship sinks.
    /// </summary>
    [RequireComponent(typeof(MerchantShip))]
    public class SinkEffect : MonoBehaviour
    {
        [SerializeField] private ParticleSystem explosionPrefab;

        private MerchantShip ship;

        private void Awake()
        {
            // Not in OnEnable: the ship is already deactivated when it raises the event.
            ship = GetComponent<MerchantShip>();
            ship.OnSunk += HandleSunk;
        }

        private void OnDestroy()
        {
            ship.OnSunk -= HandleSunk;
        }

        private void HandleSunk(MerchantShip ship, SinkCause cause)
        {
            // The explosion stays in the water while the ship goes back to the pool, and destroys itself when it ends.
            Instantiate(explosionPrefab, transform.position, Quaternion.identity);
        }
    }
}
