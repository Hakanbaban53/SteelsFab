using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.LogicalTree;
using SteelsFab.Localization;

namespace SteelsFab.Desktop.Windows
{
    internal sealed partial class MainWindowTopTools : UserControl
    {
        private readonly CommandToolButton[] menus;
        private readonly CommandToolButton[] cadCommands;
        private readonly List<CommandToolButton> commands = [];
        private readonly Dictionary<string, CommandToolButton> selectedCommands = new(StringComparer.Ordinal);
        private readonly Dictionary<CommandToolButton, CommandToolButton> commandMenus = [];
        private bool desktop = true;
        private bool phone;

        /// <summary>From this width a touch screen shows the CAD tools in one row; below it they do not fit.</summary>
        internal const double CadRowWidth = 1000;

        private bool cadRow = true;
        private bool isCam;

        internal Func<CommandToolButton, bool>? RepeatedCommandHandler { get; set; }

        public MainWindowTopTools()
        {
            InitializeComponent();
            Resources["CadMeasure.Title"] = LocalizedText.GetRequired("CadMeasure.Title");
            Resources["CadBolt.Title"] = LocalizedText.GetRequired("CadBolt.Title");
            menus =
            [
                TopArc, TopShapes, TopCorner, TopText,
                TopMark, TopCheck, btnToolPath, TopLeadMenu, btnConnectPart,
                btnCommonCuts, btnRemnantTools, btnMicroJoints,
                btnLoops, btnBevelOperations, TopCamManagement,
            ];
            foreach (CommandToolButton menu in menus)
            {
                Flyout? flyout = (Flyout)menu.Flyout!;
                flyout!.Content = new ScrollViewer
                {
                    Content = flyout.Content,
                    HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
                    VerticalScrollBarVisibility = ScrollBarVisibility.Auto
                };
                if (flyout.Content is Control content)
                {
                    foreach (CommandToolButton command in content.GetLogicalDescendants().OfType<CommandToolButton>())
                    {
                        commandMenus[command] = menu;
                    }
                }
                menu.Flyout!.PropertyChanged += (_, args) =>
                {
                    if (args.Property == FlyoutBase.IsOpenProperty && menu.Flyout.IsOpen)
                    {
                        MenuOpened?.Invoke(menu, EventArgs.Empty);
                    }
                };
            }
            cadCommands = [.. TopCadTools.GetLogicalDescendants().OfType<CommandToolButton>()
                .Where(command => command.Classes.Contains("top-command"))];
            PlaceCadTools();
            TopToolsPopup.Opened += (_, _) => MenuOpened?.Invoke(TopToolsPopup, EventArgs.Empty);
        }

        internal event EventHandler? MenuOpened;

        internal void BindCommand(CommandToolButton button, Action<object> action)
        {
            commands.Add(button);
            button.Click += (sender, _) =>
            {
                if (RepeatedCommandHandler?.Invoke(button) == true)
                {
                    button.SkipCheckAfterClick = true;
                    return;
                }
                CloseMenus();
                action(sender!);
            };
            if (string.IsNullOrEmpty(button.GroupName))
            {
                return;
            }

            button.IsCheckedChanged += (_, _) =>
            {
                if (button.IsChecked != true)
                {
                    return;
                }

                if (selectedCommands.TryGetValue(button.GroupName, out CommandToolButton? previous) && previous != button)
                {
                    previous.IsChecked = false;
                    SetMenuActive(previous, false);
                }
                selectedCommands[button.GroupName] = button;
                SetMenuActive(button, true);
            };
        }

        internal void ClearSelection(bool cad)
        {
            if (selectedCommands.Remove(cad ? "CAD" : "CAM", out CommandToolButton? selected))
            {
                selected.IsChecked = false;
                SetMenuActive(selected, false);
            }
        }

