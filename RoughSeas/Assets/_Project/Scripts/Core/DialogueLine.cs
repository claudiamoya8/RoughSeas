using System;
using UnityEngine;

namespace RoughSeas.Core
{
    /// <summary>
    /// One line of the story: who speaks and what they say.
    /// </summary>
    [Serializable]
    public struct DialogueLine
    {
        [SerializeField] private string speaker;
        [TextArea]
        [SerializeField] private string text;

        public string Speaker => speaker;
        public string Text => text;
    }
}
