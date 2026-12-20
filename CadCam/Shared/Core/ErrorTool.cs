using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.DrawingGeometry;
using SteelsCAM.CadCam.ShapeHelpers;
using netDxf.Entities;
using DXFLibrary;

namespace SteelsCAM.CadCam
{
    public class ErrorTool : IDrawObject
    {
        private bool bool_0;

        [CompilerGenerated]
        private ErrorToolType errorToolType_0;

        public ErrorParameter ErrorParam => (ErrorParameter)ShapeParam;

        public bool IsFullOverlap
        {
            get
            {
                return bool_0;
            }
            set
            {
                bool_0 = value;
            }
        }

        public ErrorToolType ErrorType
        {
            [CompilerGenerated]
            get
            {
                return errorToolType_0;
            }
            [CompilerGenerated]
            set
            {
                errorToolType_0 = value;
            }
        }

        public override bool IsCloseShape => false;

        public override CommonEnums.eShape ObjectType => CommonEnums.eShape.ErrorTool;

        public override int MaxDrawingPoints => 0;

        public ErrorTool(ErrorParameter errorParameter_0, ErrorToolType errorToolType_1)
        {
            ShapeParam = new ErrorParameter(errorParameter_0.ShapesToDrawError, errorParameter_0.ShapesToCheckError);
            ErrorType = errorToolType_1;
        }

        public ErrorTool(ErrorParameter errorParameter_0, ErrorToolType errorToolType_1, bool bool_1)
            : this(errorParameter_0, errorToolType_1)
        {
            bool_0 = bool_1;
        }

        public override List<EndPointsInfo> GetEndPointsInfo() => [];

        protected override IDrawObject CloneMembers()
        {
            return new ErrorTool(ErrorParam, ErrorType);
        }

        public override CommonEnums.eDrawObjectMouseDown GetMouseDownDrawingStatus() => CommonEnums.eDrawObjectMouseDown.Done;

        public override string GetInfoAsString() => string.Empty;

        public override RectangleF GetRectangle()
        {
            return RectangleF.Empty;
        }

        public override Envelope GetEnvelope()
        {
            return new Envelope();
        }

        public override bool GetPointInShape(ICanvas canvas, UnitPoint point)
        {
            return false;
        }

        public override int IsHitPoint(ICanvas canvas, UnitPoint pointToCheck)
        {
            return -1;
        }

        public override UnitPoint GetCenterPoint()
        {
            List<UnitPoint> points = GetErrorPoints();
            if (points.Count == 0)
            {
                return UnitPoint.Empty;
            }

            return new UnitPoint((Minimum().XWhole + Maximum().XWhole) / 2.0,
                (Minimum().YWhole + Maximum().YWhole) / 2.0);
        }

        public override Entity GetDXFEntity()
        {
            return null;
        }

        public override void GetGCodeEntity(StreamWriter sr, bool isCircle = false, BevelCuttingType bevelCutting = BevelCuttingType.Side)
        {
        }

        public override UnitPoint[] GetPolylinePoints(bool isAllPoints)
        {
            return new UnitPoint[0];
        }

        public override UnitPoint[] GetPolyLinePointsForDirection()
        {
            return GetPolylinePoints(isAllPoints: false);
        }

        public override UnitPoint GetNearestPointOnShape(UnitPoint referencePoint, CommonEnums.eNearestPointType type)
        {
            List<UnitPoint> points = GetErrorPoints();
            if (points.Count == 0)
            {
                return UnitPoint.Empty;
            }

            UnitPoint nearest = points[0];
            double distance = PointHelper.Distance(referencePoint, nearest);
            for (int i = 1; i < points.Count; i++)
            {
                double candidate = PointHelper.Distance(referencePoint, points[i]);
                if (candidate < distance)
                {
                    nearest = points[i];
                    distance = candidate;
                }
            }
            return nearest;
        }

        public override UnitPoint Minimum()
        {
            List<UnitPoint> points = GetErrorPoints();
            return points.Count == 0 ? UnitPoint.Empty : new UnitPoint(
                points.Min(point => point.XWhole), points.Min(point => point.YWhole));
        }

        public override UnitPoint Maximum()
        {
            List<UnitPoint> points = GetErrorPoints();
            return points.Count == 0 ? UnitPoint.Empty : new UnitPoint(
                points.Max(point => point.XWhole), points.Max(point => point.YWhole));
        }

        private List<UnitPoint> GetErrorPoints()
        {
            List<UnitPoint> result = new();
            foreach (IDrawObject shape in ErrorParam?.ShapesToDrawError ?? [])
            {
                if (shape?.ShapeParam?.Points is not { } points)
                {
                    continue;
                }

                foreach (UnitPoint point in points)
                {
                    if (double.IsFinite(point.XWhole) && double.IsFinite(point.YWhole))
                    {
                        result.Add(point);
                    }
                }
            }
            return result;
        }

        public override EntityObject GetNetDXFEntity()
        {
            return null;
        }

    }
}