        internal void SetMode(bool cam)
        {
            CloseMenus();
            isCam = cam;
            TopCadTools.IsVisible = !cam;
            grpCamTools.IsVisible = cam;
            UpdateStrips();
            RefreshTouchLabels();
        }

        internal void ApplyLayout(bool isDesktop, bool isPhone, double width, double height)
        {
            TopToolsSurface.Width = Math.Min(760, Math.Max(1, width - 12));
            // A phone is tall enough to show the whole list; a cut-off row looks like the end.
            TopToolsScroll.MaxHeight = Math.Max(80, Math.Min(isPhone ? 480 : 310, height - 120));
            double menuWidth = Math.Max(1, width - 20);
            const double cutDetailsMenuWidth = 320;
            BevelCommands.MaxWidth = Math.Max(1, Math.Min(menuWidth, cutDetailsMenuWidth) - 16);
            foreach (CommandToolButton menu in menus)
            {
                Flyout? flyout = (Flyout)menu.Flyout!;
                ScrollViewer? scroll = (ScrollViewer)flyout!.Content!;
                scroll!.MaxHeight = isDesktop ? double.PositiveInfinity : TopToolsScroll.MaxHeight;
                scroll.MaxWidth = isDesktop ? double.PositiveInfinity
                    : menu == btnLoops || menu == btnBevelOperations ? Math.Min(menuWidth, cutDetailsMenuWidth) : menuWidth;
                flyout.OverlayDismissEventPassThrough = isDesktop;
            }
            bool fitsRow = isDesktop || (!isPhone && width >= CadRowWidth);
            if (desktop == isDesktop && phone == isPhone && cadRow == fitsRow)
            {
                return;
            }

            CloseMenus();
            if (desktop != isDesktop)
            {
                (desktop ? TopFullHost : TopPopupHost).Content = null;
                (isDesktop ? TopFullHost : TopPopupHost).Content = TopFullTools;
            }
            desktop = isDesktop;
            phone = isPhone;
            cadRow = fitsRow;
            PlaceCadTools();
            UpdateStrips();
            // Touch screens have the tool path in the bar at the bottom or in the strip, always one tap away.
            btnAutoToolPah.IsVisible = desktop;
            TopFullTools.Classes.Set("touch-tools", !desktop);
            foreach (CommandToolButton button in commands)
            {
                button.Classes.Set("tall", !desktop);
            }

            foreach (CommandToolButton menu in menus)
            {
                menu.Classes.Set("tall", !desktop);
            }

            RefreshTouchLabels();
        }

        /// <summary>The CAD tools stand in one row; screens too narrow for it keep them in a popup.</summary>
        private void PlaceCadTools()
        {
            CadRowHost.Child = null;
            _ = TopFullTools.Children.Remove(TopCadTools);
            if (!cadRow)
            {
                TopFullTools.Children.Add(TopCadTools);
            }
            else
            {
                CadRowHost.Child = TopCadTools;
            }

            foreach (CommandToolButton command in cadCommands)
            {
                command.Classes.Set("top-command", !cadRow);
                command.Classes.Set("cad-tool", cadRow);
            }
        }

        private void UpdateStrips()
        {
            TopTouchStrip.IsVisible = !desktop && (isCam || !cadRow);
            HistoryPlaced?.Invoke(TopTouchStrip.IsVisible);
        }

        internal void CloseMenus()
        {
            for (int i = menus.Length - 1; i >= 0; i--)
            {
                menus[i].Flyout!.Hide();
            }

            TopToolsPopup.IsOpen = false;
        }

        private void SetMenuActive(CommandToolButton command, bool active)
        {
            if (commandMenus.TryGetValue(command, out CommandToolButton? menu))
            {
                menu.SetActive(active);
            }
        }

        /// <summary>Says whether the strip above the drawing has undo and redo, so the side tools need not repeat them.</summary>
        internal event Action<bool>? HistoryPlaced;

        /// <summary>Undo and redo, which belong to the side tools.</summary>
        internal CommandToolButton[] History { get; set; } = [];

