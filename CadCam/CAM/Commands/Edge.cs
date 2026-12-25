using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using System;
using System.Linq;
using System.Runtime.CompilerServices;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class Edge : ICloneable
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
            get => DrawObjParam switch
            {
                LineParameter line => line.StartPoint,
                CurveParameter curve => curve.StartPoint,
                var parameter => parameter.Points.First()
            };
            set
            {
                if (DrawObjParam is LineParameter line)
                {
                    line.StartPoint = value;
                }
                else if (DrawObjParam is CurveParameter curve)
                {
                    curve.StartPoint = value;
                }
                else
                {
                    DrawObjParam.Points[0] = value;
                }
            }
        }

        public UnitPoint EndPoint
        {
            get => DrawObjParam switch
            {
                LineParameter line => line.EndPoint,
                CurveParameter curve => curve.EndPoint,
                var parameter => parameter.Points.Last()
            };
            set
            {
                if (DrawObjParam is LineParameter line)
                {
                    line.EndPoint = value;
                }
                else if (DrawObjParam is CurveParameter curve)
                {
                    curve.EndPoint = value;
                }
                else
                {
                    DrawObjParam.Points[^1] = value;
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

        public Edge(IDrawObject idrawObject1)
        {
            Id = Guid.NewGuid().ToString();
            IsAdded = false;
            ArgumentNullException.ThrowIfNull(idrawObject1);
            BoundingRectangle = idrawObject1.GetBoundingRect();
            DrawObject = idrawObject1;
        }

        public void SwapDirection()
        {
            if (DrawObject is LineTool line)
            {
                LineParameter lineParam = line.LineParam;
                (lineParam.EndPoint, lineParam.StartPoint) = (lineParam.StartPoint, lineParam.EndPoint);
                return;
            }
            if (DrawObject is CurveTool curve)
            {
                curve.CurveParam.ChangeParameterOrder();
                return;
            }
            if (DrawObject is not PolyLineTool polyline)
            {
                throw new NotImplementedException();
            }
            polyline.PolyLineParam.ChangeParameterOrder();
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
