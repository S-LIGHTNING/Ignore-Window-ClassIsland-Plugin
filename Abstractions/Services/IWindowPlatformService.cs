using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IgnoreWindow.Abstractions.Services;

public interface IWindowPlatformService : ClassIsland.Platforms.Abstraction.Services.IWindowPlatformService
{
    event EventHandler? GettingForegroundWindowHandle;

    nint GetNotIgnoredForegroundWindowHandle();

    nint GetZNextWindowHandle(nint handle);

    void SetForegroundWindowHandle(nint handle);
}