        /// <summary>The job commands of the side tools that a phone keeps in this strip.</summary>
        internal CommandToolButton[] PhoneJobCommands { get; set; } = [];

        /// <summary>The drawing file commands of the side tools that a phone keeps in this strip.</summary>
        internal CommandToolButton[] PhoneFileCommands { get; set; } = [];

        internal void RefreshTouchLabels()
        {
            Resources["CadMeasure.Title"] = LocalizedText.GetRequired("CadMeasure.Title");
            Resources["CadBolt.Title"] = LocalizedText.GetRequired("CadBolt.Title");
            TopTouchStrip.Children.Clear();
            if (desktop || (!isCam && cadRow))
            {
                return;
            }

            // Fingers have no Ctrl+Z, so undo and redo stay one tap away; beside the CAD row the left menu has them.
            AddTouchCommands(History);
            if (isCam && phone)
            {
                // Parts, tool path and simulation are in the phone's bottom bar.
                AddTouchCommands(PhoneJobCommands);
            }
            else if (isCam)
            {
                AddTouchCommand(btnAutoToolPah, "TopCutPathGroup", "auto-toolpath");
                AddTouchMenu(btnCommonCuts, "TopCommon", "commoncutbyselection");
                AddTouchMenu(btnConnectPart, "TopConnect", "connect-parts-automatically");
                AddTouchMenu(btnMicroJoints, "TopMicro", "micro-joint");
            }
            else if (phone)
            {
                AddTouchCommands(PhoneFileCommands);
            }
            else
            {
                AddTouchCommands([btnLine, btnRectangle, btnCircle]);
                AddTouchMenu(TopArc, "Arc", "arc");
                AddTouchCommands([btnTrim, btnOffsetShape, btnMeasure]);
            }
            CommandToolButton allTools = isCam && phone
                ? AddTouchButton("TopCamTools", "cut-edge") : AddTouchButton("TopAllTools", "shape-library");
            allTools.Click += (_, _) =>
            {
                bool open = !TopToolsPopup.IsOpen;
                CloseMenus();
                TopToolsPopup.IsOpen = open;
            };
        }

        private void AddTouchCommands(CommandToolButton[] sources)
        {
            foreach (CommandToolButton source in sources)
            {
                AddTouchCommand(source, source.HeaderResourceKey, source.IconName);
            }
        }

        private void AddTouchCommand(CommandToolButton command, string label, string icon)
        {
            CommandToolButton shortcut = AddTouchButton(label, icon);
            _ = shortcut.Bind(IsEnabledProperty, new Binding(nameof(IsEnabled)) { Source = command });
            _ = shortcut.Bind(ToggleButton.IsCheckedProperty, new Binding(nameof(ToggleButton.IsChecked))
            {
                Source = command,
                Mode = BindingMode.OneWay
            });
            shortcut.Click += (_, _) => command.InvokeClick();
        }

        private void AddTouchMenu(CommandToolButton menu, string label, string icon)
        {
            CommandToolButton shortcut = AddTouchButton(label, icon);
            _ = shortcut.Bind(IsEnabledProperty, new Binding(nameof(IsEnabled)) { Source = menu });
            _ = shortcut.Bind(ToggleButton.IsCheckedProperty, new Binding(nameof(CommandToolButton.IsActive))
            {
                Source = menu,
                Mode = BindingMode.OneWay
            });
            shortcut.Click += (_, _) =>
            {
                bool open = !menu.Flyout!.IsOpen;
                CloseMenus();
                if (open)
                {
                    menu.Flyout.ShowAt(shortcut);
                }
            };
        }

        private CommandToolButton AddTouchButton(string label, string icon)
        {
            string? header = Resources.TryGetResource(label, ActualThemeVariant, out object? resource)
                ? resource as string ?? label
                : label;
            CommandToolButton button = new()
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
}
