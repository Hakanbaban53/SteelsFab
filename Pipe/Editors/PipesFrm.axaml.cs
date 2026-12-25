using SteelsFab.Pipe.Geometry;
using Avalonia.Controls;

namespace SteelsFab.Pipe.Editors
{
    internal sealed partial class PipesFrm : Window
    {
        public PipesFrm() : this(new PipeBranchEditor())
        {
        }

        internal PipesFrm(PipeBranchEditor editor)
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
