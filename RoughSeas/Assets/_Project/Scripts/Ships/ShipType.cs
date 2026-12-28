using UnityEngine;

namespace RoughSeas.Ships
{
    /// <summary>
    /// What all the ships of one type share. There is one asset per type.
    /// </summary>
    [CreateAssetMenu(fileName = "ShipType_", menuName = "Rough Seas/Ship Type")]
    public class ShipType : ScriptableObject
    {
        [SerializeField] private string displayName;
        [SerializeField] private float speed = 1.5f;
        [Tooltip("Degrees per second.")]
        [SerializeField] private float turnRate = 90f;
        [SerializeField] private float size = 1f;
        [SerializeField] private GameObject model;

        public string DisplayName => displayName;
        public float Speed => speed;
        public float TurnRate => turnRate;
        public float Size => size;
        public GameObject Model => model;
    }
}
