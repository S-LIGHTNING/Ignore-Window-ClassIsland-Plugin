using Avalonia.Controls;
using Avalonia.Interactivity;
using ClassIsland.Core.Abstractions.Controls;
using ClassIsland.Core.Attributes;
using ClassIsland.Core.Controls.Ruleset;
using ClassIsland.Core.Models.Ruleset;
using ClassIsland.Shared.Helpers;
using IgnoreWindow.Models;

namespace IgnoreWindow.Views.SettingPages;

[SettingsPageInfo("SLIGHTNING.IgnoreWindow.MainSettingsPage", "忽略窗口", "\uF4AB", "\uF4AA")]
public partial class MainSettingsPage : SettingsPageBase
{
    public Settings Settings => Global.Settings!;

    public RulesetControl RulesetControl;

    public MainSettingsPage()
    {
        InitializeComponent();
        RulesetControl = (RulesetControl)this.FindResource("RulesetControl")!;
        DataContext = this;
    }

    private void IgnoreWindowRuleset_OnClick(object sender, RoutedEventArgs e)
    {
        OpenRuleset(Global.Settings!.WindowIgnoreRuleset);
    }

    private void CaptureWindowRuleset_OnClick(object sender, RoutedEventArgs e)
    {
        OpenRuleset(Global.Settings!.WindowCaptureRuleset);
    }

    private void SaveRuleset_OnClick(object sender, RoutedEventArgs e)
    {
        Global.SaveSettings();
    }

    private void OpenRuleset(Ruleset ruleset)
    {
        this.RulesetControl.Ruleset = ruleset;
        OpenDrawer("RulesetControl");
    }
}
