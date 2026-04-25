using ClassIsland.Platforms.Abstraction;
using HarmonyLib;
using System.Reflection;

namespace IgnoreWindow.Patchs.Platforms.Services.WindowPlatformService;

[HarmonyPatch]
public class Patch_ForegroundWindowHandle_Getter
{

    public static nint ForegroundWindowHandle { get; set; } = nint.Zero;
    public static event EventHandler? GettingForegroundWindowHandle;

    [HarmonyTargetMethod]
    static MethodBase TargetMethod()
    {
        return AccessTools.PropertyGetter(PlatformServices.WindowPlatformService.GetType(), "ForegroundWindowHandle");
    }

    public static void Postfix(ref nint __result) {
        ForegroundWindowHandle = __result;
        GettingForegroundWindowHandle?.Invoke(null, EventArgs.Empty);
        __result = ForegroundWindowHandle;
    }
}
