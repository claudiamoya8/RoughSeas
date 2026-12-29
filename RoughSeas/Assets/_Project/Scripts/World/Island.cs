using System.Collections.Generic;
using RoughSeas.Common;
using UnityEngine;

namespace RoughSeas.World
{
    /// <summary>
    /// An island of the map. Its colour is chosen only here: it paints the island and passes it on to its ports.
    /// </summary>
    public class Island : MonoBehaviour
    {
        [SerializeField] private IslandColor color;
        [SerializeField] private IslandPalette palette;
        [SerializeField] private List<Port> ports;
        [Tooltip("What is painted with the colour of the island.")]
        [SerializeField] private List<Renderer> coloredParts;

        private void Awake()
        {
            ApplyColor();
        }

        // Shows the colour in the editor too. The palette is still empty when the component has just been added.
        private void OnValidate()
        {
            if (palette != null)
            {
                ApplyColor();
            }
        }

        private void ApplyColor()
        {
            foreach (Port port in ports)
            {
                port.SetColor(color);
            }

            foreach (Renderer part in coloredParts)
            {
                part.sharedMaterial = palette.GetMaterial(color);
            }
        }
    }
}
