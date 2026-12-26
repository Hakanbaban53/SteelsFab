using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs;
using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using SteelsFab.Localization;
using SteelsFab.CadCam.CAM.Parts;

namespace SteelsFab.Desktop.Windows
{
    internal partial class FrmOptionDialog : Window
    {
        private readonly List<EventHandler> eventHandlers = [];

        private Mode mode;
        internal UcOptionDialog OptionsView { get; }

        public CamCanvas? CamCanvas
        {
            get => OptionsView.CamCanvas;
            set => OptionsView.CamCanvas = value;
        }

        public Mode DialogMode
        {
            get => mode;
            set
            {
                mode = value;
                if (value == Mode.OptionDialog)
                {
                    OptionsView.MakeSheetOptionsDisable();
                }

                if (value == Mode.NewJobDialog)
                {
                    Title = LocalizedText.Get("Wpf.mainwindow.NewJob");
                    OptionsView.IsContinuous = false;
                    OptionsView.IsJobPreparation = true;
                }
            }
        }

        public event EventHandler SettingsChanged
        {
            add
            {
                eventHandlers.Add(value);
                OptionsView.SettingsChanged += value;
            }
            remove
            {
                _ = eventHandlers.Remove(value);
                OptionsView.SettingsChanged -= value;
            }
        }

        public event EventHandler? LanguageChanged;

        public FrmOptionDialog() : this([CommonEnums.OptionDialogTabs.All])
        {
        }

        public FrmOptionDialog(List<CommonEnums.OptionDialogTabs> tabs, List<IPartInfo>? parts = null, bool autosave = false)
            : this(CreateOptions(tabs, parts, autosave), autosave)
        {
        }

        internal FrmOptionDialog(UcOptionDialog options, bool autosave, string titleKey = "Settings")
        {
            InitializeComponent();
            DialogHelper.ApplyDialogResources(this, "mainwindow");
            OptionsView = options;
            options.Margin = new Thickness(7);
            Content = options;
            if (titleKey != "Settings")
            {
                Title = LocalizedText.Get("Wpf.mainwindow." + titleKey);
            }

            if (autosave)
            {
                Width = 1120;
                Height = 720;
                options.WorkspaceLanguageChanged += (sender, args) =>
                {
                    DialogHelper.ApplyLocalizedResources(this, "mainwindow");
                    LanguageChanged?.Invoke(this, args);
                };
            }
            options.CloseWindowHandler += Close;
        }

        internal static UcOptionDialog CreateOptions(List<CommonEnums.OptionDialogTabs> tabs,
            List<IPartInfo>? parts = null, bool autosave = false)
        {
            UcOptionDialog options = new();
            options.LoadTabs(tabs);
            if (autosave)
            {
                options.EnableAutosaveWorkspace();
            }

            if (parts != null)
            {
                options.LoadPartInfo(parts);
            }

            return options;
        }

        private void Window_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape)
            {
                e.Handled = true;
                Close();
            }
        }

        private void SaveOrRevertOnClosing(object? sender, WindowClosingEventArgs e)
        {
            if (!OptionsView.FinishAutosaveWorkspace())
            {
                OptionsView.RevertLanguageSelection();
            }
        }

        private void Window_Closed(object? sender, EventArgs e)
        {
            OptionsView.Dispose();
        }
    }
}
