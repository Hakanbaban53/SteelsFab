using System.Collections.Generic;
using System.Runtime.CompilerServices;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam
{
    public class QuadrantDrawingObject
    {
        [CompilerGenerated]
        private string string_0;

        [CompilerGenerated]
        private CommonEnums.eShape eShape_0;

        [CompilerGenerated]
        private IDrawObject idrawObject_0;

        [CompilerGenerated]
        private RectangleF rectangleF_0;

        [CompilerGenerated]
        private bool bool_0;

        [CompilerGenerated]
        private List<UnitPoint> list_0;

        [CompilerGenerated]
        private List<Quadrant> list_1;

        [CompilerGenerated]
        private DetectErrorData detectErrorData_0;

        [CompilerGenerated]
        private CloseShapeData closeShapeData_0;

        [CompilerGenerated]
        private CamShapeData camShapeData_0;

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

        public CommonEnums.eShape ObjectType
        {
            [CompilerGenerated]
            get
            {
                return eShape_0;
            }
            [CompilerGenerated]
            set
            {
                eShape_0 = value;
            }
        }

        public IDrawObject DrawingObject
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

        public RectangleF BoundingBox
        {
            [CompilerGenerated]
            get
            {
                return rectangleF_0;
            }
            [CompilerGenerated]
            set
            {
                rectangleF_0 = value;
            }
        }

        public bool IsCloseShape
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

        public List<UnitPoint> PolyPoints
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

        public List<Quadrant> Quadrants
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

        public DetectErrorData DetectErrorData
        {
            [CompilerGenerated]
            get
            {
                return detectErrorData_0;
            }
            [CompilerGenerated]
            set
            {
                detectErrorData_0 = value;
            }
        }

        public CloseShapeData CloseShapeData
        {
            [CompilerGenerated]
            get
            {
                return closeShapeData_0;
            }
            [CompilerGenerated]
            set
            {
                closeShapeData_0 = value;
            }
        }

        public CamShapeData CamShapeData
        {
            [CompilerGenerated]
            get
            {
                return camShapeData_0;
            }
            [CompilerGenerated]
            set
            {
                camShapeData_0 = value;
            }
        }
    }
}
