using Avalonia.Platform;
using ClassIsland.Platforms.Abstraction;
using ClassIsland.Shared;
using HarmonyLib;
using IgnoreWindow.Abstractions.Services;
using System.Reflection;

namespace IgnoreWindow.Patchs.Platforms.Services.WindowPlatformService;

[HarmonyPatch]
public static class Patch_IsForegroundWindowFullscreen
{

    [HarmonyTargetMethod]
    static MethodBase TargetMethod()
    {
        var type = PlatformServices.WindowPlatformService.GetType();
        return type.GetMethod("IsForegroundWindowFullscreen")!;
    }

    static bool Prefix(ref bool __result, Screen screen) {
        __result = IAppHost.GetService<IWindowPlatformService>().IsForegroundWindowFullscreen(screen);
        return false;
    }
}
