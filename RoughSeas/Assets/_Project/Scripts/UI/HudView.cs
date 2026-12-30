using RoughSeas.Core;
using TMPro;
using UnityEngine;

namespace RoughSeas.UI
{
    /// <summary>
    /// What the player always sees during the match: the scoreboard, the clock and the pause button.
    /// Its button calls OnPauseButton from the Inspector.
    /// </summary>
    public class HudView : MonoBehaviour
    {
        [SerializeField] private GameManager game;
        [SerializeField] private MatchStats stats;
        [SerializeField] private MatchConfig config;

        [Header("Parts of the screen")]
        [SerializeField] private TMP_Text deliveredText;
        [SerializeField] private TMP_Text sunkText;
        [SerializeField] private TMP_Text timeText;

        private void OnEnable()
        {
            stats.OnChanged += HandleStatsChanged;
            HandleStatsChanged(stats);
        }

        private void OnDisable()
        {
            stats.OnChanged -= HandleStatsChanged;
        }

        private void Update()
        {
            timeText.text = TimeFormatter.Format(stats.ElapsedTime);
        }

        public void OnPauseButton()
        {
            game.TogglePause();
        }

        private void HandleStatsChanged(MatchStats changed)
        {
            deliveredText.text = $"{changed.Delivered} / {config.DeliveriesToWin}";
            sunkText.text = $"{changed.Sunk} / {config.SinkingsToLose}";
        }
    }
}
