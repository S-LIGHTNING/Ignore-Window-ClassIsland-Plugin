using ClassIsland.Core.Abstractions.Services;
using ClassIsland.Platforms.Abstraction;
using ClassIsland.Shared;
using IgnoreWindow.Abstractions.Services;
using Microsoft.Extensions.Logging;
using IgnoreWindow.Patchs.Platforms.Services.WindowPlatformService;

namespace IgnoreWindow.Services;

public class WindowIgnoreService
{
    private readonly ILogger _logger = IAppHost.GetService<ILogger<WindowIgnoreService>>();
    private readonly IWindowPlatformService _windowPlatformService = IAppHost.GetService<IWindowPlatformService>();
    private readonly IRulesetService _rulesetService = IAppHost.GetService<IRulesetService>();

    public WindowIgnoreService() {

        var windowPlatformService = PlatformServices.WindowPlatformService;
        var lastNotIgnoredForegroundWindowHandle = nint.Zero;
        var ignoredForegroundWindowHandle = nint.Zero;

        // 配置保存时触发更新
        Global.SettingsSaved += (_, _) => {
            lastNotIgnoredForegroundWindowHandle = nint.Zero;
            _rulesetService?.NotifyStatusChanged();
        };

        var isTesting = false;
        Patch_ForegroundWindowHandle_Getter.GettingForegroundWindowHandle += (_, _) =>
        {
            if (isTesting)
            {
                Patch_ForegroundWindowHandle_Getter.ForegroundWindowHandle = ignoredForegroundWindowHandle;
                return;
            }
            isTesting = true;

            // 仅在前台窗口改变时重新检测忽略窗口
            if (Patch_ForegroundWindowHandle_Getter.ForegroundWindowHandle != lastNotIgnoredForegroundWindowHandle)
            {
                lastNotIgnoredForegroundWindowHandle = Patch_ForegroundWindowHandle_Getter.ForegroundWindowHandle;
                ignoredForegroundWindowHandle = Patch_ForegroundWindowHandle_Getter.ForegroundWindowHandle;
                if (Global.Settings!.EnableWindowIgnore)
                {
                    _logger.LogTrace("检测忽略窗口");
                    while (
                        ignoredForegroundWindowHandle != nint.Zero &&
                        _rulesetService.IsRulesetSatisfied(Global.Settings!.WindowIgnoreRuleset)
                    )
                    {
                        _logger.LogDebug($"忽略窗口：{windowPlatformService.GetWindowTitle(ignoredForegroundWindowHandle)}");
                        ignoredForegroundWindowHandle = _windowPlatformService.GetZNextWindowHandle(ignoredForegroundWindowHandle);
                    }
                }
            }

            Patch_ForegroundWindowHandle_Getter.ForegroundWindowHandle = ignoredForegroundWindowHandle;
            isTesting = false;
        };
    }
}
