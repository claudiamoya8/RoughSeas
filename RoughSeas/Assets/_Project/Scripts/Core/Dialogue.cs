using System.Collections.Generic;
using UnityEngine;

namespace RoughSeas.Core
{
    /// <summary>
    /// A conversation of the story. Its texts are written in the Inspector.
    /// </summary>
    [CreateAssetMenu(fileName = "Dialogue_", menuName = "Rough Seas/Dialogue")]
    public class Dialogue : ScriptableObject
    {
        [Tooltip("How long each line stays, in seconds of the match. With 0, it waits for a click.")]
        [SerializeField] private float secondsPerLine;
        [SerializeField] private DialogueLine[] lines;

        public float SecondsPerLine => secondsPerLine;
        public IReadOnlyList<DialogueLine> Lines => lines;
        public bool WaitsForClick => secondsPerLine <= 0f;
    }
}
