using BotClicker.Enums;

namespace BotClicker.Models
{
    public class AutoClickerSettings
    {
        public int Hours { get; set; }

        public int Minutes { get; set; }

        public int Seconds { get; set; }

        public int Milliseconds { get; set; } = 100;

        public MouseButton SelectedMouseButton { get; set; }

        public MouseAction SelectedMouseAction { get; set; }

        public RepeatMode SelectedRepeatMode { get; set; }

        public LocationMode SelectedLocationMode { get; set; }

        public int PickedXValue { get; set; }

        public int PickedYValue { get; set; }

        public int SelectedTimesToRepeat { get; set; }

        /// <summary>
        /// Random jitter percentage (0–50). When > 0, each click interval is varied by
        /// a random amount within ±JitterPercent% of the base interval, making the
        /// clicking pattern more human-like.
        /// </summary>
        public int JitterPercent { get; set; }
    }
}
