using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.UndoRedo;
using SteelsCAM.CadCam.Canvases;
using MessageBoxButtons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;

namespace SteelsCAM.CadCam.Command
{
    public class RotateCommand : BaseCommand
    {
        private class Class2090
        {
            [CompilerGenerated]
            private string string_0;

            [CompilerGenerated]
            private double double_0;

            [CompilerGenerated]
            private Dictionary<int, LeadPoint> dictionary_0;

            public string String_0
            {
                [CompilerGenerated]
                get
                {
                    return string_0;
                }
                [CompilerGenerated]
                set
                {
                    string_0 = value;
                }
            }

            public double Double_0
            {
                [CompilerGenerated]
                get
                {
                    return double_0;
                }
                [CompilerGenerated]
                set
                {
                    double_0 = value;
                }
            }

            public Dictionary<int, LeadPoint> Dictionary_0
            {
                [CompilerGenerated]
                get
                {
                    return dictionary_0;
                }
                [CompilerGenerated]
                set
                {
                    dictionary_0 = value;
                }
            }
        }

        public bool IsRotateWithMouse;
        private UnitPoint unitPoint_1;
        private EventHandler eventHandler_0;

        private double double_1;

        private UnitPoint unitPoint_2;

        private UnitPoint unitPoint_3 = UnitPoint.Null;

        private bool bool_3;

        private List<Class2090> list_0;

        private List<CAMShapeTool> list_1;

        public event EventHandler OnManualNestingPartRotated
        {
            add
            {
                EventHandler eventHandler = eventHandler_0;
                EventHandler eventHandler2;
                do
                {
                    eventHandler2 = eventHandler;
                    EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
                    eventHandler = Interlocked.CompareExchange(ref eventHandler_0, value2, eventHandler2);
                }
                while ((object)eventHandler != eventHandler2);
            }
            remove
            {
                EventHandler eventHandler = eventHandler_0;
                EventHandler eventHandler2;
                do
                {
                    eventHandler2 = eventHandler;
                    EventHandler value2 = (EventHandler)Delegate.Remove(eventHandler2, value);
                    eventHandler = Interlocked.CompareExchange(ref eventHandler_0, value2, eventHandler2);
                }
                while ((object)eventHandler != eventHandler2);
            }
        }

        public override void Execute()
        {
            if (CanExecute())
            {
                method_0();
            }
        }

        public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            if (CanExecute())
            {
                MousePoint = mousePoint;
                if (commandSenderType == CommandEnums.CommandSenderType.MouseMove)
                {
                    method_0();
                }
                else
                {
                    DeleteGuideLine();
                    method_11();
                    CAxisHelper.ShowInvalidCAxisWarningMessage(CurrentCanvas);
                    CurrentCanvas.SetCommand(new NoneCommand());
                }
                CurrentCanvas.SetCurrentOperationStatus(CurrentOperationStatus);
            }
        }

        public override void Cancel()
        {
            if (CurrentCanvas != null && CurrentCanvas is CamCanvas)
            {
                method_11();
            }
        }

