using SteelsFab.CadCam.CAD.Canvases;
using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.Rendering;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using SteelsFab.Data;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using netDxf;
using netDxf.Entities;
using SteelsFab.CadCam.Shared.DXFLibrary;
using ProtoBuf;

namespace SteelsFab.CadCam.Shared.Core
{
    [ProtoContract(SkipConstructor = true)]
    internal class InsertTool : IDrawObject
    {
        private static int number = -1;

        public InsertParameter InsertParam => (InsertParameter)ShapeParam;

        public override bool IsCloseShape => false;

        public override CommonEnums.EShape ObjectType => CommonEnums.EShape.Insert;

        public override int MaxDrawingPoints => 1;

        private InsertTool(InsertParameter insertParameter)
        {
            ShapeParam = new InsertParameter(insertParameter);
        }

        public static InsertTool GetInsert(InsertParameter insertParameter)
        {
            return new InsertTool(insertParameter);
        }

        public override List<EndPointsInfo> GetEndPointsInfo()
        {
            if (InsertParam.InsertObjects == null)
            {
                return [];
            }

            List<EndPointsInfo> endpoints = [];
            foreach (IDrawObject insertObject in InsertParam.InsertObjects)
            {
                if (insertObject?.GetEndPointsInfo() is { } childEndpoints)
                {
                    endpoints.AddRange(childEndpoints);
                }
            }
            return endpoints;
        }

        protected override IDrawObject CloneMembers()
        {
            InsertTool insert = GetInsert(InsertParam);
            insert.OperationMode = OperationMode;
            return insert;
        }

        public override CommonEnums.EDrawObjectMouseDown GetMouseDownDrawingStatus()
        {
            return CommonEnums.EDrawObjectMouseDown.DoneRepeatNew;
        }

        public override void DrawShapeDx(CanvasRenderTarget target, ICanvas canvas, Avalonia.Media.IBrush lineBrush, Avalonia.Media.IDashStyle? strokeStyle, float strokeWidth)
        {
            foreach (IDrawObject insertObject in InsertParam.InsertObjects)
            {
                if (canvas is not CadCanvas || !insertObject.IsDxfHidden)
                {
                    insertObject.DrawShapeDx(target, canvas, lineBrush, strokeStyle, strokeWidth);
                }
            }
        }

        public override string GetInfoAsString()
        {
            return $"Insert Block: {InsertParam.InsertObjects.Count} objects";
        }

        public override RectangleF GetRectangle()
        {
            return RectangleHelper.GetBoundingRectangle(InsertParam.InsertObjects);
        }

        public override Envelope GetEnvelope()
        {
            return ScreenUtils.GetObjectsEnvelope(InsertParam.InsertObjects);
        }

        public override bool GetPointInShape(ICanvas canvas, UnitPoint point)
        {
            return InsertParam.InsertObjects.Any(drawObject => drawObject.GetPointInShape(canvas, point));
        }

        public override int IsHitPoint(ICanvas canvas, UnitPoint pointToCheck)
        {
            int hitIndex = -1;
            _ = InsertParam.InsertObjects.Any(drawObject => (hitIndex = drawObject.IsHitPoint(canvas, pointToCheck)) != -1);
            return hitIndex;
        }

        public override UnitPoint GetCenterPoint()
        {
            return InsertParam.InsertObjects == null || InsertParam.InsertObjects.Count == 0
                ? UnitPoint.Empty
                : RectangleHelper.RectangleCenterPoint(RectangleHelper.GetBoundingRectangleLight(InsertParam.InsertObjects));
        }

        internal Block GetDXFBlock()
        {
            Block block = new();
            block.SetName("*U" + number);
            block.SetHandle(number.ToString(System.Globalization.CultureInfo.CurrentCulture));
            block.SetLayer("Insert");
            foreach (IDrawObject insertObject in InsertParam.InsertObjects)
            {
                _ = block.AddChild(insertObject.GetDXFEntity());
            }
            block.EndGroup = new DxfGroup(0, CommonEnums.EDXFSections.ENDBLK);
            return block;
        }

