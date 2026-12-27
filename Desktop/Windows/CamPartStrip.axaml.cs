using SteelsFab.CadCam.CAM.DrawingDialogs;
using SteelsFab.CadCam.Shared.Core;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.VisualTree;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.Localization;

namespace SteelsFab.Desktop.Windows
{
    internal partial class CamPartStrip : UserControl
    {
        private int columns = 1;

        public CamPartStrip()
        {
            InitializeComponent();
            pnlParts.ContainerPrepared += (_, _) => ApplyColumns();
        }

        internal event Action<IPartInfo>? PartSelected;
        internal event Action<IPartInfo>? PartDeleted;
        internal event Action<FrmEditPartQuantityDialog>? EditPartRequested;
        internal event Action<EditPartQuantityForm>? EmbeddedEditPartRequested;
        internal event Action? SortRequested;
        internal event Action<SinglePartInfo>? CopyToCadRequested;
        internal IPartInfo SelectedPart => (pnlParts.SelectedItem as IPartInfo)!;

        internal void SetParts(ObservableCollection<IPartInfo> parts)
        {
            pnlParts.ItemsSource = parts;
            parts.CollectionChanged += (_, _) => EmptyParts.IsVisible = parts.Count == 0;
            EmptyParts.IsVisible = parts.Count == 0;
        }

        internal void SetColumns(int count)
        {
            columns = count;
            ApplyColumns();
        }

        private void ApplyColumns()
        {
            if (pnlParts.ItemsPanelRoot is UniformGrid grid)
            {
                grid.Columns = columns;
            }
        }

        internal void RefreshPreviews()
        {
            foreach (UcPartInfo card in pnlParts.GetVisualDescendants().OfType<UcPartInfo>())
            {
                card.RefreshPreview();
            }
        }

        private void CardPartSelected(IPartInfo part)
        {
            if (part == null)
            {
                return;
            }

            pnlParts.SelectedItem = part;
            PartSelected?.Invoke(part);
        }

        internal void CardPartDeleted(IPartInfo part)
        {
            PartDeleted?.Invoke(part);
        }

        internal void CardPartEditRequested(FrmEditPartQuantityDialog dialog)
        {
            EditPartRequested?.Invoke(dialog);
        }

        internal void CardEmbeddedPartEditRequested(EditPartQuantityForm form)
        {
            EmbeddedEditPartRequested?.Invoke(form);
        }

        private void PartsPanel_ContextRequested(object? sender, ContextRequestedEventArgs e)
        {
            if ((e.Source as Control)?.DataContext is not SinglePartInfo { RealPart: CAMShapeTool } part)
            {
                SortRequested?.Invoke();
                e.Handled = true;
                return;
            }

            MenuItem copy = new() { Header = LocalizedText.Get("Workspace.CopyOriginalToCad") };
            copy.Click += (_, _) => CopyToCadRequested?.Invoke(part);
            MenuItem sort = new() { Header = LocalizedText.Get("Wpf.mainwindow.CamSortParts") };
            sort.Click += (_, _) => SortRequested?.Invoke();
            ContextMenu menu = new() { Items = { copy, sort } };
            DialogHelper.ApplyThemeResources(menu);
            menu.Open(pnlParts);
            e.Handled = true;
        }

        private void PartsPanel_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.Source is ListBoxItem && e.Key is Key.Enter or Key.Space && pnlParts.SelectedItem is IPartInfo part)
            {
                CardPartSelected(part);
                e.Handled = true;
            }
        }
    }
}
