using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Threading.Tasks;
using Avalonia.Controls;
using SteelsCAM.CadCam;

namespace SteelsCAM.Pipe;

public sealed class PipeWorkspace : ContentControl, INotifyPropertyChanged, IDisposable
{
    public sealed class Page : INotifyPropertyChanged
    {
        internal Page(UserControl editor, string title)
        {
            Editor = editor;
            Title = title;
            if (Panels is { } panels)
            {
                panels.DraftStateChanged += UpdateDraftState;
                HasDraft = panels.IsOutdated;
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        public string Title { get; }
        public bool HasDraft { get; private set; }
        internal UserControl Editor { get; }
        private PipeEditorPanels Panels => Editor?.Content as PipeEditorPanels;

        private void UpdateDraftState(bool value)
        {
            if (HasDraft == value)
                return;
            HasDraft = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(HasDraft)));
        }

        internal void Release()
        {
            if (Panels is { } panels)
                panels.DraftStateChanged -= UpdateDraftState;
        }
    }

    private readonly ObservableCollection<Page> pages = new();
    private readonly ObservableCollection<Page> drawings = new();
    private readonly Dictionary<string, int> drawingNumbers = new(StringComparer.Ordinal);
    private readonly PipeTemplateCatalog catalogView = new();
    private readonly Page catalogPage;
    private readonly Func<Window, Task> showHostedDialog;
    private Page selectedPage;

    public PipeWorkspace(string catalogText, Func<Window, Task> showHostedDialog = null, Func<string> selectDxfExportPath = null)
    {
        this.showHostedDialog = showHostedDialog;
        SelectDxfExportPath = selectDxfExportPath;
        HorizontalContentAlignment = Avalonia.Layout.HorizontalAlignment.Stretch;
        VerticalContentAlignment = Avalonia.Layout.VerticalAlignment.Stretch;
        Pages = new ReadOnlyObservableCollection<Page>(pages);
        Drawings = new ReadOnlyObservableCollection<Page>(drawings);
        catalogView.OpenEditor += OpenTemplate;
        catalogPage = new Page(null, catalogText);
        pages.Add(catalogPage);
        SelectedPage = catalogPage;
    }

    public new event PropertyChangedEventHandler PropertyChanged;
    public ReadOnlyObservableCollection<Page> Pages { get; }
    public ReadOnlyObservableCollection<Page> Drawings { get; }
    public string CatalogTitle => catalogPage.Title;
    internal Func<string> SelectDxfExportPath { get; }
    public Func<string, List<IDrawObject>, bool, Task> TransferDevelopment { get; set; }
    public bool IsCatalogSelected => SelectedPage == catalogPage;
    public bool CanCloseSelectedPage => SelectedPage?.Editor != null;

    public Page SelectedDrawing
    {
        get => CanCloseSelectedPage ? SelectedPage : null;
        set
        {
            if (value?.Editor != null)
                SelectedPage = value;
        }
    }

    public Page SelectedPage
    {
        get => selectedPage;
        set
        {
            if (value == null || value == selectedPage || !pages.Contains(value))
                return;
            selectedPage = value;
            Content = value.Editor ?? catalogView;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SelectedPage)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(CanCloseSelectedPage)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SelectedDrawing)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsCatalogSelected)));
        }
    }

    public void ShowCatalog() => SelectedPage = catalogPage;

    public void CloseSelectedPage()
    {
        if (!CanCloseSelectedPage)
            return;
        var page = SelectedPage;
        SelectedPage = pages[pages.IndexOf(page) - 1];
        page.Release();
        pages.Remove(page);
        drawings.Remove(page);
    }

    private void OpenTemplate(PipeCatalogTemplate template)
    {
        UserControl editor = template.ConnectionTemplate is { } connection
            ? new PipeConnectionEditor(connection, ShowDialog)
            : new cizimFrm(template.Drawing, ShowDialog);
        string title = template.Title;
        int number = drawingNumbers.TryGetValue(title, out int previous) ? previous + 1 : 1;
        var page = new Page(editor, number == 1 ? title : $"{title} · {number}");
        pages.Add(page);
        drawings.Add(page);
        drawingNumbers[title] = number;
        SelectedPage = page;
    }

    private Task ShowDialog(Window dialog)
    {
        if (TopLevel.GetTopLevel(this) is Window owner)
        {
            DialogHelper.FitToWorkingArea(owner, dialog);
            return dialog.ShowDialog(owner);
        }
        return showHostedDialog?.Invoke(dialog) ?? Task.CompletedTask;
    }

    public void Dispose()
    {
        catalogView.OpenEditor -= OpenTemplate;
        Content = null;
        foreach (var page in drawings)
            page.Release();
        catalogView.ReleaseArtwork();
    }
}
