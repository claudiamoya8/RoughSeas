using RoughSeas.Core;
using TMPro;
using UnityEngine;

namespace RoughSeas.UI
{
    /// <summary>
    /// The box where the story is told: who speaks and the current line.
    /// Its buttons call OnNextButton and OnSkipButton from the Inspector.
    /// </summary>
    public class DialogueView : MonoBehaviour
    {
        [SerializeField] private StoryDirector story;

        [Header("Parts of the screen")]
        [Tooltip("What is shown and hidden. It is a child because this object has to stay active to hear the story.")]
        [SerializeField] private GameObject panel;
        [Tooltip("Only shown when the dialogue waits for a click. The rest of the box never gets in the way of the mouse.")]
        [SerializeField] private GameObject[] clickParts;
        [SerializeField] private TMP_Text speakerText;
        [SerializeField] private TMP_Text lineText;

        private void Awake()
        {
            panel.SetActive(false);
        }

        private void OnEnable()
        {
            story.OnDialogueStarted += HandleDialogueStarted;
            story.OnLineChanged += HandleLineChanged;
            story.OnDialogueFinished += HandleDialogueFinished;
        }

        private void OnDisable()
        {
            story.OnDialogueStarted -= HandleDialogueStarted;
            story.OnLineChanged -= HandleLineChanged;
            story.OnDialogueFinished -= HandleDialogueFinished;
        }

        public void OnNextButton()
        {
            story.Next();
        }

        public void OnSkipButton()
        {
            story.Skip();
        }

        private void HandleDialogueStarted(Dialogue dialogue)
        {
            foreach (GameObject part in clickParts)
            {
                part.SetActive(dialogue.WaitsForClick);
            }

            panel.SetActive(true);
        }

        private void HandleLineChanged(DialogueLine line)
        {
            speakerText.text = line.Speaker;
            lineText.text = line.Text;
        }

        private void HandleDialogueFinished()
        {
            panel.SetActive(false);
        }
    }
}
