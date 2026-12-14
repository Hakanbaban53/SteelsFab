using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Collections.Generic;
using System.Windows.Forms;
using SteelsCAM.Appearance;

namespace SteelsCAM.Pipe;

public sealed class PipeWorkspace : UserControl, INotifyPropertyChanged
{
    public sealed class Page : INotifyPropertyChanged
    {
        internal Page(Form form, string title, bool canClose)
        {
            Form = form;
            Title = title;
            CanClose = canClose;
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public string Title { get; }
        public bool HasDraft { get; private set; }

        internal void UpdateDraftState(bool value)
        {
            if (HasDraft == value)
                return;
            HasDraft = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(HasDraft)));
        }
        internal Form Form { get; }
        internal bool CanClose { get; }
    }

    private readonly ObservableCollection<Page> pages = new();
    private readonly ObservableCollection<Page> drawings = new();
    private readonly Dictionary<string, int> drawingNumbers = new(StringComparer.Ordinal);
    private readonly Page catalogPage;
    private Page selectedPage;
    private bool dark;

    public PipeWorkspace(string catalogText, bool dark)
    {
        this.dark = dark;
        Pages = new ReadOnlyObservableCollection<Page>(pages);
        Drawings = new ReadOnlyObservableCollection<Page>(drawings);
        CatalogView = new PipeTemplateCatalog();
        CatalogView.OpenEditor += OpenTemplate;
        catalogPage = new Page(null, catalogText, canClose: false);
        pages.Add(catalogPage);
        SelectedPage = catalogPage;
        ApplyTheme(dark);
    }

    public event PropertyChangedEventHandler PropertyChanged;

    public ReadOnlyObservableCollection<Page> Pages { get; }
    public ReadOnlyObservableCollection<Page> Drawings { get; }
    public PipeTemplateCatalog CatalogView { get; }
    public string CatalogTitle => catalogPage.Title;
    public bool IsCatalogSelected => SelectedPage == catalogPage;

    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public Page SelectedDrawing
    {
        get => CanCloseSelectedPage ? SelectedPage : null;
        set
        {
            if (value?.CanClose == true)
                SelectedPage = value;
        }
    }

    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public Page SelectedPage
    {
        get => selectedPage;
        set
        {
            if (value == null || value == selectedPage || !pages.Contains(value))
            {
                return;
            }
            if (selectedPage?.Form is { IsDisposed: false } previous)
            {
                previous.Hide();
            }
            selectedPage = value;
            value.Form?.Show();
            value.Form?.BringToFront();
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SelectedPage)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(CanCloseSelectedPage)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SelectedDrawing)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsCatalogSelected)));
        }
    }

    public bool CanCloseSelectedPage => selectedPage?.CanClose == true;

    public void ShowCatalog() => SelectedPage = catalogPage;

    public void CloseSelectedPage()
    {
        if (CanCloseSelectedPage)
        {
            selectedPage.Form.Close();
        }
    }

    public void ApplyTheme(bool isDark)
    {
        dark = isDark;
        WinFormsTheme.Apply(this, dark);
        BackColor = PipeAppearance.Canvas;
        foreach (var page in drawings)
            ApplyPagePalette(page.Form);
        Invalidate(invalidateChildren: true);
    }

    private void OpenTemplate(PipeCatalogTemplate template)
    {
        if (template.ConnectionTemplate is { } connection)
        {
            Form editor = connection switch
            {
                PipeConnection.Template.Axial => new differentpipecs(),
                PipeConnection.Template.Radial => new vesselpipe(),
                PipeConnection.Template.Expert => new expertduz(),
                _ => new planepipe()
            };
            OpenEditor(editor, template.Title, null);
        }
        else
        {
            var editor = new cizimFrm();
            OpenEditor(editor, template.Title, () => editor.setSecim(template.Drawing));
        }
    }

    private void OpenEditor(Form editor, string title, Action initialize)
    {
        var previousPage = SelectedPage;
        try
        {
            drawingNumbers.TryGetValue(title, out int previousNumber);
            int number = previousNumber + 1;
            var page = AddPage(editor, number == 1 ? title : $"{title} · {number}", canClose: true);
            SelectedPage = page;
            initialize?.Invoke();
            if (editor.Controls["PipeEditorPanels"] is PipeEditorPanels panels)
            {
                panels.DraftStateChanged += page.UpdateDraftState;
                page.UpdateDraftState(panels.IsOutdated);
            }
            drawingNumbers[title] = number;
            ApplyPagePalette(editor);
        }
        catch
        {
            editor.Dispose();
            SelectedPage = previousPage;
            throw;
        }
    }

    private Page AddPage(Form form, string title, bool canClose)
    {
        if (canClose)
        {
            UseFlatEditorBorders(form);
        }
        form.TopLevel = false;
        form.FormBorderStyle = FormBorderStyle.None;
        form.Dock = DockStyle.Fill;
        Controls.Add(form);

        var page = new Page(form, title, canClose);
        form.Disposed += (_, _) => RemovePage(page);
        WinFormsTheme.Apply(form, dark);
        pages.Add(page);
        if (canClose)
            drawings.Add(page);
        return page;
    }

    private static void ApplyPagePalette(Form form)
    {
        form.BackColor = PipeAppearance.Canvas;
        if (form.Controls["PipeEditorPanels"] is PipeEditorPanels panels)
            panels.ApplyPalette();
    }

    private static void UseFlatEditorBorders(Control parent)
    {
        foreach (Control child in parent.Controls)
        {
            switch (child)
            {
                case TextBoxBase text when text.BorderStyle == BorderStyle.Fixed3D:
                    text.BorderStyle = BorderStyle.FixedSingle;
                    break;
                case Panel panel when panel.BorderStyle == BorderStyle.Fixed3D:
                    panel.BorderStyle = BorderStyle.FixedSingle;
                    break;
            }
            UseFlatEditorBorders(child);
        }
    }

    private void RemovePage(Page page)
    {
        if (Disposing || IsDisposed)
        {
            return;
        }
        int index = pages.IndexOf(page);
        if (index < 0)
        {
            return;
        }
        if (SelectedPage == page)
        {
            SelectedPage = pages[Math.Max(0, index - 1)];
        }
        pages.RemoveAt(index);
        drawings.Remove(page);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing && CatalogView != null)
        {
            CatalogView.OpenEditor -= OpenTemplate;
            CatalogView.ReleaseArtwork();
        }
        base.Dispose(disposing);
    }
}
