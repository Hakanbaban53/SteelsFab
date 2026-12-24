using SteelsCAM.CadCam.CAM.Canvases;
using SteelsCAM.CadCam.CAM.DrawingDialogs;
using SteelsCAM.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace SteelsCAM.Desktop
{
    internal partial class FrmPipeOptionDialog : Window
    {
        private readonly List<EventHandler> list_0 = [];

        [field: CompilerGenerated]
        public CamCanvas CamCanvas
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public Mode DialogMode
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public event EventHandler SettingsChanged
        {
            add
            {
                list_0.Add(value);
                ucPipesOptionDialog.SettingsChanged += value;
            }
            remove
            {
                _ = list_0.Remove(value);
                ucPipesOptionDialog.SettingsChanged -= value;
            }
        }

        public FrmPipeOptionDialog() : this(
        [
            CommonEnums.PipeOptionDialogTabs.PipeSheetSize,
            CommonEnums.PipeOptionDialogTabs.PipeSheetMargins,
            CommonEnums.PipeOptionDialogTabs.PipeCuttingPathStrategy
        ])
        {
        }

        public FrmPipeOptionDialog(List<CommonEnums.PipeOptionDialogTabs> list_1)
        {
            InitializeComponent();
            DialogHelper.ApplyDialogResources(this, "mainwindow");
            ucPipesOptionDialog.LoadTabs(list_1);
            UcPipeOptionDialog ucPipeOptionDialog = ucPipesOptionDialog;
            ucPipeOptionDialog.CloseWindowHandler = (UcPipeOptionDialog.CloseWindowDelegate)Delegate.Combine(ucPipeOptionDialog.CloseWindowHandler, new UcPipeOptionDialog.CloseWindowDelegate(Close));
        }

        private void Window_Loaded(object? sender, RoutedEventArgs e)
        {
            if (DialogMode == Mode.NewPipeJobDialog)
            {
                ucPipesOptionDialog.IsContinuous = false;
            }
            ucPipesOptionDialog.CamCanvas = CamCanvas;
        }

        private void Window_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape)
            {
                e.Handled = true;
                Close();
            }
        }

        private void DisposeOptions(object? sender, EventArgs e)
        {
            ucPipesOptionDialog.Dispose();
        }

        public void RemoveEventHandlers()
        {
            int num = list_0.Count - 1;
            for (int num2 = num; num2 >= 0; num2--)
            {
                EventHandler value = list_0[num2];
                SettingsChanged -= value;
            }
        }
    }
}
