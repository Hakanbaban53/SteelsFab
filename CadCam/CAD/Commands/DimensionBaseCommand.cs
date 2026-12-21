using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.DrawingHelperForms.InputParamClasses;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.Canvases;
using SteelsCAM.CadCam.DrawingDialogs;

namespace SteelsCAM.CadCam.Command
{
    public abstract class DimensionBaseCommand : BaseCommand
    {
        protected DrawingProperties propertyDialog;

        protected CompositeDimensionTool newDimensionTool;

        [field: CompilerGenerated]
        public CompositeDimensionTool ExistingObject
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        protected DimensionInputParameter LocalDimensionInputParameter { get; set; }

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
            if (propertyDialog is not { IsHidden: true } dialog)
            {
                return;
            }

            propertyDialog = null;
            dialog.Close();
        }

        protected virtual IDrawObject GetDrawingObjectToMeasure(UnitPoint unitPoint1, CommonCanvas wpfcommonCanvas1)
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
                else if (wpfcommonCanvas1 is CamCanvas)
                {
                    return ShapeFinder.smethod_9(wpfcommonCanvas1 as CamCanvas, unitPoint1)?.CAMShapeTool_0;
                }
                return null;
            }
            return null;
        }

        protected static IDrawObject GetChildDrawingObject(UnitPoint unitPoint1, IDrawObject idrawObject0, CommonCanvas wpfcommonCanvas1)
        {
            if (idrawObject0 != null && wpfcommonCanvas1 != null)
            {
                switch (idrawObject0)
                {
                    case JoinTool join when join.ObjectType == CommonEnums.eShape.JoinTool:
                        {
                            IDrawObject? drawObject2 = method_0(unitPoint1, wpfcommonCanvas1, join.JointToolParameter.DrawingObjects);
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
                                }
                            }
                            return drawObject2;
                        }
                    case CAMShapeTool camShape when camShape.ObjectType == CommonEnums.eShape.CAMShape:
                        {
                            CAMShapeTool cAMShapeTool = camShape;
                            IDrawObject? drawObject = method_1(unitPoint1, cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer, wpfcommonCanvas1);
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
                                drawObject = method_1(unitPoint1, closeShapeTool_, wpfcommonCanvas1);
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

        private static IDrawObject? method_0(UnitPoint unitPoint_1, CommonCanvas wpfcommonCanvas_1, List<IDrawObject> list_0)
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

        private static IDrawObject? method_1(UnitPoint unitPoint_1, CloseShapeTool? closeShapeTool_0, CommonCanvas wpfcommonCanvas_1)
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
            if (drawObject != null)
            {
                return drawObject;
            }
            drawObject = Method2(unitPoint_1, closeShapeTool_0.BottomBevelCloseShape, wpfcommonCanvas_1);
            return drawObject ?? null;
        }

        private static IDrawObject? Method2(UnitPoint unitPoint_1, CloseShapeTool closeShapeTool_0, CommonCanvas wpfcommonCanvas_1)
        {
            return closeShapeTool_0 == null ? null : method_0(unitPoint_1, wpfcommonCanvas_1, closeShapeTool_0.CloseShapeParam.DrawingObjects);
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
            System.ArgumentNullException.ThrowIfNull(dimensionToolV71);
            LocalDimensionInputParameter.UpdatedDimensionParameter = dimensionToolV71.ShapeParam;
        }

        protected DimensionInputParameter GetDataFromPropertyDialog()
        {
            return propertyDialog.CurrentControl == null ? null : propertyDialog.CurrentControl.GetUpdatedParameters() as DimensionInputParameter;
        }

        protected static bool IsPointChanged(UnitPoint unitPoint1, UnitPoint unitPoint2)
        {
            return !unitPoint1.EqualsInPrecision(unitPoint2, 0.1);
        }

        public void ResetData()
        {
            CloseHiddenPropertyDialog();
            ExistingObject = null;
            propertyDialog = null;
            CurrentCanvas.SetCommand(new SelectCommand());
            CurrentCanvas.NewDrawingObject = null;
        }
    }
}
