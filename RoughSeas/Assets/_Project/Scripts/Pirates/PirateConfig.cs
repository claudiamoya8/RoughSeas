using UnityEngine;

namespace RoughSeas.Pirates
{
    /// <summary>
    /// The pirate's numbers. All the pirates that use the same asset sail in the same way.
    /// </summary>
    [CreateAssetMenu(fileName = "PirateConfig", menuName = "Rough Seas/Pirate Config")]
    public class PirateConfig : ScriptableObject
    {
        [Header("Sailing")]
        [Tooltip("The pirate never stops: this is as slow as it gets.")]
        [SerializeField] private float minSpeed = 0.5f;
        [SerializeField] private float maxSpeed = 1.8f;
        [Tooltip("Speed gained or lost per second.")]
        [SerializeField] private float acceleration = 1f;
        [Tooltip("Degrees per second.")]
        [SerializeField] private float turnRate = 90f;

        [Header("Hitting an obstacle")]
        [Tooltip("How fast the obstacle pushes the pirate away.")]
        [SerializeField] private float bounceSpeed = 2.5f;
        [Tooltip("Seconds until the push fades away and the brain takes control again.")]
        [Min(0.1f)]
        [SerializeField] private float bounceTime = 0.5f;

        [Header("Cannon")]
        [Tooltip("It only fires at merchant ships closer than this.")]
        [SerializeField] private float cannonRange = 3f;
        [Tooltip("Seconds between shots.")]
        [SerializeField] private float reloadTime = 3f;
        [Min(0.1f)]
        [SerializeField] private float ballSpeed = 6f;

        public float MinSpeed => minSpeed;
        public float MaxSpeed => maxSpeed;
        public float Acceleration => acceleration;
        public float TurnRate => turnRate;
        public float BounceSpeed => bounceSpeed;
        public float BounceTime => bounceTime;
        public float CannonRange => cannonRange;
        public float ReloadTime => reloadTime;
        public float BallSpeed => ballSpeed;
    }
}
