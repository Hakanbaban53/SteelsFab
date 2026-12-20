using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.DrawingDialogs
{
    public class CloseShapeObject
    {
        [CompilerGenerated]
        private string string_0;

        [CompilerGenerated]
        private IDrawObject idrawObject_0;

        [CompilerGenerated]
        private IDrawObject idrawObject_1;

        [CompilerGenerated]
        private bool bool_0;

        public string Id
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

        public IDrawObject OuterObject
        {
            [CompilerGenerated]
            get
            {
                return idrawObject_0;
            }
            [CompilerGenerated]
            set
            {
                idrawObject_0 = value;
            }
        }

        public IDrawObject SheetObject
        {
            [CompilerGenerated]
            get
            {
                return idrawObject_1;
            }
            [CompilerGenerated]
            set
            {
                idrawObject_1 = value;
            }
        }

        public bool ConnectedAtSp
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
    }
}
