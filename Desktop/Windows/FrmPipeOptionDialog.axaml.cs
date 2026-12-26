using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.DrawingDialogs;
using SteelsFab.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace SteelsFab.Desktop.Windows
{
    internal partial class FrmPipeOptionDialog : Window
    {
        private readonly List<EventHandler> eventHandlers = [];

        public CamCanvas CamCanvas { get; set; } = null!;

        public Mode DialogMode { get; set; }

        public event EventHandler SettingsChanged
        {
            add
            {
                eventHandlers.Add(value);
                ucPipesOptionDialog.SettingsChanged += value;
            }
            remove
            {
                _ = eventHandlers.Remove(value);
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

        public FrmPipeOptionDialog(List<CommonEnums.PipeOptionDialogTabs> pipeOptionDialogTabsList)
        {
            InitializeComponent();
            DialogHelper.ApplyDialogResources(this, "mainwindow");
            ucPipesOptionDialog.LoadTabs(pipeOptionDialogTabsList);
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
            int num = eventHandlers.Count - 1;
            for (int index = num; index >= 0; index--)
            {
                EventHandler value = eventHandlers[index];
                SettingsChanged -= value;
            }
        }
    }
}
