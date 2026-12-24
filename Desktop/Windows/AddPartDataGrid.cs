using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.ShapeHelpers;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.CAM.Parts;

namespace SteelsCAM.Desktop
{
    internal class AddPartDataGrid : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        [CompilerGenerated]
        private int int_0;

        [field: CompilerGenerated]
        public string ShapeName
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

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

        [field: CompilerGenerated]
        public List<IDrawObject> DrawingShapes
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public List<IDrawObject> OffsetDrawingShapes { get; private set; } = [];

        [field: CompilerGenerated]
        public string FilePath
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        internal string SourceFilePath { get; init; }

        public string DrawingFillColor { get; set; } = ShapeHelper.TransparentColor;

        public ExtraInfo Notes { get; set; }

        public void Dispose()
        {
            DrawingShapes = null;
            OffsetDrawingShapes = null;
        }
    }
}
