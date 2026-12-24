using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.ShapeHelpers;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.CAM.Parts;

namespace SteelsCAM.Desktop.Windows
{
    internal class AddPartDataGrid : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        [CompilerGenerated]
        private int int_0;

        public string ShapeName { get; set; } = null!;

        public int Quantity
        {
            [CompilerGenerated]
            get => int_0;
            [CompilerGenerated]
            set
            {
                if (int_0 != value)
                {
                    int_0 = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Quantity)));
                }
            }
        }

        [field: CompilerGenerated]
        public double Height
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public double Width
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public List<IDrawObject> DrawingShapes { get; set; } = null!;

        public List<IDrawObject> OffsetDrawingShapes { get; private set; } = [];

        public string FilePath { get; set; } = null!;

        internal string SourceFilePath { get; init; } = null!;

        public string DrawingFillColor { get; set; } = ShapeHelper.TransparentColor;

        public ExtraInfo Notes { get; set; } = null!;

        public void Dispose()
        {
            DrawingShapes = null!;
            OffsetDrawingShapes = null!;
        }
    }
}
