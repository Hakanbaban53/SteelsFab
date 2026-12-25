using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using netDxf.Entities;
using SteelsFab.CadCam.Shared.DXFLibrary;

namespace SteelsFab.CadCam.Shared.Core
{
    internal class ErrorTool : IDrawObject
    {
        public ErrorParameter ErrorParam => (ErrorParameter)ShapeParam;

        public bool IsFullOverlap { get; set; }

        [field: CompilerGenerated]
        public ErrorToolType ErrorType
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public override bool IsCloseShape => false;

        public override CommonEnums.EShape ObjectType => CommonEnums.EShape.ErrorTool;

        public override int MaxDrawingPoints => 0;

        public ErrorTool(ErrorParameter errorParameter0, ErrorToolType errorToolType1)
        {
            ArgumentNullException.ThrowIfNull(errorParameter0);
            ShapeParam = new ErrorParameter(errorParameter0.ShapesToDrawError, errorParameter0.ShapesToCheckError);
            ErrorType = errorToolType1;
        }

        public ErrorTool(ErrorParameter errorParameter0, ErrorToolType errorToolType1, bool bool1)
            : this(errorParameter0, errorToolType1)
        {
            IsFullOverlap = bool1;
        }

        public override List<EndPointsInfo> GetEndPointsInfo()
        {
            return [];
        }

        protected override IDrawObject CloneMembers()
        {
            return new ErrorTool(ErrorParam, ErrorType);
        }

        public override CommonEnums.EDrawObjectMouseDown GetMouseDownDrawingStatus()
        {
            return CommonEnums.EDrawObjectMouseDown.Done;
        }

        public override string GetInfoAsString()
        {
            return string.Empty;
        }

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
            return points.Count == 0
                ? UnitPoint.Empty
                : new UnitPoint((Minimum().XWhole + Maximum().XWhole) / 2.0,
                (Minimum().YWhole + Maximum().YWhole) / 2.0);
        }

        internal override Entity? GetDXFEntity()
        {
            return null;
        }

        public override void GetGCodeEntity(StreamWriter sr, bool hasBevelLead = false, BevelCuttingType bevelCutting = BevelCuttingType.Side)
        {
        }

        public override UnitPoint[] GetPolylinePoints(bool isAllPoints)
        {
            return [];
        }

        public override UnitPoint[] GetPolyLinePointsForDirection()
        {
            return GetPolylinePoints(isAllPoints: false);
        }

        public override UnitPoint GetNearestPointOnShape(UnitPoint referencePoint, CommonEnums.ENearestPointType type)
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
            List<UnitPoint> result = [];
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

        public override EntityObject? GetNetDXFEntity()
        {
            return null;
        }

    }
}
