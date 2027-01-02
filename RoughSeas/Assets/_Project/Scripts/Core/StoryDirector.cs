using System;
using RoughSeas.Pirates;
using RoughSeas.Spawning;
using UnityEngine;

namespace RoughSeas.Core
{
    /// <summary>
    /// Tells the story: it decides which dialogue is shown and moves from one line to the next.
    /// The match asks it for the intro and the closing line, and the spawner tells it when the pirate arrives.
    /// It knows neither the match nor the screen: it announces each line with events.
    /// </summary>
    public class StoryDirector : MonoBehaviour
    {
        [SerializeField] private PirateSpawner pirateSpawner;

        [Header("Dialogues")]
        [SerializeField] private Dialogue intro;
        [SerializeField] private Dialogue pirateArrival;
        [SerializeField] private Dialogue victory;
        [SerializeField] private Dialogue defeat;

        private Dialogue current;
        private int lineIndex;
        private float timeLeft;

        public event Action<Dialogue> OnDialogueStarted;
        public event Action<DialogueLine> OnLineChanged;
        public event Action OnDialogueFinished;

        private void OnEnable()
        {
            pirateSpawner.OnPirateSpawned += HandlePirateSpawned;
        }

        private void OnDisable()
        {
            pirateSpawner.OnPirateSpawned -= HandlePirateSpawned;
        }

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

        private void HandlePirateSpawned(PirateShip pirate)
        {
            Play(pirateArrival);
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
