using System;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam.Command
{
    public class Edge : ICloneable
    {
        [CompilerGenerated]
        private string string_0;

        [CompilerGenerated]
        private bool bool_0;

        [CompilerGenerated]
        private RectangleF rectangleF_0;

        [CompilerGenerated]
        private IDrawObject idrawObject_0;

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

        public IShapeParameter DrawObjParam => DrawObject.ShapeParam;

        public UnitPoint StartPoint
        {
            get
            {
                if (DrawObjParam is LineParameter)
                {
                    return (DrawObjParam as LineParameter).StartPoint;
                }
                if (DrawObjParam is CurveParameter)
                {
                    return (DrawObjParam as CurveParameter).StartPoint;
                }
                return DrawObjParam.Points.First();
            }
            set
            {
                if (DrawObjParam is LineParameter)
                {
                    (DrawObjParam as LineParameter).StartPoint = value;
                }
                else if (DrawObjParam is CurveParameter)
                {
                    (DrawObjParam as CurveParameter).StartPoint = value;
                }
                else
                {
                    DrawObjParam.Points[0] = value;
                }
            }
        }

        public UnitPoint EndPoint
        {
            get
            {
                if (DrawObjParam is LineParameter)
                {
                    return (DrawObjParam as LineParameter).EndPoint;
                }
                if (DrawObjParam is CurveParameter)
                {
                    return (DrawObjParam as CurveParameter).EndPoint;
                }
                return DrawObjParam.Points.Last();
            }
            set
            {
                if (DrawObjParam is LineParameter)
                {
                    (DrawObjParam as LineParameter).EndPoint = value;
                }
                else if (DrawObjParam is CurveParameter)
                {
                    (DrawObjParam as CurveParameter).EndPoint = value;
                }
                else
                {
                    DrawObjParam.Points[DrawObjParam.Points.Count() - 1] = value;
                }
            }
        }

        public bool IsAdded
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

        public RectangleF BoundingRectangle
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

        public IDrawObject DrawObject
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

        public Edge(IDrawObject idrawObject_1)
        {
            Id = Guid.NewGuid().ToString();
            IsAdded = false;
            BoundingRectangle = idrawObject_1.GetBoundingRect();
            DrawObject = idrawObject_1;
        }

        public void SwapDirection()
        {
            if (DrawObject is LineTool)
            {
                LineParameter lineParam = (DrawObject as LineTool).LineParam;
                UnitPoint startPoint = lineParam.StartPoint;
                lineParam.StartPoint = lineParam.EndPoint;
                lineParam.EndPoint = startPoint;
                return;
            }
            if (DrawObject is CurveTool)
            {
                CurveParameter curveParam = (DrawObject as CurveTool).CurveParam;
                curveParam.ChangeParameterOrder();
                return;
            }
            if (!(DrawObject is PolyLineTool))
            {
                throw new NotImplementedException();
            }
            PolyLineParameter polyLineParam = (DrawObject as PolyLineTool).PolyLineParam;
            polyLineParam.ChangeParameterOrder();
        }

        public object Clone()
        {
            Edge edge = new(DrawObject.Clone());
            edge.Id = Id;
            return edge;
        }
    }
}
