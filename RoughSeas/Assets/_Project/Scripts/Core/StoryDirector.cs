using System;
using UnityEngine;

namespace RoughSeas.Core
{
    /// <summary>
    /// Tells the story: it decides which dialogue is shown and moves from one line to the next.
    /// It knows neither the match nor the screen. The match asks it for a dialogue, and it announces each line with events.
    /// </summary>
    public class StoryDirector : MonoBehaviour
    {
        [SerializeField] private Dialogue intro;
        [SerializeField] private Dialogue victory;
        [SerializeField] private Dialogue defeat;

        private Dialogue current;
        private int lineIndex;
        private float timeLeft;

        public event Action<Dialogue> OnDialogueStarted;
        public event Action<DialogueLine> OnLineChanged;
        public event Action OnDialogueFinished;

        private void Update()
        {
            if (current == null || current.WaitsForClick)
            {
                return;
            }

            // It counts the time of the match, so a line waits during the pause and the closing one stays with the result.
            timeLeft -= Time.deltaTime;
            if (timeLeft <= 0f)
            {
                Next();
            }
        }

        public void PlayIntro()
        {
            Play(intro);
        }

        public void PlayEnding(bool won)
        {
            Play(won ? victory : defeat);
        }

        /// <summary>
        /// Moves to the next line. After the last one, the dialogue ends.
        /// </summary>
        public void Next()
        {
            if (current == null)
            {
                return;
            }

            lineIndex++;
            if (lineIndex >= current.Lines.Count)
            {
                Skip();
                return;
            }

            timeLeft = current.SecondsPerLine;
            OnLineChanged?.Invoke(current.Lines[lineIndex]);
        }

        /// <summary>
        /// Ends the dialogue, whatever line it is on.
        /// </summary>
        public void Skip()
        {
            if (current == null)
            {
                return;
            }

            current = null;
            OnDialogueFinished?.Invoke();
        }

        private void Play(Dialogue dialogue)
        {
            current = dialogue;
            lineIndex = -1;
            OnDialogueStarted?.Invoke(dialogue);
            Next();
        }
    }
}
