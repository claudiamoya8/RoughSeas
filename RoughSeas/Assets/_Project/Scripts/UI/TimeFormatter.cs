using UnityEngine;

namespace RoughSeas.UI
{
    /// <summary>
    /// Writes a time in minutes and seconds, such as 4:05.
    /// </summary>
    public static class TimeFormatter
    {
        public static string Format(float time)
        {
            int seconds = Mathf.FloorToInt(time);
            return $"{seconds / 60}:{seconds % 60:00}";
        }
    }
}
