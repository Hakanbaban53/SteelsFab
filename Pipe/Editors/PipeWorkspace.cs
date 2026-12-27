using SteelsFab.Pipe.Geometry;
using SteelsFab.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Threading.Tasks;
using Avalonia.Controls;

namespace SteelsFab.Pipe.Editors
{
    internal sealed class PipeWorkspace : ContentControl, INotifyPropertyChanged, IDisposable
    {
        public sealed class Page : INotifyPropertyChanged
        {
            internal Page(UserControl? editor, string title)
            {
                Editor = editor;
                Title = title;
                if (Panels is { } panels)
                {
                    panels.DraftStateChanged += UpdateDraftState;
                    HasDraft = panels.IsOutdated;
                }
            }

            public event PropertyChangedEventHandler? PropertyChanged;
            public string Title { get; }
            public bool HasDraft { get; private set; }
            internal UserControl? Editor { get; }
            private PipeEditorPanels? Panels => Editor?.Content as PipeEditorPanels;

            private void UpdateDraftState(bool value)
            {
                if (HasDraft == value)
                {
                    return;
                }

                HasDraft = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(HasDraft)));
            }

            internal void Release()
            {
                if (Panels is { } panels)
                {
                    panels.DraftStateChanged -= UpdateDraftState;
                }
            }
        }

        private readonly ObservableCollection<Page> pages = [];
        private readonly ObservableCollection<Page> drawings = [];
        private readonly Dictionary<string, int> drawingNumbers = new(StringComparer.Ordinal);
        private readonly PipeTemplateCatalog catalogView = new();
        private readonly Page catalogPage;
        private Page selectedPage;

        public PipeWorkspace(string catalogText, Func<string?>? selectDxfExportPath = null)
        {
            SelectDxfExportPath = selectDxfExportPath;
            HorizontalContentAlignment = Avalonia.Layout.HorizontalAlignment.Stretch;
            VerticalContentAlignment = Avalonia.Layout.VerticalAlignment.Stretch;
            Pages = new ReadOnlyObservableCollection<Page>(pages);
            Drawings = new ReadOnlyObservableCollection<Page>(drawings);
            catalogView.OpenEditor += OpenTemplate;
            catalogPage = new Page(null, catalogText);
            pages.Add(catalogPage);
            selectedPage = catalogPage;
            Content = catalogView;
        }

        public new event PropertyChangedEventHandler? PropertyChanged;
        public ReadOnlyObservableCollection<Page> Pages { get; }
        public ReadOnlyObservableCollection<Page> Drawings { get; }
        public string CatalogTitle => catalogPage.Title;
        internal Func<string?>? SelectDxfExportPath { get; }
        internal Func<PipeBranchEditor, Task>? PresentBranchEditor { get; set; }
        internal Func<string, List<IDrawObject>, bool, Task>? TransferDevelopment { get; set; }
        public bool IsCatalogSelected => SelectedPage == catalogPage;
        public bool CanCloseSelectedPage => SelectedPage?.Editor != null;
        public bool CanSaveSelectedDraft => CanCloseSelectedPage;

        internal bool SaveSelectedDraft(string path)
        {
            if (SelectedPage?.Editor is not { } editor)
            {
                return false;
            }

            PipeDraft? draft = editor switch
            {
                DrawingEditor drawing => drawing.CreateDraft(),
                PipeConnectionEditor connection => connection.CreateDraft(),
                _ => null
            };
            if (draft == null)
            {
                return false;
            }

            PipeDraftFile.Save(path, draft);
            return true;
        }

        internal bool OpenDraft(string path, string? title = null)
        {
            PipeDraft draft = PipeDraftFile.Load(path);
            UserControl editor = CreateEditor(draft.IsConnection ? (PipeConnection.Template)draft.Editor : null, draft.Editor);
            bool applied = editor switch
            {
                DrawingEditor drawing => drawing.ApplyDraft(draft),
                PipeConnectionEditor connection => connection.ApplyDraft(draft),
                _ => false
            };
            if (!applied)
            {
                ((IDisposable)editor).Dispose();
                return false;
            }
            title ??= Path.GetFileNameWithoutExtension(path);
            Page page = new(editor, title);
            pages.Add(page);
            drawings.Add(page);
            SelectedPage = page;
            return true;
        }

        public Page? SelectedDrawing
        {
            get => CanCloseSelectedPage ? SelectedPage : null;
            set
            {
                if (value?.Editor != null)
                {
                    SelectedPage = value;
                }
            }
        }

        public Page SelectedPage
        {
            get => selectedPage;
            set
            {
                if (value == null || value == selectedPage || !pages.Contains(value))
                {
                    return;
                }

                selectedPage = value;
                Content = value.Editor ?? catalogView;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SelectedPage)));
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(CanCloseSelectedPage)));
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(CanSaveSelectedDraft)));
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SelectedDrawing)));
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsCatalogSelected)));
            }
        }

        public void ShowCatalog()
        {
            SelectedPage = catalogPage;
        }

        /// <summary>Closes an editor. Closing the selected one selects the page before it.</summary>
        public void ClosePage(Page page)
        {
            ArgumentNullException.ThrowIfNull(page);
            if (page.Editor == null || !pages.Contains(page))
            {
                return;
            }

            if (page == SelectedPage)
            {
                SelectedPage = pages[pages.IndexOf(page) - 1];
            }

            page.Release();
            _ = pages.Remove(page);
            _ = drawings.Remove(page);
        }

        private void OpenTemplate(PipeCatalogTemplate template)
        {
            UserControl editor = CreateEditor(template.ConnectionTemplate, template.Drawing, template == PipeCatalogTemplate.Custom);
            string title = template.Title;
            int number = drawingNumbers.TryGetValue(title, out int previous) ? previous + 1 : 1;
            Page page = new(editor, number == 1 ? title : $"{title} · {number}");
            pages.Add(page);
            drawings.Add(page);
            drawingNumbers[title] = number;
            SelectedPage = page;
        }

        private UserControl CreateEditor(PipeConnection.Template? connection, int drawing, bool custom = false)
        {
            return connection is { } template ? new PipeConnectionEditor(template) : new DrawingEditor(drawing, EditBranches, custom);
        }

        private Task EditBranches(PipeBranchEditor editor)
        {
            if (TopLevel.GetTopLevel(this) is Window owner)
            {
                PipesWindow dialog = new(editor);
                DialogHelper.FitToWorkingArea(owner, dialog);
                return dialog.ShowDialog(owner);
            }
            return PresentBranchEditor?.Invoke(editor) ?? Task.CompletedTask;
        }

        public void Dispose()
        {
            catalogView.OpenEditor -= OpenTemplate;
            Content = null;
            foreach (Page page in drawings)
            {
                page.Release();
            }

            catalogView.ReleaseArtwork();
        }
    }
}
