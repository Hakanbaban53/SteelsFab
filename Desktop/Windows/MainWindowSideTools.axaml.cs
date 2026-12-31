using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.LogicalTree;
using Avalonia.Markup.Xaml.MarkupExtensions;

namespace SteelsFab.Desktop.Windows
{
    internal sealed partial class MainWindowSideTools : UserControl
    {
        private readonly CommandToolButton[] menus;
        private readonly (CommandToolButton Tool, Panel Origin, int Index, ContentControl Slot)[] bottomCommands;
        private readonly List<CommandToolButton> commands = [];
        private readonly Dictionary<CommandToolButton, CommandToolButton> commandMenus = [];
        private CommandToolButton? selectedCommand;
        private bool phone;
        private bool camBar;
        private bool camMode;
        private bool addPartOnRail = true;
        private bool exportOnRail = true;
        private CommandToolButton[] phoneDrawTools = [];
        private bool desktop = true;
        private bool desktopCompact;
        private bool? tabletCompact;
        private bool applyingLayout;

        internal Func<CommandToolButton, bool>? RepeatedCommandHandler { get; set; }

        public MainWindowSideTools()
        {
            InitializeComponent();
            SetActionText(SendDrawingToCam, "Workspace.SendToCam");
            SetActionText(ExportGCode, "Cam.Export");
            SetActionText(BottomToolPath, "Cam.ToolPath");
            SelectionHint.Text = Localization.LocalizedText.Get("Cam.SelectFirstHint");
            SetActionText(ApplyCadCorrection, "Workspace.ApplyCorrection");
            SetActionText(CancelCadCorrection, "Workspace.CancelCorrection");
            menus = [LeftFileActions, LeftRotateCam, LeftMirrorCam, LeftDimensions, LeftCutEdge, BottomMore];
            foreach (CommandToolButton menu in menus)
            {
                if (menu.Flyout is Flyout flyout && flyout.Content is Control content)
                {
                    foreach (CommandToolButton command in content.GetLogicalDescendants().OfType<CommandToolButton>())
                    {
                        commandMenus[command] = menu;
                    }
                }
            }
            bottomCommands =
            [
                RememberPlacement(qabtnSelectShape, BottomSelect)
            ];
            LeftToolsCompact.IsCheckedChanged += (_, _) =>
            {
                if (applyingLayout)
                {
                    return;
                }

                if (desktop)
                {
                    desktopCompact = LeftToolsCompact.IsChecked == true;
                }
                else
                {
                    tabletCompact = LeftToolsCompact.IsChecked == true;
                }

                UpdateRailWidth();
            };
            foreach (CommandToolButton menu in menus)
            {
                menu.Flyout!.PropertyChanged += (_, args) =>
                {
                    if (args.Property == FlyoutBase.IsOpenProperty && menu.Flyout.IsOpen)
                    {
                        MenuOpened?.Invoke(menu, EventArgs.Empty);
                    }
                };
            }
        }

        internal event EventHandler? MenuOpened;

        internal void BindCommand(CommandToolButton button, Action<object> action, bool closeMenus = true)
        {
            commands.Add(button);
            button.Click += (sender, _) =>
            {
                if (RepeatedCommandHandler?.Invoke(button) == true)
                {
                    button.SkipCheckAfterClick = true;
                    return;
                }
                if (closeMenus)
                {
                    CloseMenus();
                }

                action(sender!);
            };
            button.IsCheckedChanged += (_, _) =>
            {
                if (button.IsChecked != true || button == selectedCommand)
                {
                    return;
                }

                CommandToolButton? previous = selectedCommand;
                selectedCommand = button;
                if (previous != null)
                {
                    previous.IsChecked = false;
                    SetMenuActive(previous, false);
                }
                SetMenuActive(button, true);
            };
        }

        private static void SetActionText(CommandToolButton button, string key)
        {
            string? text = Localization.LocalizedText.Get(key);
            button.Header = text!;
            Avalonia.Automation.AutomationProperties.SetName(button, text);
        }

        internal void ClearSelection()
        {
            if (selectedCommand != null)
            {
                selectedCommand.IsChecked = false;
                SetMenuActive(selectedCommand, false);
            }
            selectedCommand = null;
        }

        internal void ShowSelectionHint(bool show)
        {
            SelectionHint.IsVisible = show && phone;
        }

        /// <summary>The rail offers Export only when the CAM panel's own button is not on screen.</summary>
        internal void ShowExport(bool onRail)
        {
            exportOnRail = onRail;
            ExportGCode.IsVisible = camMode && onRail;
        }

