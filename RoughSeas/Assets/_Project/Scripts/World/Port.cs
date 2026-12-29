using RoughSeas.Common;
using UnityEngine;

namespace RoughSeas.World
{
    /// <summary>
    /// A port of an island. Ships appear at departure ports and are delivered at arrival ports.
    /// </summary>
    public class Port : MonoBehaviour
    {
        [SerializeField] private IslandColor color;
        [SerializeField] private PortKind kind;
        [SerializeField] private Transform spawnPoint;
        [SerializeField] private LayerMask shipLayers;
        [SerializeField] private float clearRadius = 1.5f;

        public IslandColor Color => color;
        public PortKind Kind => kind;
        public Transform SpawnPoint => spawnPoint;

        /// <summary>
        /// Called by the island the port belongs to.
        /// </summary>
        public void SetColor(IslandColor color)
        {
            this.color = color;
        }

        /// <summary>
        /// Whether no ship is blocking the exit.
        /// </summary>
        public bool IsClear()
        {
            // Ship colliders are triggers, so the query has to include them.
            return !Physics.CheckSphere(spawnPoint.position, clearRadius, shipLayers, QueryTriggerInteraction.Collide);
        }
    }
}
