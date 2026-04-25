using ClassIsland.Core.Abstractions.Services;
using ClassIsland.Shared;
using ClassIsland.Shared.Helpers;
using IgnoreWindow.Abstractions.Services;
using IgnoreWindow.Models;

namespace IgnoreWindow;

public static class Global
{
    public static string? ConfigPath;
    public static Settings? Settings;
    public static event EventHandler? SettingsSaved;
    public static void SaveSettings()
    {
        ConfigureFileHelper.SaveConfig(ConfigPath!, Settings);
        SettingsSaved?.Invoke(null, EventArgs.Empty);
    }
}
