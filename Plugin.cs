using ClassIsland.Core;
using ClassIsland.Core.Abstractions;
using ClassIsland.Core.Attributes;
using ClassIsland.Core.Extensions.Registry;
using ClassIsland.Platforms.Abstraction;
using ClassIsland.Shared;
using ClassIsland.Shared.Helpers;
using HarmonyLib;
using IgnoreWindow.Models;
using IgnoreWindow.Platforms.Windows.Services;
using IgnoreWindow.Services;
using IgnoreWindow.Views.SettingPages;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using IWindowPlatformService = IgnoreWindow.Abstractions.Services.IWindowPlatformService;

namespace IgnoreWindow;

[PluginEntrance]
public class Plugin : PluginBase
{
    public override void Initialize(HostBuilderContext context, IServiceCollection services)
    {
        Global.ConfigPath = Path.Combine(PluginConfigFolder, "Settings.json");
        Global.Settings = ConfigureFileHelper.LoadConfig<Settings>(Global.ConfigPath);
        Global.Settings.PropertyChanged += (sender, args) =>
        {
            Global.SaveSettings();
        };

        var harmony = new Harmony("SLIGHTNING.ignorewindow");
        harmony.PatchAll();

        services.AddSingleton<IWindowPlatformService, WindowPlatformService>();
        services.AddSingleton<WindowIgnoreService>();

        services.AddSettingsPage<MainSettingsPage>();

        AppBase.Current.AppStarted += (_, _) =>
        {
            IAppHost.GetService<WindowIgnoreService>();
        };
    }
}
