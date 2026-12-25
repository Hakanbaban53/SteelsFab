using SteelsFab.Pipe.Geometry;
using Avalonia.Controls;

namespace SteelsFab.Pipe.Editors
{
    internal sealed partial class PipesWindow : Window
    {
        public PipesWindow() : this(new PipeBranchEditor())
        {
        }

        internal PipesWindow(PipeBranchEditor editor)
        {
            InitializeComponent();
            Title = PipeEditorText.PipeText("ConnectionBranches");
            FlowDirection = editor.FlowDirection;
            Content = editor;
            Opened += (_, _) => editor.FocusFirstBranch();
            editor.Finished += Close;
        }
    }
}
