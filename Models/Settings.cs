using ClassIsland.Core.Controls;
using ClassIsland.Core.Models.Ruleset;
using CommunityToolkit.Mvvm.ComponentModel;
using System.ComponentModel;

namespace IgnoreWindow.Models;

public partial class Settings: ObservableRecipient
{
    [ObservableProperty] private bool _enableWindowIgnore = true;
    [ObservableProperty] private Ruleset _windowIgnoreRuleset = new();
    [ObservableProperty] private bool _enableWindowCapture = false;
    [ObservableProperty] private Ruleset _windowCaptureRuleset = new();
}