        public override bool CanExecute()
        {
            if (CurrentCanvas == null)
            {
                return false;
            }
            if (CurrentCanvas.DataModel.SelectedCount == 0)
            {
                Common.ShowMessage(CommonFunction.GetUIMessage("SELECTION_ERROR_SELECTSHAPE"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                CurrentCanvas.SetCommand(new NoneCommand());
                return false;
            }
            return true;
        }

        public RotateCommand(bool bool_4)
        {
            IsRotateWithMouse = bool_4;
            bool_3 = false;
        }

        private void method_0()
        {
            if (!(CurrentCanvas is CamCanvas))
            {
                return;
            }
            if (IsRotateWithMouse)
            {
                if (!bool_3)
                {
                    List<CAMShapeTool> list = CurrentCanvas.DataModel.SelectedObjects.OfType<CAMShapeTool>().ToList();
                    if (list != null && list.Count > 0)
                    {
                        method_15(CurrentCanvas as CamCanvas, list);
                    }
                    method_16(IsRotateWithMouse);
                    bool_3 = true;
                    method_1();
                }
                method_9();
            }
            else
            {
                method_14();
                CurrentCanvas.DoInvalidate();
            }
            CurrentOperationStatus = CommandEnums.CommandStatus.RotateCamShape;
        }

        private void method_1()
        {
            List<CAMShapeTool> source = CurrentCanvas.DataModel.SelectedObjects.OfType<CAMShapeTool>().ToList();
            List<IDrawObject> list = source.Select((CAMShapeTool camshapeTool_0) => camshapeTool_0.Clone()).ToList();
            list_1 = list.Cast<CAMShapeTool>().ToList();
            UnitPoint empty = UnitPoint.Empty;
            if (unitPoint_3.IsNull)
            {
                List<UnitPoint> list2 = new();
                list2.Add(source.ElementAt(0).CenterOfGravityPoint);
                for (int num = 1; num < Enumerable.Count(source); num++)
                {
                    list2.Add(source.ElementAt(num).CenterOfGravityPoint);
                }
                empty = (ShapeFactory.CreateShape(CommonEnums.eShape.PolyLine, new PolyLineParameter(list2)) is PolyLineTool polyLineTool) ? polyLineTool.Center : source.ElementAt(0).CenterOfGravityPoint;
                unitPoint_3 = empty;
            }
            else
            {
                empty = unitPoint_3;
            }
            CurrentCanvas.DataModel.AddObjects(CurrentCanvas.DataModel.TemporaryLayer, list);
        }

        private void method_9()
        {
            if (CurrentCanvas.DataModel.SelectedCount == 0)
            {
                return;
            }
            List<CAMShapeTool> source = list_1;
            UnitPoint empty = UnitPoint.Empty;
            if (unitPoint_3.IsNull)
            {
                List<UnitPoint> list = new();
                list.Add(source.ElementAt(0).CenterOfGravityPoint);
                for (int i = 1; i < Enumerable.Count(source); i++)
                {
                    list.Add(source.ElementAt(i).CenterOfGravityPoint);
                }
                empty = unitPoint_3 = (ShapeFactory.CreateShape(CommonEnums.eShape.PolyLine, new PolyLineParameter(list)) is PolyLineTool polyLineTool) ? polyLineTool.Center : source.ElementAt(0).CenterOfGravityPoint;
            }
            else
            {
                empty = unitPoint_3;
            }
            double num = LineHelper.LineAngle(empty, MousePoint);
            if (CurrentCanvas.Other1 == null)
            {
                CurrentCanvas.Other1 = num;
            }
            double num2 = ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(empty, MousePoint, 0.0)) * Math.PI / 180.0;
            num2 = (Convert.ToDouble(CurrentCanvas.Other1) > num) ? (0.0 - num2) : Math.Abs(num2);
            num2 = num;
            CurrentCanvas.Other1 = num;
            CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.RotationAngle = num2;
            CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.ShadowRotationReferencePoint = empty;
            CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.RotationReferencePoint = empty;
            unitPoint_2 = empty;
            double_1 += num2;
            if (IsRotateWithMouse)
            {
                UpdateGuideLine(bool_3: false, MousePoint);
            }
            CurrentCanvas.DoInvalidate();
        }

        private void method_11()
        {
            if (!IsRotateWithMouse)
            {
                return;
            }
            CamCanvas wPFCamCanvas = CurrentCanvas as CamCanvas;
            List<CAMShapeTool> list = wPFCamCanvas.DataModel.SelectedObjects.OfType<CAMShapeTool>().ToList();
            double_1 = wPFCamCanvas.MCommandHelper.ManualNestingMovingCamShapeData.RotationAngle;
            UnitPoint rotationReferencePoint = wPFCamCanvas.MCommandHelper.ManualNestingMovingCamShapeData.RotationReferencePoint;
            RotationHelper.RotateParts(CurrentCanvas as CamCanvas, list, double_1, rotationReferencePoint, bool_0: false, bool_1: false, bool_2: false);
            CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            DimensionUpdateHelper.RotationAngle = 0.0;
            DimensionUpdateHelper.ReferencePoint = unitPoint_2;
            DimensionUpdateHelper.UpdateDimensions(CurrentCanvas, CurrentCanvas.DataModel.SelectedObjects.ToList(), CommonEnums.eCommandType.Rotate, bool_3: false);
            List<CompositeDimensionTool> list2 = new();
            for (int i = 0; i < list.Count; i++)
            {
                CAMShapeTool camshapeTool_0 = list[i];
                Class2090 class2090_0 = null;
                if (!list_0.IsNullOrEmpty())
                {
                    class2090_0 = list_0.FirstOrDefault((Class2090 @class) => @class.String_0 == camshapeTool_0.UniqueID);
                }
                if (class2090_0 != null && !class2090_0.Dictionary_0.IsNullOrEmpty())
                {
                    ToolPath toolPath_0 = wPFCamCanvas.ToolPath;
                    CurrentCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                    {
                        foreach (KeyValuePair<int, LeadPoint> item in class2090_0.Dictionary_0)
                        {
                            toolPath_0[item.Key] = item.Value;
                        }
                    });
                }
                if (!method_13(wPFCamCanvas, camshapeTool_0))
                {
                    continue;
                }
                List<CompositeDimensionTool> ienumerable_ = DimensionHelper.FindAssociatedDimensions(camshapeTool_0, list2);
                if (ienumerable_.IsNullOrEmpty())
                {
                    ienumerable_ = DimensionHelper.FindAssociatedDimensions(wPFCamCanvas, camshapeTool_0);
                    if (!ienumerable_.IsNullOrEmpty())
                    {
                        for (int num = 0; num < ienumerable_.Count; num++)
                        {
                            CompositeDimensionTool dimensionToolV = ienumerable_[num];
                            wPFCamCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoRotateDimensionSingle(dimensionToolV.Id, double_1, unitPoint_2));
                            list2.Add(dimensionToolV);
                        }
                    }
                }
                CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoRotateSingle(camshapeTool_0.UniqueID, double_1, unitPoint_2, false, false));
            }
            CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
        }

        private bool method_13(CamCanvas wpfcamCanvas_0, CAMShapeTool camshapeTool_0)
        {
            if (camshapeTool_0 == null)
            {
                return false;
            }
            Class2090 @class = null;
            if (list_0 != null)
            {
                @class = list_0.FirstOrDefault((Class2090 class2090_0) => class2090_0.String_0 == camshapeTool_0.UniqueID);
            }
            if (@class == null)
            {
                return true;
            }
            double num = @class.Double_0;
            double rotationAngle = camshapeTool_0.RotationAngle;
            double num2 = rotationAngle - num;
            if (wpfcamCanvas_0.ToolPath.RotateLeadPoints(wpfcamCanvas_0, camshapeTool_0, num2, unitPoint_2, true, true))
            {
                return true;
            }
            wpfcamCanvas_0.ToolPath.DeleteAllLeadsOfCamShape(camshapeTool_0);
            return true;
        }

        private void method_14()
        {
            if (ManualNesting.CurrentShape == null && CurrentCanvas.DataModel.SelectedCount == 0)
            {
                Common.ShowMessage(CommonFunction.GetUIMessage("SELECTION_ERROR_SELECTSHAPE"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                CurrentCanvas.SetCommand(CommonEnums.eCommandType.Select);
                return;
            }
            Rotation rotation = new();
            rotation.Degree = CurrentCanvas.ConfigurationSettings.RotationAngle;
            List<CAMShapeTool> list = CurrentCanvas.DataModel.SelectedObjects.OfType<CAMShapeTool>().ToList();
            RotationHelper.RotateParts(CurrentCanvas as CamCanvas, list, rotation.Degree, bool_0: true);
            CAxisHelper.ShowInvalidCAxisWarningMessage(CurrentCanvas);
            CurrentCanvas.SetCommand(new NoneCommand());
        }

        private void method_15(CamCanvas wpfcamCanvas_0, List<CAMShapeTool> list_2)
        {
            list_0 = new List<Class2090>();
            if (wpfcamCanvas_0 == null || list_2 == null)
            {
                return;
            }
            ToolPath toolPath = wpfcamCanvas_0.ToolPath;
            if (toolPath == null || toolPath.Count < 2)
            {
                return;
            }
            using List<CAMShapeTool>.Enumerator enumerator = list_2.GetEnumerator();
            while (enumerator.MoveNext())
            {
                Func<LeadPoint, bool> func = null;
                CAMShapeTool camshapeTool_0 = enumerator.Current;
                func = (LeadPoint leadPoint_0) => leadPoint_0.CamShape == camshapeTool_0;
                List<LeadPoint> list = toolPath.Where(func).ToList();
                if (list == null || list.Count == 0)
                {
                    break;
                }
                Dictionary<int, LeadPoint> dictionary = new();
                foreach (LeadPoint item2 in list)
                {
                    int key = toolPath.IndexOf(item2);
                    dictionary.Add(key, item2.Clone() as LeadPoint);
                }
                Class2090 @class = new();
                @class.String_0 = camshapeTool_0.UniqueID;
                @class.Double_0 = camshapeTool_0.RotationAngle;
                @class.Dictionary_0 = dictionary;
                Class2090 item = @class;
                list_0.Add(item);
            }
        }

        private void method_16(bool bool_4)
        {
            if (bool_4)
            {
                List<CAMShapeTool> list = CurrentCanvas.DataModel.SelectedObjects.OfType<CAMShapeTool>().ToList();
                if (list != null && list.Count != 0)
                {
                    unitPoint_1 = RectangleHelper.RectangleCenterPoint(RectangleHelper.GetBoundingRectangle(list));
                    CreateGuideLine(unitPoint_1, MousePoint);
                }
            }
        }

    }
}
