using SteelsCAM.CadCam.CAD.Canvases;
using SteelsCAM.CadCam.CAM.Canvases;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.Shared.Canvases;
using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.DrawingDialogs;
using SteelsCAM.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.CAD.Input.InputParamClasses;
using SteelsCAM.CadCam.Shared.Commands;

namespace SteelsCAM.CadCam.CAD.Commands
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
                CurrentCanvas?.NewDrawingObject is not { ObjectType: CommonEnums.eShape.Dimension } dimension)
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
                    return ShapeFinder.Smethod_9(camCanvas, unitPoint1)?.CAMShapeTool_0;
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
                    case JoinTool join when join.ObjectType == CommonEnums.eShape.JoinTool:
                        {
                            IDrawObject? drawObject2 = Method0(unitPoint1, wpfcommonCanvas1, join.JointToolParameter.DrawingObjects);
                            if (drawObject2 != null)
                            {
                                switch (drawObject2.ObjectType)
                                {
                                    case CommonEnums.eShape.Rectangle:
                                    case CommonEnums.eShape.PolyLine:
                                    case CommonEnums.eShape.Polygon:
                                    case CommonEnums.eShape.CAMShape:
                                    case CommonEnums.eShape.JoinTool:
                                        return GetChildDrawingObject(unitPoint1, drawObject2, wpfcommonCanvas1);
                                    case CommonEnums.eShape.Line or CommonEnums.eShape.Circle or
                                        CommonEnums.eShape.Arc or CommonEnums.eShape.Ellipse or
                                        CommonEnums.eShape.Text or CommonEnums.eShape.ClosedShape or
                                        CommonEnums.eShape.LeadInLeadOut or CommonEnums.eShape.CuttingTool or
                                        CommonEnums.eShape.Arc2 or CommonEnums.eShape.Arc3 or
                                        CommonEnums.eShape.BezierCurve or CommonEnums.eShape.PolyBezierCurve or
                                        CommonEnums.eShape.Remnant or CommonEnums.eShape.Curve or
                                        CommonEnums.eShape.Dimension or CommonEnums.eShape.Insert or
                                        CommonEnums.eShape.Spline or CommonEnums.eShape.MText or
                                        CommonEnums.eShape.RectangleUsingHeightWidth or
                                        CommonEnums.eShape.RectangleUsingStartPointEndPoint or
                                        CommonEnums.eShape.LineUsingInputDialog or
                                        CommonEnums.eShape.CircleUsingInputDialog or
                                        CommonEnums.eShape.PolygonUsingInputDialog or
                                        CommonEnums.eShape.EllipseUsingInputDialog or CommonEnums.eShape.ErrorTool or
                                        CommonEnums.eShape.Point or CommonEnums.eShape.Oval or
                                        CommonEnums.eShape.RadiusSlot or CommonEnums.eShape.CommonCutGuide or
                                        CommonEnums.eShape.CommonCutLeadGuide or
                                        CommonEnums.eShape.CommonCutLeadDirectionGuide or CommonEnums.eShape.Square or
                                        CommonEnums.eShape.EquilateralTriangle or CommonEnums.eShape.Triangle or
                                        CommonEnums.eShape.IrregularShape or CommonEnums.eShape.Image or
                                        CommonEnums.eShape.TextMark:
                                    default:
                                        break;
                                }
                            }
                            return drawObject2;
                        }
                    case CAMShapeTool camShape when camShape.ObjectType == CommonEnums.eShape.CAMShape:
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
                    case { ObjectType: CommonEnums.eShape.Rectangle }:
                    case { ObjectType: CommonEnums.eShape.PolyLine }:
                    case { ObjectType: CommonEnums.eShape.Polygon }:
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

        public virtual bool ShowPropertyDialog()
        {
            return true;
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
