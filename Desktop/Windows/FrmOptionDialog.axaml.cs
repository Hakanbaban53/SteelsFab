using SteelsCAM.CadCam.CAM.Canvases;
using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.DrawingDialogs;
using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using SteelsCAM.Localization;
using SteelsCAM.CadCam.CAM.Parts;

namespace SteelsCAM.Desktop.Windows
{
    internal partial class FrmOptionDialog : Window
    {
        private readonly List<EventHandler> list_0 = [];

        private Mode mode_0;
        internal UcOptionDialog OptionsView { get; }

        public CamCanvas? CamCanvas
        {
            get => OptionsView.CamCanvas;
            set => OptionsView.CamCanvas = value;
        }

        public Mode DialogMode
        {
            get => mode_0;
            set
            {
                mode_0 = value;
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
                list_0.Add(value);
                OptionsView.SettingsChanged += value;
            }
            remove
            {
                _ = list_0.Remove(value);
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
