using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.ShapeHelpers;

namespace SteelsCAM.Desktop
{
    public class AddPartDataGrid : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private List<IDrawObject> list_0 = new();

        private string string_0 = ShapeHelper.TransparentColor;

        private ExtraInfo extraInfo_0;

        [CompilerGenerated]
        private string string_1;

        [CompilerGenerated]
        private int int_0;

        [CompilerGenerated]
        private double double_0;

        [CompilerGenerated]
        private double double_1;

        [CompilerGenerated]
        private List<IDrawObject> list_1;

        [CompilerGenerated]
        private string string_2;

        public string ShapeName
        {
            [CompilerGenerated]
            get
            {
                return string_1;
            }
            [CompilerGenerated]
            set
            {
                string_1 = value;
            }
        }

        public int Quantity
        {
            [CompilerGenerated]
            get
            {
                return int_0;
            }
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

        public double Height
        {
            [CompilerGenerated]
            get
            {
                return double_0;
            }
            [CompilerGenerated]
            set
            {
                double_0 = value;
            }
        }

        public double Width
        {
            [CompilerGenerated]
            get
            {
                return double_1;
            }
            [CompilerGenerated]
            set
            {
                double_1 = value;
            }
        }

        public List<IDrawObject> DrawingShapes
        {
            [CompilerGenerated]
            get
            {
                return list_1;
            }
            [CompilerGenerated]
            set
            {
                list_1 = value;
            }
        }

        public List<IDrawObject> OffsetDrawingShapes => list_0;

        public string FilePath
        {
            [CompilerGenerated]
            get
            {
                return string_2;
            }
            [CompilerGenerated]
            set
            {
                string_2 = value;
            }
        }

        internal string SourceFilePath { get; init; }

        public string DrawingFillColor
        {
            get
            {
                return string_0;
            }
            set
            {
                string_0 = value;
            }
        }

        public ExtraInfo Notes
        {
            get
            {
                return extraInfo_0;
            }
            set
            {
                extraInfo_0 = value;
            }
        }

        public void Dispose()
        {
            DrawingShapes = null;
            list_0 = null;
        }
    }
}
