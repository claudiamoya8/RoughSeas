using RoughSeas.Core;
using TMPro;
using UnityEngine;

namespace RoughSeas.UI
{
    /// <summary>
    /// The screen shown when the match ends: victory or defeat, the score and what to do next.
    /// Its buttons call OnReplayButton and OnMenuButton from the Inspector.
    /// </summary>
    public class EndScreenView : MonoBehaviour
    {
        [SerializeField] private GameManager game;
        [SerializeField] private Color victoryColor = Color.yellow;
        [SerializeField] private Color defeatColor = Color.red;

        [Header("Parts of the screen")]
        [Tooltip("What is shown and hidden. It is a child because this object has to stay active to hear the end of the match.")]
        [SerializeField] private GameObject panel;
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text scoreText;
        [SerializeField] private TMP_Text deliveredText;
        [SerializeField] private TMP_Text sunkText;
        [SerializeField] private TMP_Text timeText;

        private void Awake()
        {
            panel.SetActive(false);
        }

        private void OnEnable()
        {
            game.OnMatchEnded += HandleMatchEnded;
        }

        private void OnDisable()
        {
            game.OnMatchEnded -= HandleMatchEnded;
        }

        public void OnReplayButton()
        {
            game.Replay();
        }

        public void OnMenuButton()
        {
            game.GoToMainMenu();
        }

        private void HandleMatchEnded(MatchResult result)
        {
            titleText.text = result.Won ? "Victory!" : "Defeat";
            titleText.color = result.Won ? victoryColor : defeatColor;
            scoreText.text = result.Score.ToString();
            deliveredText.text = result.Deliveries.ToString();
            sunkText.text = result.Sinkings.ToString();
            timeText.text = TimeFormatter.Format(result.Time);
            panel.SetActive(true);
        }
    }
}
