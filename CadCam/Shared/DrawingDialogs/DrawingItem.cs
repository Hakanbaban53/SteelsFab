using System.Collections.Generic;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.DrawingHelperForms.InputParamClasses;

namespace SteelsCAM.CadCam.DrawingDialogs
{
    public class DrawingItem
    {
        [field: CompilerGenerated]
        public string GroupId
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public string ShapeType
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public string ShapeTypeAsPerCulture
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public List<IDrawObject> ObjectList
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public ShapeEditInputParameters MatchedObjectParameter { get; set; }

        public int Count { get; set; }
    }
}
