using System;
using BotClicker.Enums;

namespace BotClicker.Models
{
    public class SystemTrayMenuActionEventArgs : EventArgs
    {
        public SystemTrayMenuAction Action { get; set; }
    }
}
