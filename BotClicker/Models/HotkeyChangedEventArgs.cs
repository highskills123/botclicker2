using System;
using BotClicker.Enums;

namespace BotClicker.Models
{
    public class HotkeyChangedEventArgs : EventArgs
    {
        public KeyMapping Hotkey { get; set; }
        public Operation Operation { get; set; }
        public bool IncludeModifiers { get; set; }
    }
}
