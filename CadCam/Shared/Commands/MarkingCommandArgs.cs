using System.Collections.Generic;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.DrawingDialogs;

namespace SteelsCAM.CadCam.Command
{
    public class MarkingCommandArgs
    {
        [CompilerGenerated]
        private bool bool_0;

        [CompilerGenerated]
        private OperationType operationType_0;

        [CompilerGenerated]
        private double double_0;

        [CompilerGenerated]
        private MarkingOptions markingOptions_0;

        [CompilerGenerated]
        private bool bool_1;

        [CompilerGenerated]
        private List<IDrawObject> list_0;

        public bool IsCAD
        {
            [CompilerGenerated]
            get
            {
                return bool_0;
            }
            [CompilerGenerated]
            set
            {
                bool_0 = value;
            }
        }

        public OperationType CurrentOperationType
        {
            [CompilerGenerated]
            get
            {
                return operationType_0;
            }
            [CompilerGenerated]
            set
            {
                operationType_0 = value;
            }
        }

        public double SelectedMarkingValue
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

        public MarkingOptions SelectedMarkingOption
        {
            [CompilerGenerated]
            get
            {
                return markingOptions_0;
            }
            [CompilerGenerated]
            set
            {
                markingOptions_0 = value;
            }
        }

        public bool IsOverWrite
        {
            [CompilerGenerated]
            get
            {
                return bool_1;
            }
            [CompilerGenerated]
            set
            {
                bool_1 = value;
            }
        }

        public List<IDrawObject> ShapesToPerformMarking
        {
            [CompilerGenerated]
            get
            {
                return list_0;
            }
            [CompilerGenerated]
            set
            {
                list_0 = value;
            }
        }
    }
}