        internal void SetMode(bool isCam, bool pipeCam)
        {
            CloseMenus();
            SendDrawingToCam.IsVisible = qabtnSaveAs.IsVisible = qabtnRotateWithAngleCAD.IsVisible = qabtnVMirrorCad.IsVisible = !isCam;
            camMode = isCam;
            ShowExport(exportOnRail);
            LeftRotateCam.IsVisible = LeftMirrorCam.IsVisible =
                LeftNestingTools.IsVisible = LeftCuttingTools.IsVisible = isCam;
            // On phones the CAM bar leads with the job steps; moving and rotating sit in the selection bar.
            camBar = isCam && !pipeCam;
            BottomAddPart.IsVisible = BottomToolPath.IsVisible = BottomSimulation.IsVisible = camBar;
            foreach (CommandToolButton tool in phoneDrawTools)
            {
                tool.IsVisible = !isCam;
            }
            if (phone)
            {
                PlaceBottomCommands();
                UpdateRailWidth();
            }
            ShowBarCommandsOnce();
            btnAutonestRemaningShape.IsVisible = btnTextMarkCam.IsVisible = isCam && !pipeCam;
            // The CAD tools have Mark with its options.
            qabtnMark.IsVisible = isCam;
            LeftToolScroll.Offset = default;
        }

        /// <summary>
        /// A phone keeps these in the bars above and below the drawing, so its tool list does not repeat them. The file commands
        /// are all in the bar above.
        /// </summary>
        private void ShowBarCommandsOnce()
        {
            FirstToolGroup.IsVisible = !phone;
            qabtnNew.IsVisible = !camMode;
            btnNewJob.IsVisible = camMode;
            btnAddPart.IsVisible = addPartOnRail && !(phone && camBar);
        }

        internal void ShowHistory(bool above)
        {
            LeftHistoryGrid.IsVisible = !above;
        }

        /// <summary>Offers Add Part here unless an open panel beside the sheet has it already.</summary>
        internal void ShowAddPart(bool onRail)
        {
            addPartOnRail = onRail;
            ShowBarCommandsOnce();
        }

        internal void ApplyLayout(bool isDesktop, bool isPhone, double width, double height)
        {
            BottomPopupHost.Width = Math.Min(420, Math.Max(1, width - 16));
            BottomPopupHost.MaxHeight = Math.Max(85, Math.Min(600, height - 146));
            if (desktop == isDesktop && phone == isPhone)
            {
                return;
            }

            CloseMenus();
            bool moveButtons = phone != isPhone;
            desktop = isDesktop;
            phone = isPhone;
            if (moveButtons)
            {
                PlaceBottomCommands();
                PlaceFileCommands();
                ShowBarCommandsOnce();
            }

            foreach (CommandToolButton command in commands)
            {
                command.Classes.Set("tall", !desktop);
            }

            foreach (CommandToolButton menu in menus)
            {
                menu.Classes.Set("tall", !desktop);
            }

            applyingLayout = true;
            try
            {
                LeftToolsCompact.IsVisible = !phone;
                LeftToolsCompact.Classes.Set("tall", !desktop);
                FirstToolGroup.Classes.Set("led", !phone);
                FirstToolGroup.Classes.Set("tall", !desktop);
                // Tooltips do not help fingers, so a wide Android screen starts with the labels showing.
                bool roomForLabels = width >= 900 && Application.Current?.ApplicationLifetime is IActivityApplicationLifetime;
                LeftToolsCompact.IsChecked = !phone && (desktop ? desktopCompact : tabletCompact ?? !roomForLabels);
            }
            finally
            {
                applyingLayout = false;
            }
            UpdateRailWidth();
        }

        private void UpdateRailWidth()
        {
            bool compact = LeftToolsCompact.IsChecked == true;
            gridButtonGalleryContainer.Width = phone ? double.NaN : compact ? 54 : 156;
            foreach (ToolGroupPanel group in gridButtonGalleryContainer.GetLogicalDescendants().OfType<ToolGroupPanel>())
            {
                group.Columns = phone ? 4 : 1;
                foreach (CommandToolButton tool in group.Children.OfType<CommandToolButton>()
                             .Concat(group.Children.OfType<UniformGrid>().SelectMany(grid => grid.Children.OfType<CommandToolButton>())))
                {
                    tool.Classes.Set("bottom-command", phone);
                    tool.Classes.Set("tile", phone);
                }
            }
            LeftHistoryGrid.Columns = compact ? 1 : 2;
        }

        private static (CommandToolButton, Panel, int, ContentControl) RememberPlacement(CommandToolButton tool, ContentControl slot)
        {
            Panel? parent = (Panel)tool.Parent!;
            return (tool, parent, parent!.Children.IndexOf(tool), slot);
        }

        /// <summary>Adds the phone's CAD drawing tools to its bottom bar, next to selection.</summary>
        internal void AddPhoneDrawTools(params CommandToolButton[] sources)
        {
            phoneDrawTools = [.. sources.Select(Mirror)];
            for (int i = 0; i < phoneDrawTools.Length; i++)
            {
                BottomBar.Children.Insert(i + 1, phoneDrawTools[i]);
            }
        }

