using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Collections.Generic;
using System.ComponentModel;
using SteelsFab.CadCam.CAM.Parts;

namespace SteelsFab.Desktop.Windows
{
    internal class AddPartDataGrid : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private int number;
        private string name = null!;

        public string ShapeName
        {
            get => name;
            set
            {
                if (name != value)
                {
                    name = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ShapeName)));
                }
            }
        }

        /// <summary>What the import left out or converted, or null when the drawing came in unchanged.</summary>
        public string? ImportChanges { get; init; }

        public int Quantity
        {
            get => number;
            set
            {
                if (number != value)
                {
                    number = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Quantity)));
                }
            }
        }

        public double Height { get; set; }

        public double Width { get; set; }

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
