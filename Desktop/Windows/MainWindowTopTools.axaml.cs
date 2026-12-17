using System;
using System.Collections.Generic;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Data;

namespace SteelsCAM.Desktop;

public sealed partial class MainWindowTopTools : UserControl
{
    private readonly CommandToolButton[] menus;
    private readonly List<CommandToolButton> commands = new();
    private readonly Dictionary<string, CommandToolButton> selectedCommands = new(StringComparer.Ordinal);
    private bool desktop = true;
    private bool phone;
    private bool isCam;

    public MainWindowTopTools()
    {
        InitializeComponent();
        menus =
        [
            TopArc, TopShapes, TopEdit, TopText,
            TopCheck, btnToolPath, TopLeadMenu, btnConnectPart,
            btnCommonCuts, btnRemnantTools, btnMicroJoints, TopCutOptions,
            btnLoops, btnBevelOperations, TopCamManagement,
        ];
        foreach (var menu in menus)
        {
            var flyout = (Flyout)menu.Flyout;
            flyout.Content = new ScrollViewer
            {
                Content = flyout.Content,
                HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto
            };
            menu.Flyout.PropertyChanged += (_, args) =>
            {
                if (args.Property == FlyoutBase.IsOpenProperty && menu.Flyout.IsOpen)
                    MenuOpened?.Invoke(menu, EventArgs.Empty);
            };
        }
        TopToolsPopup.Opened += (_, _) => MenuOpened?.Invoke(TopToolsPopup, EventArgs.Empty);
    }

    internal event EventHandler MenuOpened;

    internal void BindCommand(CommandToolButton button, Action<object> action)
    {
        commands.Add(button);
        button.Click += (sender, _) =>
        {
            CloseMenus();
            action(sender);
        };
        if (string.IsNullOrEmpty(button.GroupName))
            return;
        button.IsCheckedChanged += (_, _) =>
        {
            if (button.IsChecked != true)
                return;
            if (selectedCommands.TryGetValue(button.GroupName, out var previous) && previous != button)
                previous.IsChecked = false;
            selectedCommands[button.GroupName] = button;
        };
    }

    internal void ClearSelection(bool cad)
    {
        if (selectedCommands.Remove(cad ? "CAD" : "CAM", out var selected))
            selected.IsChecked = false;
    }

    internal void SetMode(bool cam)
    {
        CloseMenus();
        isCam = cam;
        TopCadTools.IsVisible = !cam;
        grpCamTools.IsVisible = cam;
        RefreshTouchLabels();
    }

    internal void ApplyLayout(bool isDesktop, bool isPhone, double width, double height)
    {
        TopToolsSurface.Width = Math.Min(760, Math.Max(1, width - 12));
        TopToolsScroll.MaxHeight = Math.Max(80, Math.Min(310, height - 120));
        double menuWidth = Math.Max(1, width - 20);
        const double cutDetailsMenuWidth = 320;
        BevelCommands.MaxWidth = Math.Max(1, Math.Min(menuWidth, cutDetailsMenuWidth) - 16);
        foreach (var menu in menus)
        {
            var flyout = (Flyout)menu.Flyout;
            var scroll = (ScrollViewer)flyout.Content;
            scroll.MaxHeight = isDesktop ? double.PositiveInfinity : TopToolsScroll.MaxHeight;
            scroll.MaxWidth = isDesktop ? double.PositiveInfinity
                : menu == btnLoops || menu == btnBevelOperations ? Math.Min(menuWidth, cutDetailsMenuWidth) : menuWidth;
            flyout.OverlayDismissEventPassThrough = isDesktop;
        }
        if (desktop == isDesktop && phone == isPhone)
            return;
        CloseMenus();
        if (desktop != isDesktop)
        {
            (desktop ? TopFullHost : TopPopupHost).Content = null;
            (isDesktop ? TopFullHost : TopPopupHost).Content = TopFullTools;
        }
        desktop = isDesktop;
        phone = isPhone;
        TopTouchStrip.IsVisible = !desktop;
        TopFullTools.Classes.Set("touch-tools", !desktop);
        foreach (var button in commands)
            button.Classes.Set("tall", !desktop);
        foreach (var menu in menus)
            menu.Classes.Set("tall", !desktop);
        RefreshTouchLabels();
    }

    internal void CloseMenus()
    {
        for (int i = menus.Length - 1; i >= 0; i--)
            menus[i].Flyout.Hide();
        TopToolsPopup.IsOpen = false;
    }

    internal void RefreshTouchLabels()
    {
        if (desktop)
            return;
        TopTouchStrip.Children.Clear();
        if (isCam)
        {
            AddTouchCommand(btnAutoToolPah, "TopCutPathGroup", "auto-toolpath").Classes.Add("primary");
            AddTouchMenu(btnCommonCuts, "TopCommon", "commoncutbyselection");
            if (!phone)
            {
                AddTouchMenu(btnConnectPart, "TopConnect", "connect-parts-automatically");
                AddTouchMenu(btnMicroJoints, "TopMicro", "micro-joint");
            }
            AddTouchCommand(btnSimulation, "Simulation", "simulation");
        }
        else
        {
            AddTouchCommand(btnLine, "Line", "line");
            AddTouchCommand(btnRectangle, "Rectangle", "rectangle");
            AddTouchCommand(btnCircle, "Circle", "circle");
            if (!phone)
            {
                AddTouchMenu(TopArc, "Arc", "arc");
                AddTouchCommand(btnTrim, "Trim", "trim");
            }
        }
        var allTools = AddTouchButton("TopAllTools", "setting");
        allTools.Click += (_, _) =>
        {
            bool open = !TopToolsPopup.IsOpen;
            CloseMenus();
            TopToolsPopup.IsOpen = open;
        };
    }

    private CommandToolButton AddTouchCommand(CommandToolButton command, string label, string icon)
    {
        var shortcut = AddTouchButton(label, icon);
        shortcut.Bind(IsEnabledProperty, new Binding(nameof(IsEnabled)) { Source = command });
        shortcut.Click += (_, _) => command.InvokeClick();
        return shortcut;
    }

    private void AddTouchMenu(CommandToolButton menu, string label, string icon)
    {
        var shortcut = AddTouchButton(label, icon);
        shortcut.Bind(IsEnabledProperty, new Binding(nameof(IsEnabled)) { Source = menu });
        shortcut.Click += (_, _) =>
        {
            bool open = !menu.Flyout.IsOpen;
            CloseMenus();
            if (open)
                menu.Flyout.ShowAt(shortcut);
        };
    }

    private CommandToolButton AddTouchButton(string label, string icon)
    {
        string header = Resources.TryGetResource(label, ActualThemeVariant, out var resource)
            ? resource as string ?? label
            : label;
        var button = new CommandToolButton
        {
            Header = header,
            IconName = icon,
            Classes = { "bottom-command" },
            IsMomentary = true
        };
        AutomationProperties.SetName(button, header);
        AutomationProperties.SetAutomationId(button, label + "Shortcut");
        ToolTip.SetTip(button, header);
        TopTouchStrip.Children.Add(button);
        return button;
    }
}