        internal override Entity GetDXFEntity()
        {
            number++;
            string block = "*U" + number;
            return new DXFLibrary.Insert(block, InsertParam.StartX, InsertParam.StartY, "0");
        }

        public override void GetGCodeEntity(StreamWriter sr, bool hasBevelLead = false, BevelCuttingType bevelCutting = BevelCuttingType.Side)
        {
            if (sr == null || InsertParam.InsertObjects == null)
            {
                return;
            }

            foreach (IDrawObject insertObject in InsertParam.InsertObjects)
            {
                insertObject?.GetGCodeEntity(sr, hasBevelLead, bevelCutting);
            }
        }

        public override UnitPoint[] GetPolylinePoints(bool isAllPoints)
        {
            return InsertParam.InsertObjects == null
                ? []
                : [.. InsertParam.InsertObjects
                .Where(insertObject => insertObject != null)
                .SelectMany(insertObject => insertObject.GetPolylinePoints(isAllPoints) ?? [])];
        }

        public override UnitPoint[] GetPolyLinePointsForDirection()
        {
            return GetPolylinePoints(isAllPoints: false);
        }

        public override UnitPoint GetNearestPointOnShape(UnitPoint referencePoint, CommonEnums.ENearestPointType type)
        {
            UnitPoint nearest = UnitPoint.Empty;
            double nearestDistance = double.PositiveInfinity;
            if (InsertParam.InsertObjects == null)
            {
                return nearest;
            }

            foreach (IDrawObject insertObject in InsertParam.InsertObjects)
            {
                if (insertObject == null)
                {
                    continue;
                }

                UnitPoint nearestPointOnShape = insertObject.GetNearestPointOnShape(referencePoint, type);
                if (!nearestPointOnShape.IsEmpty && !nearestPointOnShape.IsNull)
                {
                    double distance = PointHelper.Distance(referencePoint, nearestPointOnShape);
                    if (distance < nearestDistance)
                    {
                        nearest = nearestPointOnShape;
                        nearestDistance = distance;
                    }
                }
            }
            return nearest;
        }

        public override UnitPoint Minimum()
        {
            try
            {
                double minimumX = InsertParam.InsertObjects.Min(drawObject => drawObject.Minimum().XWhole);
                double minimumY = InsertParam.InsertObjects.Min(otherDrawObject => otherDrawObject.Minimum().YWhole);
                return new UnitPoint(minimumX, minimumY);
            }
            catch (Exception caught) when (ErrorPolicy.IsRecoverable(caught))
            {
                return UnitPoint.Empty;
            }
        }

        public override UnitPoint Maximum()
        {
            try
            {
                double maximumX = InsertParam.InsertObjects.Max(drawObject => drawObject.Maximum().XWhole);
                double maximumY = InsertParam.InsertObjects.Max(otherDrawObject => otherDrawObject.Maximum().YWhole);
                return new UnitPoint(maximumX, maximumY);
            }
            catch (Exception caught) when (ErrorPolicy.IsRecoverable(caught))
            {
                return UnitPoint.Empty;
            }
        }

        public override void Move(UnitPoint offSet)
        {
            InsertParam.InsertObjects.ForEach(drawObject =>
            {
                drawObject.Move(offSet);
            });
            InsertParam.SetDirty(isDirty: true);
        }

        public override void RotateShape(double degree, UnitPoint referencePoint)
        {
            InsertParam.InsertObjects.ForEach(drawObject =>
            {
                drawObject.RotateShape(degree, referencePoint);
            });
            InsertParam.SetDirty(isDirty: true);
        }

        public override EntityObject GetNetDXFEntity()
        {
            IEnumerable<EntityObject> entities = InsertParam.InsertObjects
                .Select(shape => DxfImportExport.GetNetDxfEntityWithDisplay(shape, inBlock: true))
                .OfType<EntityObject>();
            netDxf.Blocks.Block block = new("U" + System.Threading.Interlocked.Increment(ref number), entities);
            return new netDxf.Entities.Insert(block, new Vector2(InsertParam.StartX, InsertParam.StartY))
            {
                Layer = new netDxf.Tables.Layer("Insert")
            };
        }

    }
}
