using ClassIsland.Core.Abstractions.Services;
using ClassIsland.Platforms.Abstraction;
using ClassIsland.Shared;
using IgnoreWindow.Abstractions.Services;
using Microsoft.Extensions.Logging;

namespace IgnoreWindow.Services;

public class WindowIgnoreService
{
    private readonly ILogger _logger = IAppHost.GetService<ILogger<WindowIgnoreService>>();
    private readonly IWindowPlatformService _windowPlatformService = IAppHost.GetService<IWindowPlatformService>();
    private readonly IRulesetService _rulesetService = IAppHost.GetService<IRulesetService>();

    public WindowIgnoreService() {

        _logger.LogDebug("替换平台窗口服务");
        var platformServicesType = typeof(PlatformServices);
        var windowPlatformServiceproperty = platformServicesType.GetProperty("WindowPlatformService")!;
        windowPlatformServiceproperty.SetValue(PlatformServices.WindowPlatformService, _windowPlatformService);

        _windowPlatformService.SetForegroundWindowHandle(-1);
        var isTesting = false;
        _windowPlatformService.GettingForegroundWindowHandle += (_, _) => {
            if (isTesting) return;
            isTesting = true;
            if (_windowPlatformService.ForegroundWindowHandle == -1)
            {
                _windowPlatformService.SetForegroundWindowHandle(_windowPlatformService.GetNotIgnoredForegroundWindowHandle());
                if (Global.Settings!.EnableWindowIgnore)
                {
                    _logger.LogTrace("检测忽略窗口");
                    while (
                        _windowPlatformService.ForegroundWindowHandle != nint.Zero &&
                        _rulesetService.IsRulesetSatisfied(Global.Settings!.WindowIgnoreRuleset)
                    )
                    {
                        _logger.LogDebug($"忽略窗口：{_windowPlatformService.GetWindowTitle(_windowPlatformService.ForegroundWindowHandle)}");
                        _windowPlatformService.SetForegroundWindowHandle(
                            _windowPlatformService.GetZNextWindowHandle(_windowPlatformService.ForegroundWindowHandle)
                        );
                    }
                }
            }
            isTesting = false;
        };

        _rulesetService.StatusUpdated += (_, _) => {
            _logger.LogTrace("置空前台窗口");
            _windowPlatformService.SetForegroundWindowHandle(-1);
        };
    }
}
