using SteelsCAM.CadCam.CAD.Canvases;
using SteelsCAM.CadCam.CAM.Bevel;
using SteelsCAM.CadCam.Shared.Graphics.Geometry;
using SteelsCAM.CadCam.Shared.Rendering;
using SteelsCAM.CadCam.Shared.ShapeHelpers;
using SteelsCAM.Data;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using netDxf;
using netDxf.Entities;
using SteelsCAM.CadCam.Shared.DXFLibrary;
using ProtoBuf;

namespace SteelsCAM.CadCam.Shared.Core
{
    [ProtoContract(SkipConstructor = true)]
    internal class InsertTool : IDrawObject
    {
        private static int int_0 = -1;

        public InsertParameter InsertParam => (InsertParameter)ShapeParam;

        public override bool IsCloseShape => false;

        public override CommonEnums.eShape ObjectType => CommonEnums.eShape.Insert;

        public override int MaxDrawingPoints => 1;

        private InsertTool(InsertParameter insertParameter_0)
        {
            ShapeParam = new InsertParameter(insertParameter_0);
        }

        public static InsertTool GetInsert(InsertParameter insertParameter0)
        {
            return new InsertTool(insertParameter0);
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

        public override CommonEnums.eDrawObjectMouseDown GetMouseDownDrawingStatus()
        {
            return CommonEnums.eDrawObjectMouseDown.DoneRepeatNew;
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
            return ScreenUtils.Smethod5(InsertParam.InsertObjects);
        }

        public override bool GetPointInShape(ICanvas canvas, UnitPoint point)
        {
            return InsertParam.InsertObjects.Any(idrawObject_0 => idrawObject_0.GetPointInShape(canvas, point));
        }

        public override int IsHitPoint(ICanvas canvas, UnitPoint pointToCheck)
        {
            int int_0 = -1;
            _ = InsertParam.InsertObjects.Any(idrawObject_0 => (int_0 = idrawObject_0.IsHitPoint(canvas, pointToCheck)) != -1);
            return int_0;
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
            block.SetName("*U" + int_0);
            block.SetHandle(int_0.ToString(System.Globalization.CultureInfo.CurrentCulture));
            block.SetLayer("Insert");
            foreach (IDrawObject insertObject in InsertParam.InsertObjects)
            {
                _ = block.AddChild(insertObject.GetDXFEntity());
            }
            block.data_1 = new DXFLibrary.DxfGroup(0, CommonEnums.eDXFSections.ENDBLK);
            return block;
        }

        internal override Entity GetDXFEntity()
        {
            int_0++;
            string string_ = "*U" + int_0;
            return new DXFLibrary.Insert(string_, InsertParam.StartX, InsertParam.StartY, "0");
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

        public override UnitPoint GetNearestPointOnShape(UnitPoint referencePoint, CommonEnums.eNearestPointType type)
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
                double double_ = InsertParam.InsertObjects.Min(idrawObject_0 => idrawObject_0.Minimum().XWhole);
                double double_2 = InsertParam.InsertObjects.Min(idrawObject_0 => idrawObject_0.Minimum().YWhole);
                return new UnitPoint(double_, double_2);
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
                double double_ = InsertParam.InsertObjects.Max(idrawObject_0 => idrawObject_0.Maximum().XWhole);
                double double_2 = InsertParam.InsertObjects.Max(idrawObject_0 => idrawObject_0.Maximum().YWhole);
                return new UnitPoint(double_, double_2);
            }
            catch (Exception caught) when (ErrorPolicy.IsRecoverable(caught))
            {
                return UnitPoint.Empty;
            }
        }

        public override void Move(UnitPoint offSet)
        {
            InsertParam.InsertObjects.ForEach(idrawObject_0 =>
            {
                idrawObject_0.Move(offSet);
            });
            InsertParam.SetDirty(isDirty: true);
        }

        public override void RotateShape(double degree, UnitPoint referencePoint)
        {
            InsertParam.InsertObjects.ForEach(idrawObject_0 =>
            {
                idrawObject_0.RotateShape(degree, referencePoint);
            });
            InsertParam.SetDirty(isDirty: true);
        }

        public override EntityObject GetNetDXFEntity()
        {
            IEnumerable<EntityObject> entities = InsertParam.InsertObjects
                .Select(shape => DXFImportExportExtended.GetNetDxfEntityWithDisplay(shape, inBlock: true))
                .OfType<EntityObject>();
            netDxf.Blocks.Block block = new("U" + System.Threading.Interlocked.Increment(ref int_0), entities);
            return new netDxf.Entities.Insert(block, new Vector2(InsertParam.StartX, InsertParam.StartY))
            {
                Layer = new netDxf.Tables.Layer("Insert")
            };
        }

    }
}
