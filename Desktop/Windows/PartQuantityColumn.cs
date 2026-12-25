using Avalonia.Controls;
using Avalonia.Input.TextInput;

namespace SteelsFab.Desktop.Windows
{
    internal sealed class PartQuantityColumn : DataGridTextColumn
    {
        protected override Control GenerateEditingElementDirect(DataGridCell cell, object dataItem)
        {
            Control editor = base.GenerateEditingElementDirect(cell, dataItem);
            TextInputOptions.SetContentType(editor, TextInputContentType.Number);
            return editor;
        }
    }
}