        /// <summary>A button that presses <paramref name="source"/>, so a command behaves the same from either place.</summary>
        internal static CommandToolButton Mirror(CommandToolButton source)
        {
            CommandToolButton button = new() { Name = $"rail_{source.Name}", Classes = { "bottom-command", "tall" }, IsMomentary = true };
            // By key, because a button that waits inside a closed menu has not resolved its own header yet.
            _ = button.Bind(CommandToolButton.HeaderProperty, new DynamicResourceExtension(source.HeaderResourceKey));
            _ = button.Bind(CommandToolButton.IconNameProperty, source.GetObservable(CommandToolButton.IconNameProperty));
            _ = button.Bind(ToolTip.TipProperty, button.GetObservable(CommandToolButton.HeaderProperty));
            _ = button.Bind(ToggleButton.IsCheckedProperty, source.GetObservable(ToggleButton.IsCheckedProperty), BindingPriority.Style);
            _ = button.Bind(IsEnabledProperty, source.GetObservable(IsEnabledProperty));
            button.Click += (_, _) => source.InvokeClick();
            return button;
        }

        /// <summary>Puts selection in the phone's bottom bar.</summary>
        private void PlaceBottomCommands()
        {
            foreach ((CommandToolButton tool, Panel origin, int index, ContentControl slot) in bottomCommands)
            {
                if (ReferenceEquals(slot.Content, tool))
                {
                    slot.Content = null;
                    origin.Children.Insert(index, tool);
                }
            }

            foreach ((CommandToolButton tool, Panel origin, _, ContentControl slot) in bottomCommands)
            {
                if (phone)
                {
                    _ = origin.Children.Remove(tool);
                    slot.Content = tool;
                }

                tool.Classes.Set("bottom-command", phone);
                if (tool.Flyout is PopupFlyoutBase flyout)
                {
                    flyout.Placement = phone ? PlacementMode.Top : PlacementMode.RightEdgeAlignedTop;
                }
            }

            LeftRailContent.Content = null;
            BottomPopupHost.Content = null;
            if (phone)
            {
                BottomPopupHost.Content = gridButtonGalleryContainer;
            }
            else
            {
                LeftRailContent.Content = gridButtonGalleryContainer;
            }

            LeftRailContent.IsVisible = !phone;
            BottomTools.IsVisible = phone;
        }

        /// <summary>A phone opens every file command from one menu in the bar above the drawing.</summary>
        private void PlaceFileCommands()
        {
            Panel rail = (Panel)LeftFileActions.Parent!;
            _ = ((Panel)qabtnOpen.Parent!).Children.Remove(qabtnOpen);
            if (phone)
            {
                FileMenu.Children.Insert(0, qabtnOpen);
            }
            else
            {
                rail.Children.Insert(rail.Children.IndexOf(qabtnSave), qabtnOpen);
            }

            Flyout menu = (Flyout)LeftFileActions.Flyout!;
            menu.Placement = phone ? PlacementMode.BottomEdgeAlignedRight : PlacementMode.RightEdgeAlignedTop;
            // A second tap on the button closes the menu instead of opening it again.
            menu.OverlayDismissEventPassThrough = !phone;
        }

        internal void CloseMenus()
        {
            foreach (CommandToolButton menu in menus)
            {
                menu.Flyout!.Hide();
            }
        }

        private void SetMenuActive(CommandToolButton command, bool active)
        {
            if (commandMenus.TryGetValue(command, out CommandToolButton? menu))
            {
                menu.SetActive(active);
            }
        }
    }

    internal sealed class CommandToolButton : ToggleButton
    {
        public static readonly StyledProperty<string> HeaderProperty =
            AvaloniaProperty.Register<CommandToolButton, string>(nameof(Header));

        public static readonly StyledProperty<string> IconNameProperty =
            AvaloniaProperty.Register<CommandToolButton, string>(nameof(IconName));

        public static readonly StyledProperty<bool> IsActiveProperty =
            AvaloniaProperty.Register<CommandToolButton, bool>(nameof(IsActive));

        public string Header
        {
            get => GetValue(HeaderProperty);
            set => SetValue(HeaderProperty, value);
        }

        public string IconName
        {
            get => GetValue(IconNameProperty);
            set => SetValue(IconNameProperty, value);
        }

        public bool IsActive
        {
            get => GetValue(IsActiveProperty);
            set => SetValue(IsActiveProperty, value);
        }

        internal void SetActive(bool active)
        {
            Classes.Set("active", active);
            SetCurrentValue(IsActiveProperty, active);
        }

        public string HeaderResourceKey { get; set; } = null!;
        public string GroupName { get; set; } = null!;
        public bool IsMomentary { get; set; }
        internal bool SkipCheckAfterClick { get; set; }

        protected override void Toggle()
        {
        }

        protected override void OnClick()
        {
            base.OnClick();
            bool skipCheck = SkipCheckAfterClick;
            SkipCheckAfterClick = false;
            if (!IsMomentary && !skipCheck)
            {
                SetCurrentValue(IsCheckedProperty, true);
            }
        }

        internal void InvokeClick()
        {
            OnClick();
        }
    }
}
