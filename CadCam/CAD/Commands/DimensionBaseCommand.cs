using SteelsFab.CadCam.CAD.Canvases;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Canvases;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsFab.CadCam.CAD.Input.InputParamClasses;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAD.Commands
{
    internal abstract class DimensionBaseCommand : BaseCommand
    {
        protected DrawingProperties? PropertyDialog { get; set; }

        protected CompositeDimensionTool? NewDimensionTool { get; set; }

        [field: CompilerGenerated]
        public CompositeDimensionTool? ExistingObject
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        protected DimensionInputParameter? LocalDimensionInputParameter { get; set; }

        [field: CompilerGenerated]
        protected bool IsEditMode
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        protected virtual void CompleteDimensionTool(CommonCanvas wpfcommonCanvas1)
        {
            if (wpfcommonCanvas1 != null && wpfcommonCanvas1.NewDrawingObject != null)
            {
                wpfcommonCanvas1.NewDrawingObject.CompleteDrawingOperation();
                wpfcommonCanvas1.DataModel.AddObject(wpfcommonCanvas1.DataModel.DimensionLayer, wpfcommonCanvas1.NewDrawingObject);
                wpfcommonCanvas1.NewDrawingObject = null;
                wpfcommonCanvas1.DoInvalidate();
            }
        }

        protected void CancelDimensionCommand(CommandEnums.CommandStatusExtended placementStep)
        {
            if (IsEditMode)
            {
                CloseHiddenPropertyDialog();
                return;
            }

            if (CurrentCommandStatusExtended != placementStep ||
                CurrentCanvas?.NewDrawingObject is not { ObjectType: CommonEnums.EShape.Dimension } dimension)
            {
                return;
            }

            ICanvasLayer layer = CurrentCanvas.DataModel.DimensionLayer;
            IDrawObject? provisionalObject = layer.Objects.FirstOrDefault(item => item.Id == dimension.Id);
            if (provisionalObject != null)
            {
                layer.DeleteObject(provisionalObject);
            }
        }

        internal void CloseHiddenPropertyDialog()
        {
            if (PropertyDialog is not { IsHidden: true } dialog)
            {
                return;
            }

            PropertyDialog = null;
            dialog.Close();
        }

        protected virtual IDrawObject? GetDrawingObjectToMeasure(UnitPoint unitPoint1, CommonCanvas wpfcommonCanvas1)
        {
            if (!unitPoint1.IsEmpty && wpfcommonCanvas1 != null)
            {
                if (wpfcommonCanvas1 is CadCanvas)
                {
                    foreach (IDrawObject activeDrawingObject in wpfcommonCanvas1.DataModel.ActiveDrawingObjects)
                    {
                        if (activeDrawingObject.PointInObject(wpfcommonCanvas1, unitPoint1))
                        {
                            return activeDrawingObject;
                        }
                    }
                }
                else if (wpfcommonCanvas1 is CamCanvas camCanvas)
                {
                    return ShapeFinder.FindBorderHit(camCanvas, unitPoint1)?.CAMShapeTool_0;
                }
            }
            return null;
        }

        protected static IDrawObject? GetChildDrawingObject(UnitPoint unitPoint1, IDrawObject? idrawObject0, CommonCanvas wpfcommonCanvas1)
        {
            if (idrawObject0 != null && wpfcommonCanvas1 != null)
            {
                switch (idrawObject0)
                {
                    case JoinTool join when join.ObjectType == CommonEnums.EShape.JoinTool:
                        {
                            IDrawObject? drawObject2 = Method0(unitPoint1, wpfcommonCanvas1, join.JointToolParameter.DrawingObjects);
                            if (drawObject2 != null)
                            {
                                switch (drawObject2.ObjectType)
                                {
                                    case CommonEnums.EShape.Rectangle:
                                    case CommonEnums.EShape.PolyLine:
                                    case CommonEnums.EShape.Polygon:
                                    case CommonEnums.EShape.CAMShape:
                                    case CommonEnums.EShape.JoinTool:
                                        return GetChildDrawingObject(unitPoint1, drawObject2, wpfcommonCanvas1);
                                    case CommonEnums.EShape.Line or CommonEnums.EShape.Circle or
                                        CommonEnums.EShape.Arc or CommonEnums.EShape.Ellipse or
                                        CommonEnums.EShape.Text or CommonEnums.EShape.ClosedShape or
                                        CommonEnums.EShape.LeadInLeadOut or CommonEnums.EShape.CuttingTool or
                                        CommonEnums.EShape.Arc2 or CommonEnums.EShape.Arc3 or
                                        CommonEnums.EShape.BezierCurve or CommonEnums.EShape.PolyBezierCurve or
                                        CommonEnums.EShape.Remnant or CommonEnums.EShape.Curve or
                                        CommonEnums.EShape.Dimension or CommonEnums.EShape.Insert or
                                        CommonEnums.EShape.Spline or CommonEnums.EShape.MText or
                                        CommonEnums.EShape.RectangleUsingHeightWidth or
                                        CommonEnums.EShape.RectangleUsingStartPointEndPoint or
                                        CommonEnums.EShape.LineUsingInputDialog or
                                        CommonEnums.EShape.CircleUsingInputDialog or
                                        CommonEnums.EShape.PolygonUsingInputDialog or
                                        CommonEnums.EShape.EllipseUsingInputDialog or CommonEnums.EShape.ErrorTool or
                                        CommonEnums.EShape.Point or CommonEnums.EShape.Oval or
                                        CommonEnums.EShape.RadiusSlot or CommonEnums.EShape.CommonCutGuide or
                                        CommonEnums.EShape.CommonCutLeadGuide or
                                        CommonEnums.EShape.CommonCutLeadDirectionGuide or CommonEnums.EShape.Square or
                                        CommonEnums.EShape.EquilateralTriangle or CommonEnums.EShape.Triangle or
                                        CommonEnums.EShape.IrregularShape or CommonEnums.EShape.Image or
                                        CommonEnums.EShape.TextMark:
                                    default:
                                        break;
                                }
                            }
                            return drawObject2;
                        }
                    case CAMShapeTool camShape when camShape.ObjectType == CommonEnums.EShape.CAMShape:
                        {
                            CAMShapeTool cAMShapeTool = camShape;
                            IDrawObject? drawObject = Method_1(unitPoint1, cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer, wpfcommonCanvas1);
                            if (drawObject != null)
                            {
                                return drawObject;
                            }
                            List<CloseShapeTool> closedShapeInnerObjects = cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects;
                            int num = 0;
                            while (true)
                            {
                                if (num >= closedShapeInnerObjects.Count)
                                {
                                    return null;
                                }
                                CloseShapeTool closeShapeTool_ = closedShapeInnerObjects[num];
                                drawObject = Method_1(unitPoint1, closeShapeTool_, wpfcommonCanvas1);
                                if (drawObject != null)
                                {
                                    break;
                                }
                                num++;
                            }
                            return drawObject;
                        }
                    default:
                        return null;
                    case { ObjectType: CommonEnums.EShape.Rectangle }:
                    case { ObjectType: CommonEnums.EShape.PolyLine }:
                    case { ObjectType: CommonEnums.EShape.Polygon }:
                        {
                            List<IDrawObject> lines = PolyLineTool.GetLines(idrawObject0.GetPolylinePoints(isAllPoints: true));
                            if (lines.IsNullOrEmpty())
                            {
                                return null;
                            }
                            foreach (IDrawObject item in lines)
                            {
                                if (item.PointInObject(wpfcommonCanvas1, unitPoint1))
                                {
                                    return item;
                                }
                            }
                            return null;
                        }
                }
            }
            return null;
        }

        private static IDrawObject? Method0(UnitPoint unitPoint_1, CommonCanvas wpfcommonCanvas_1, List<IDrawObject> list_0)
        {
            if (list_0.IsNullOrEmpty())
            {
                return null;
            }
            int num = 0;
            IDrawObject drawObject;
            while (true)
            {
                if (num < list_0.Count)
                {
                    drawObject = list_0[num];
                    if (drawObject.PointInObject(wpfcommonCanvas_1, unitPoint_1))
                    {
                        break;
                    }
                    num++;
                    continue;
                }
                return null;
            }
            return drawObject;
        }

        private static IDrawObject? Method_1(UnitPoint unitPoint_1, CloseShapeTool? closeShapeTool_0, CommonCanvas wpfcommonCanvas_1)
        {
            if (closeShapeTool_0 == null)
            {
                return null;
            }
            IDrawObject? drawObject = Method2(unitPoint_1, closeShapeTool_0, wpfcommonCanvas_1);
            if (drawObject != null)
            {
                return drawObject;
            }
            drawObject = Method2(unitPoint_1, closeShapeTool_0.TopBevelCloseShape, wpfcommonCanvas_1);
            return drawObject ?? Method2(unitPoint_1, closeShapeTool_0.BottomBevelCloseShape, wpfcommonCanvas_1);
        }

        private static IDrawObject? Method2(UnitPoint unitPoint_1, CloseShapeTool? closeShapeTool_0, CommonCanvas wpfcommonCanvas_1)
        {
            return closeShapeTool_0 == null ? null : Method0(unitPoint_1, wpfcommonCanvas_1, closeShapeTool_0.CloseShapeParam.DrawingObjects);
        }

        public virtual void UpdateRuntimeDimensionTool()
        {
        }

        protected abstract void ResetCommandAndData();

        public bool ShowPropertyDialog()
        {
            if (PropertyDialog == null)
            {
                return false;
            }
            bool value;
            if (!(value = PropertyDialog.ShowModal()))
            {
                if (!PropertyDialog.IsHidden && PropertyDialog.ResumeEmbedded == null)
                {
                    ResetCommandAndData();
                }
                return value;
            }
            return value;
        }

        protected void SetUpdatedParameter(CompositeDimensionTool dimensionToolV71)
        {
            ArgumentNullException.ThrowIfNull(dimensionToolV71);
            if (LocalDimensionInputParameter is { } input)
            {
                input.UpdatedDimensionParameter = dimensionToolV71.ShapeParam;
            }
        }

        [MemberNotNullWhen(true, nameof(LocalDimensionInputParameter))]
        protected bool TryReadDimensionInput()
        {
            if (PropertyDialog?.CurrentControl?.InputParameter is not DimensionInputParameter input)
            {
                return false;
            }
            LocalDimensionInputParameter = input;
            return true;
        }

        protected static bool IsPointChanged(UnitPoint unitPoint1, UnitPoint unitPoint2)
        {
            return !unitPoint1.EqualsInPrecision(unitPoint2, 0.1);
        }

        public void ResetData()
        {
            CloseHiddenPropertyDialog();
            ExistingObject = null;
            PropertyDialog = null;
            LocalDimensionInputParameter = null;
            NewDimensionTool = null;
            CurrentCanvas.SetCommand(new SelectCommand());
        }
    }
}
