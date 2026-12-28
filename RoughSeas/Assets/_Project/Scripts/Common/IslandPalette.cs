using UnityEngine;

namespace RoughSeas.Common
{
    /// <summary>
    /// The material for each island colour. There is one asset for each kind of thing we paint: ships, routes, islands...
    /// </summary>
    [CreateAssetMenu(fileName = "IslandPalette_", menuName = "Rough Seas/Island Palette")]
    public class IslandPalette : ScriptableObject
    {
        [SerializeField] private Material red;
        [SerializeField] private Material blue;
        [SerializeField] private Material yellow;

        public Material GetMaterial(IslandColor island)
        {
            switch (island)
            {
                case IslandColor.Red:
                    return red;
                case IslandColor.Blue:
                    return blue;
                default:
                    return yellow;
            }
        }
    }
}
