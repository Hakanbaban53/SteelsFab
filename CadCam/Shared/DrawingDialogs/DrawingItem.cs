using System.Collections.Generic;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.DrawingHelperForms.InputParamClasses;

namespace SteelsCAM.CadCam.DrawingDialogs
{
    public class DrawingItem
    {
        private int int_0;

        [CompilerGenerated]
        private string string_0;

        [CompilerGenerated]
        private string string_1;

        [CompilerGenerated]
        private string string_2;

        [CompilerGenerated]
        private List<IDrawObject> list_0;

        public string GroupId
        {
            [CompilerGenerated]
            get
            {
                return string_0;
            }
            [CompilerGenerated]
            set
            {
                string_0 = value;
            }
        }

        public string ShapeType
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

        public string ShapeTypeAsPerCulture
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

        public List<IDrawObject> ObjectList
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

        public ShapeEditInputParameters MatchedObjectParameter { get; set; }

        public int Count
        {
            get
            {
                return int_0;
            }
            set
            {
                int_0 = value;
            }
        }
    }
}
