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

        [CompilerGenerated]
        private CompositeDimensionTool dimensionToolV7_0;

        [CompilerGenerated]
        private bool bool_3;

        public CompositeDimensionTool ExistingObject
        {
            [CompilerGenerated]
            get
            {
                return dimensionToolV7_0;
            }
            [CompilerGenerated]
            set
            {
                dimensionToolV7_0 = value;
            }
        }

        protected DimensionInputParameter LocalDimensionInputParameter { get; set; }

        protected bool IsEditMode
        {
            [CompilerGenerated]
            get
            {
                return bool_3;
            }
            [CompilerGenerated]
            set
            {
                bool_3 = value;
            }
        }

        protected virtual void CompleteDimensionTool(CommonCanvas wpfcommonCanvas_1)
        {
            if (wpfcommonCanvas_1 != null && wpfcommonCanvas_1.NewDrawingObject != null)
            {
                wpfcommonCanvas_1.NewDrawingObject.CompleteDrawingOperation();
                wpfcommonCanvas_1.DataModel.AddObject(wpfcommonCanvas_1.DataModel.DimensionLayer, wpfcommonCanvas_1.NewDrawingObject);
                wpfcommonCanvas_1.NewDrawingObject = null;
                wpfcommonCanvas_1.DoInvalidate();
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
            IDrawObject provisionalObject = layer.Objects.FirstOrDefault(item => item.Id == dimension.Id);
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

        protected virtual IDrawObject GetDrawingObjectToMeasure(UnitPoint unitPoint_1, CommonCanvas wpfcommonCanvas_1)
        {
            if (!unitPoint_1.IsEmpty && wpfcommonCanvas_1 != null)
            {
                if (wpfcommonCanvas_1 is CadCanvas)
                {
                    foreach (IDrawObject activeDrawingObject in wpfcommonCanvas_1.DataModel.ActiveDrawingObjects)
                    {
                        if (activeDrawingObject.PointInObject(wpfcommonCanvas_1, unitPoint_1))
                        {
                            return activeDrawingObject;
                        }
                    }
                }
                else if (wpfcommonCanvas_1 is CamCanvas)
                {
                    return ShapeFinder.smethod_9(wpfcommonCanvas_1 as CamCanvas, unitPoint_1)?.CAMShapeTool_0;
                }
                return null;
            }
            return null;
        }

        protected IDrawObject GetChildDrawingObject(UnitPoint unitPoint_1, IDrawObject idrawObject_0, CommonCanvas wpfcommonCanvas_1)
        {
            if (idrawObject_0 != null && wpfcommonCanvas_1 != null)
            {
                switch (idrawObject_0.ObjectType)
                {
                    case CommonEnums.eShape.JoinTool:
                        {
                            IDrawObject drawObject2 = method_0(unitPoint_1, wpfcommonCanvas_1, (idrawObject_0 as JoinTool).JointToolParameter.DrawingObjects);
                            if (drawObject2 != null)
                            {
                                switch (drawObject2.ObjectType)
                                {
                                    case CommonEnums.eShape.Rectangle:
                                    case CommonEnums.eShape.PolyLine:
                                    case CommonEnums.eShape.Polygon:
                                    case CommonEnums.eShape.CAMShape:
                                    case CommonEnums.eShape.JoinTool:
                                        return GetChildDrawingObject(unitPoint_1, drawObject2, wpfcommonCanvas_1);
                                }
                            }
                            return drawObject2;
                        }
                    case CommonEnums.eShape.CAMShape:
                        {
                            CAMShapeTool cAMShapeTool = idrawObject_0 as CAMShapeTool;
                            IDrawObject drawObject = method_1(unitPoint_1, cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer, wpfcommonCanvas_1);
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
                                drawObject = method_1(unitPoint_1, closeShapeTool_, wpfcommonCanvas_1);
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
                    case CommonEnums.eShape.Rectangle:
                    case CommonEnums.eShape.PolyLine:
                    case CommonEnums.eShape.Polygon:
                        {
                            List<IDrawObject> lines = PolyLineTool.GetLines(idrawObject_0.GetPolylinePoints(isAllPoints: true));
                            if (lines.IsNullOrEmpty())
                            {
                                return null;
                            }
                            foreach (IDrawObject item in lines)
                            {
                                if (item.PointInObject(wpfcommonCanvas_1, unitPoint_1))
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

        private IDrawObject method_0(UnitPoint unitPoint_1, CommonCanvas wpfcommonCanvas_1, List<IDrawObject> list_0)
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

        private IDrawObject method_1(UnitPoint unitPoint_1, CloseShapeTool closeShapeTool_0, CommonCanvas wpfcommonCanvas_1)
        {
            if (closeShapeTool_0 == null)
            {
                return null;
            }
            IDrawObject drawObject = method_2(unitPoint_1, closeShapeTool_0, wpfcommonCanvas_1);
            if (drawObject != null)
            {
                return drawObject;
            }
            drawObject = method_2(unitPoint_1, closeShapeTool_0.TopBevelCloseShape, wpfcommonCanvas_1);
            if (drawObject != null)
            {
                return drawObject;
            }
            drawObject = method_2(unitPoint_1, closeShapeTool_0.BottomBevelCloseShape, wpfcommonCanvas_1);
            if (drawObject != null)
            {
                return drawObject;
            }
            return null;
        }

        private IDrawObject method_2(UnitPoint unitPoint_1, CloseShapeTool closeShapeTool_0, CommonCanvas wpfcommonCanvas_1)
        {
            if (closeShapeTool_0 == null)
            {
                return null;
            }
            return method_0(unitPoint_1, wpfcommonCanvas_1, closeShapeTool_0.CloseShapeParam.DrawingObjects);
        }

        public virtual void UpdateRuntimeDimensionTool()
        {
        }

        public virtual bool ShowPropertyDialog()
        {
            return true;
        }

        protected void SetUpdatedParameter(CompositeDimensionTool dimensionToolV7_1)
        {
            LocalDimensionInputParameter.UpdatedDimensionParameter = dimensionToolV7_1.ShapeParam;
        }

        protected DimensionInputParameter GetDataFromPropertyDialog()
        {
            if (propertyDialog.CurrentControl == null)
            {
                return null;
            }
            return propertyDialog.CurrentControl.GetUpdatedParameters() as DimensionInputParameter;
        }

        protected bool IsPointChanged(UnitPoint unitPoint_1, UnitPoint unitPoint_2)
        {
            return !unitPoint_1.EqualsInPrecision(unitPoint_2, 0.1);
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
