using SteelsCAM.CadCam.CAM.Bevel;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using netDxf.Entities;
using SteelsCAM.CadCam.Shared.DXFLibrary;
using ProtoBuf;

namespace SteelsCAM.CadCam.CAM.Lead
{
    [Serializable]
    [ProtoContract]
    internal class CuttingTool : IDrawObject
    {
        [ProtoMember(1)]
        private bool mIsValidCuttingToolShape = true;

        [ProtoMember(2)]
        private Color mFillColor;

        [ProtoMember(3)]
        private Color mIdleColor = Color.Gray;

        [ProtoMember(4)]
        private Color mMovingColor = Color.Yellow;

        [ProtoMember(5)]
        private Color mCuttingColor = Color.Red;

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

        public bool IsValidCuttingToolShape
        {
            get => mIsValidCuttingToolShape; set => mIsValidCuttingToolShape = value;
        }

        public Color FillColor
        {
            get => mFillColor; set => mFillColor = value;
        }

        public Color IdleColor
        {
            get => mIdleColor; set => mIdleColor = value;
        }

        public Color MovingColor
        {
            get => mMovingColor; set => mMovingColor = value;
        }

        public Color CuttingColor
        {
            get => mCuttingColor; set => mCuttingColor = value;
        }

        public double HalfWidth
        {
            get
            {
                if (halfWidth == 0.0)
                {
                    halfWidth = Method0();
                }
                return halfWidth;
            }
        }

        public override bool IsCloseShape => true;

        public override CommonEnums.eShape ObjectType => CommonEnums.eShape.CuttingTool;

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

        public override CommonEnums.eDrawObjectMouseDown GetMouseDownDrawingStatus()
        {
            return CommonEnums.eDrawObjectMouseDown.Done;
        }

        public override string GetInfoAsString()
        {
            return "Cutting tool shape.";
        }

        public override SteelsCAM.CadCam.Shared.Graphics.Geometry.RectangleF GetRectangle()
        {
            SteelsCAM.CadCam.Shared.Graphics.Geometry.RectangleF boundingRectWOThreshold = GetBoundingRectWOThreshold();
            boundingRectWOThreshold.Inflate(2.0, 2.0);
            return boundingRectWOThreshold;
        }

        public override Envelope GetEnvelope()
        {
            return ScreenUtils.Smethod_4(CuttingToolParam.CAMShape.GetPolylinePoints(isAllPoints: true));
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

        public override UnitPoint GetNearestPointOnShape(UnitPoint referencePoint, CommonEnums.eNearestPointType type)
        {
            throw new NotSupportedException("The method or operation is not supported.");
        }

        public override SteelsCAM.CadCam.Shared.Graphics.Geometry.RectangleF GetBoundingRectWOThreshold()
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

        private double Method0()
        {
            return GetRectangle().Width / 4.0;
        }

        public override EntityObject? GetNetDXFEntity()
        {
            return null;
        }

    }
}
