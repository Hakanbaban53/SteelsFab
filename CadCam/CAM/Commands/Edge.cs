using System;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam.Command
{
    public class Edge : ICloneable
    {
        [CompilerGenerated]
        private RectangleF rectangleF_0;

        [field: CompilerGenerated]
        public string Id
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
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
                return DrawObjParam is CurveParameter ? (DrawObjParam as CurveParameter).StartPoint : DrawObjParam.Points.First();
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
                return DrawObjParam is CurveParameter ? (DrawObjParam as CurveParameter).EndPoint : DrawObjParam.Points.Last();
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

        [field: CompilerGenerated]
        public bool IsAdded
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public RectangleF BoundingRectangle
        {
            [CompilerGenerated]
            get => rectangleF_0; [CompilerGenerated]
            set => rectangleF_0 = value;
        }

        [field: CompilerGenerated]
        public IDrawObject DrawObject
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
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
                (lineParam.EndPoint, lineParam.StartPoint) = (lineParam.StartPoint, lineParam.EndPoint);
                return;
            }
            if (DrawObject is CurveTool)
            {
                CurveParameter curveParam = (DrawObject as CurveTool).CurveParam;
                curveParam.ChangeParameterOrder();
                return;
            }
            if (DrawObject is not PolyLineTool)
            {
                throw new NotImplementedException();
            }
            PolyLineParameter polyLineParam = (DrawObject as PolyLineTool).PolyLineParam;
            polyLineParam.ChangeParameterOrder();
        }

        public object Clone()
        {
            Edge edge = new(DrawObject.Clone())
            {
                Id = Id
            };
            return edge;
        }
    }
}
