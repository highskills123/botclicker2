using System.Windows.Input;
using BotClicker.Utils;

namespace BotClicker.Commands
{
    public static class SettingsWindowCommands
    {
        public static readonly RoutedUICommand Save =
            AssemblyUtils.CreateCommand(typeof(SettingsWindowCommands), nameof(Save));

        public static readonly RoutedUICommand Reset =
            AssemblyUtils.CreateCommand(typeof(SettingsWindowCommands), nameof(Reset));
    }
}
