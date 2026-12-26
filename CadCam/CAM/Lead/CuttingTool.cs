using SteelsFab.CadCam.Shared.ImportExport;
using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using netDxf.Entities;
using SteelsFab.CadCam.Shared.DXFLibrary;
using ProtoBuf;

namespace SteelsFab.CadCam.CAM.Lead
{
    [ProtoContract]
    internal class CuttingTool : IDrawObject
    {
        [ProtoMember(6)]
        private double halfWidth;

        public CuttingToolParameter CuttingToolParam
        {
            get
            {
                ShapeParam ??= new CuttingToolParameter();
                return (CuttingToolParameter)ShapeParam;
            }
        }

        [ProtoMember(7)]
        public bool AlignCenter { get; set; }

        [field: ProtoMember(1)]
        [LegacyName("mIsValidCuttingToolShape")]
        public bool IsValidCuttingToolShape { get; set; } = true;

        [field: ProtoMember(2)]
        [LegacyName("mFillColor")]
        public Color FillColor { get; set; }

        [field: ProtoMember(3)]
        [LegacyName("mIdleColor")]
        public Color IdleColor { get; set; } = Color.Gray;

        [field: ProtoMember(4)]
        [LegacyName("mMovingColor")]
        public Color MovingColor { get; set; } = Color.Yellow;

        [field: ProtoMember(5)]
        [LegacyName("mCuttingColor")]
        public Color CuttingColor { get; set; } = Color.Red;

        public double HalfWidth
        {
            get
            {
                if (halfWidth == 0.0)
                {
                    halfWidth = GetMarkerRadius();
                }
                return halfWidth;
            }
        }

        public override bool IsCloseShape => true;

        public override CommonEnums.EShape ObjectType => CommonEnums.EShape.CuttingTool;

        public override int MaxDrawingPoints => -1;

        public CuttingTool()
        {
        }

        public CuttingTool(CAMShapeTool camshapeTool0)
        {
            CuttingToolParam.CAMShape = camshapeTool0;
            FillColor = IdleColor;
        }

        public static CuttingTool GetCuttingTool(CuttingToolParameter cuttingToolParameter0)
        {
            ArgumentNullException.ThrowIfNull(cuttingToolParameter0);
            return new CuttingTool(cuttingToolParameter0.CAMShape);
        }

        protected override IDrawObject CloneMembers()
        {
            CuttingTool cuttingTool = new()
            {
                FillColor = IdleColor
            };
            cuttingTool.CuttingToolParam.CAMShape = (CAMShapeTool)CuttingToolParam.CAMShape.Clone();
            cuttingTool.ShowNodePoint = ShowNodePoint;
            return cuttingTool;
        }

        public override CommonEnums.EDrawObjectMouseDown GetMouseDownDrawingStatus()
        {
            return CommonEnums.EDrawObjectMouseDown.Done;
        }

        public override string GetInfoAsString()
        {
            return "Cutting tool shape.";
        }

        public override SteelsFab.CadCam.Shared.Graphics.Geometry.RectangleF GetRectangle()
        {
            SteelsFab.CadCam.Shared.Graphics.Geometry.RectangleF boundingRectWOThreshold = GetBoundingRectWOThreshold();
            boundingRectWOThreshold.Inflate(2.0, 2.0);
            return boundingRectWOThreshold;
        }

        public override Envelope GetEnvelope()
        {
            return ScreenUtils.GetPointsEnvelope(CuttingToolParam.CAMShape.GetPolylinePoints(isAllPoints: true));
        }

        public override bool GetPointInShape(ICanvas canvas, UnitPoint point)
        {
            return CuttingToolParam.CAMShape.GetPointInShape(canvas, point);
        }

        public override int IsHitPoint(ICanvas canvas, UnitPoint pointToCheck)
        {
            return CuttingToolParam.CAMShape.IsHitPoint(canvas, pointToCheck);
        }

        public override UnitPoint GetCenterPoint()
        {
            throw new NotSupportedException("The method or operation is not supported.");
        }

        internal override Entity? GetDXFEntity()
        {
            return null;
        }

        public override void GetGCodeEntity(StreamWriter sr, bool hasBevelLead = false, BevelCuttingType bevelCutting = BevelCuttingType.Side)
        {
            CuttingToolParam.CAMShape.GetGCodeEntity(sr);
        }

        public override UnitPoint[] GetPolylinePoints(bool isAllPoints)
        {
            return CuttingToolParam.CAMShape.GetPolylinePoints(isAllPoints);
        }

        public override UnitPoint[] GetPolyLinePointsForDirection()
        {
            return CuttingToolParam.CAMShape.GetPolyLinePointsForDirection();
        }

        public override UnitPoint GetNearestPointOnShape(UnitPoint referencePoint, CommonEnums.ENearestPointType type)
        {
            throw new NotSupportedException("The method or operation is not supported.");
        }

        public override SteelsFab.CadCam.Shared.Graphics.Geometry.RectangleF GetBoundingRectWOThreshold()
        {
            return ScreenUtils.GetRect(CuttingToolParam.CAMShape.GetPolylinePoints(isAllPoints: true));
        }

        public override UnitPoint Minimum()
        {
            throw new NotImplementedException();
        }

        public override UnitPoint Maximum()
        {
            throw new NotImplementedException();
        }

        public override List<EndPointsInfo> GetEndPointsInfo()
        {
            throw new NotImplementedException();
        }

        public override void Move(UnitPoint offSet)
        {
            if (AlignCenter)
            {
                offSet.X -= HalfWidth;
            }
            base.Move(offSet);
        }

        private double GetMarkerRadius()
        {
            return GetRectangle().Width / 4.0;
        }

        public override EntityObject? GetNetDXFEntity()
        {
            return null;
        }

    }
}
