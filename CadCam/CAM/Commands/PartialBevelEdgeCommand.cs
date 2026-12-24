using SteelsCAM.CadCam.CAM.Bevel;
using SteelsCAM.CadCam.CAM.Canvases;
using SteelsCAM.CadCam.CAM.DrawingDialogs;
using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.ShapeHelpers;
using SteelsCAM.CadCam.Shared.UndoRedo;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.Data;
using MessageBoxIcon = SteelsCAM.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using SteelsCAM.CadCam.Shared.Commands;

namespace SteelsCAM.CadCam.CAM.Commands
{
    internal class PartialBevelEdgeCommand : BaseCommand
    {
        private class Class1016(double double_6)
        {
            [field: CompilerGenerated]
            [LocalizedDisplayName("Top_Bevel_Angle")]
            [LocCategory("Top Bevel")]
            public double Double_0
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            } = double_6;

            [field: CompilerGenerated]
            [LocCategory("Top Bevel")]
            [LocalizedDisplayName("Top_Bevel_Height")]
            public double Double_1
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            [LocalizedDisplayName("Bottom_Bevel_Angle")]
            [LocCategory("Bottom Bevel")]
            public double Double_2
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            [LocCategory("Bottom Bevel")]
            [LocalizedDisplayName("Bottom_Bevel_Height")]
            public double Double_3
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            [LocCategory("Side Bevel")]
            [LocalizedDisplayName("Side_Height")]
            public double Double_4
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            [TypeConverter(typeof(Class775))]
            [LocalizedDisplayName("Bevel_Mode")]
            public BevelMode BevelMode_0
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }
        }

        private int int_0;

        private int int_1;

        private double double_0;

        private double double_1;

        private double double_2;

        private double double_3;

        private double double_4;

        private bool bool_3;

        [field: CompilerGenerated]
        private bool MIsCanceled
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public bool IsCanceled => MIsCanceled;

        [field: CompilerGenerated]
        public List<IDrawObject>? SelectedEdges
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public PartialBevelEdgeCommand()
        {
            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
        }

        public override async void Execute()
        {
            MIsCanceled = true;
            if (!CanExecute())
            {
                return;
            }
            CamCanvas? wPFCamCanvas = CurrentCanvas as CamCanvas;
            bool isBevelEdgeSelectionModeOn;
            if (!(isBevelEdgeSelectionModeOn = (wPFCamCanvas ?? throw new UnreachableException("wPFCamCanvas has no value.")).IsBevelEdgeSelectionModeOn) && wPFCamCanvas.DataModel.SelectedCount > 1)
            {
                Method_1(wPFCamCanvas, isBevelEdgeSelectionModeOn);
                return;
            }
            CAMShapeTool? cAMShapeTool = null;
            List<string> list_0 = [];
            BevelCuttingSequence? bevelCuttingSequence_ = null;
            CloseShapeCuttingSequence? closeShapeCuttingSequence = null;
            switch (CurrentCommandStatusExtended)
            {
                case CommandEnums.CommandStatusExtended.Step1:
                    if (wPFCamCanvas.DataModel.SelectedObjects.First() is not CAMShapeTool cAMShapeTool2)
                    {
                        Method0(wPFCamCanvas);
                        Method_1(wPFCamCanvas, isBevelEdgeSelectionModeOn);
                    }
                    else
                    {
                        closeShapeCuttingSequence = cAMShapeTool2.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeCuttingSequence;
                        CurrentCanvas.CurrentBevelCamShape = cAMShapeTool2;
                    }
                    return;
                case CommandEnums.CommandStatusExtended.Step2:
                    {
                        if (!isBevelEdgeSelectionModeOn || SelectedEdges.IsNullOrEmpty())
                        {
                            break;
                        }
                        cAMShapeTool = wPFCamCanvas.DataModel.SelectedObjects.OfType<CAMShapeTool>().FirstOrDefault();
                        SelectedEdges.ToList().ForEach(drawObject2 =>
                        {
                            list_0.Add(drawObject2.Id);
                        });
                        int_1 = 0;
                        IDrawObject idrawObject_0 = SelectedEdges.Last();
                        CloseShapeTool? closeShapeTool = null;
                        closeShapeTool = (!(cAMShapeTool ?? throw new UnreachableException("cAMShapeTool has no value.")).CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.Any(drawObject2 => drawObject2.Id == idrawObject_0.Id)) ? cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.FirstOrDefault(closeShapeTool2 => closeShapeTool2.CloseShapeParam.DrawingObjects.Any(drawObject2 => drawObject2.Id == idrawObject_0.Id)) : cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer;
                        if (closeShapeTool != null)
                        {
                            closeShapeCuttingSequence = closeShapeTool.CloseShapeCuttingSequence;
                        }
                        goto default;
                    }
                case CommandEnums.CommandStatusExtended.None:
                case CommandEnums.CommandStatusExtended.Select:
                case CommandEnums.CommandStatusExtended.OperationFailed:
                case CommandEnums.CommandStatusExtended.EditProperty:
                case CommandEnums.CommandStatusExtended.Step3:
                case CommandEnums.CommandStatusExtended.Step4:
                default:
                    {
                        if (!CloseShapeCuttingSequence.IsNullOrEmpty(closeShapeCuttingSequence) && closeShapeCuttingSequence.BevelCuttingSequence.Count() == 3)
                        {
                            List<BevelCuttingType> list = [.. closeShapeCuttingSequence.BevelCuttingSequence];
                            bevelCuttingSequence_ = new BevelCuttingSequence(new KeyValuePair<BevelCuttingType, string>(list[0], list[0].ToString()), new KeyValuePair<BevelCuttingType, string>(list[1], list[1].ToString()), new KeyValuePair<BevelCuttingType, string>(list[2], list[2].ToString()));
                        }
                        List<CAMShapeTool> list2 = [cAMShapeTool ?? throw new UnreachableException("cAMShapeTool has no value.")];
                        Dictionary<IPartInfo, int> partInfosFromCamShapes = PartPanelHelper.GetPartInfosFromCamShapes(list2, wPFCamCanvas);
                        if (partInfosFromCamShapes != null && partInfosFromCamShapes.Count > 0 && partInfosFromCamShapes.Any(keyValuePair_0 => keyValuePair_0.Key is ConnectedPartInfo))
                        {
                            await CurrentCanvas.ShowCommandMessage(CommonFunction.GetUIMessage("BEVEL_CAN_NOT_PERFORM_ON_CONNECTED_PARTS"), CommonFunction.GetUIMessage("OPERATION_FAILED"), MessageBoxIcon.Information).ConfigureAwait(true);
                            Method_1(wPFCamCanvas, isBevelEdgeSelectionModeOn);
                            return;
                        }
                        string text = MaterialThickness.FetchThicknessByMaterialThicknessID(CurrentCanvas.ConfigurationSettings.MaterialThicknessId);
                        double_2 = text.ConvertToDoubleSafe();
                        BevelOffsetInput bevelOffsetInput = new()
                        {
                            TopAngle = double_0,
                            TopHeight = double_1,
                            SideHeight = double_2,
                            BottomAngle = double_3,
                            BottomHeight = double_4,
                            Type = int_0,
                            Mode = int_1
                        };
                        BevelOffsetInput bevelOffsetInput_ = bevelOffsetInput;
                        IDrawObject? drawObject = null;
                        if (!isBevelEdgeSelectionModeOn)
                        {
                            drawObject = cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.FirstOrDefault(drawObject2 => drawObject2.ShapeParam.Bevel != null);
                        }
                        else if (IsSameBevelParameters([.. wPFCamCanvas.DataModel.SelectedObjects]))
                        {
                            drawObject = wPFCamCanvas.DataModel.SelectedObjects.FirstOrDefault();
                        }
                        if (drawObject != null && drawObject.ShapeParam.Bevel != null)
                        {
                            BevelOffsetInput bevelOffsetInput2 = new()
                            {
                                TopAngle = drawObject.ShapeParam.Bevel.TopAngle,
                                TopHeight = drawObject.ShapeParam.Bevel.TopHeight,
                                SideHeight = drawObject.ShapeParam.Bevel.SideHeight,
                                BottomAngle = drawObject.ShapeParam.Bevel.BottomAngle,
                                BottomHeight = drawObject.ShapeParam.Bevel.BottomHeight,
                                Type = int_0,
                                Mode = int_1
                            };
                            bevelOffsetInput_ = bevelOffsetInput2;
                        }
                        BevelOffset.CurrentCanvas ??= CurrentCanvas;
                        BevelOffset.FetchMaterialThicknessDetails();
                        BevelInputWithPreview form = new(wPFCamCanvas, bevelOffsetInput_, cAMShapeTool, text.ConvertToDoubleSafe(), list_0, bevelCuttingSequence_);
                        await wPFCamCanvas.EditBevel(form).ConfigureAwait(true);
                        if (form.ApplyOperationMode == CommonEnums.ApplyOperationMode.Cancel)
                        {
                            Method0(wPFCamCanvas);
                            Method_1(wPFCamCanvas, bool_5: false);
                            return;
                        }
                        BevelVGroove bevelVGroove = new()
                        {
                            TopAngle = form.BevelOffsetInput.TopAngle % 360.0,
                            TopHeight = form.BevelOffsetInput.TopHeight,
                            SideHeight = form.BevelOffsetInput.SideHeight,
                            BottomAngle = form.BevelOffsetInput.BottomAngle % 360.0,
                            BottomHeight = form.BevelOffsetInput.BottomHeight,
                            AppliedOn = form.BevelOffsetInput.Mode
                        };
                        BevelVGroove ibevel_ = bevelVGroove;
                        cAMShapeTool.NeedToPreviewBevel = true;
                        int_0 = form.BevelOffsetInput.Type;
                        int_1 = form.BevelOffsetInput.Mode;
                        double_0 = form.BevelOffsetInput.TopAngle % 360.0;
                        double_1 = form.BevelOffsetInput.TopHeight;
                        double_2 = form.BevelOffsetInput.SideHeight;
                        double_3 = form.BevelOffsetInput.BottomAngle % 360.0;
                        double_4 = form.BevelOffsetInput.BottomHeight;
                        CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                        switch (int_1)
                        {
                            case 0:
                                {
                                    Dictionary<CloseShapeTool, List<IDrawObject>> dictionary = BevelOffset.Smethod15(cAMShapeTool, list_0);
                                    foreach (KeyValuePair<CloseShapeTool, List<IDrawObject>> item in dictionary)
                                    {
                                        CloseShapeTool key = item.Key;
                                        List<IDrawObject> list3 = key.CloseShapeParam.DrawingObjects.CloneWithSameId();
                                        CloseShapeTool? closeShapeTool_ = ShapeHelper.CloneCloseShapeWithSameId(key.TopBevelCloseShape);
                                        CloseShapeTool? closeShapeTool_2 = ShapeHelper.CloneCloseShapeWithSameId(key.BottomBevelCloseShape);
                                        foreach (IDrawObject item2 in item.Value)
                                        {
                                            Method4(item2, ibevel_);
                                        }
                                        Method5(ibevel_, item.Value, key.CloseShapeParam.DrawingObjects);
                                        if (bool_3)
                                        {
                                            CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoBevelOffsetExtended(cAMShapeTool.UniqueID, key.Id, closeShapeTool_, closeShapeTool_2, list3));
                                        }
                                        if (int_0 is 0 or 2)
                                        {
                                            BevelCuttingType bevelCuttingType = BevelCuttingType.Top;
                                            if (int_0 == 2)
                                            {
                                                bevelCuttingType = BevelCuttingType.Bottom;
                                            }
                                            BevelShapeHelper.UpdateOffsetBevelProperty(item.Key, bevelCuttingType, bool1: true);
                                            switch (bevelCuttingType)
                                            {
                                                case BevelCuttingType.Top:
                                                    if (item.Key.CloseShapeParam.DrawingObjects.Any(drawObject2 => drawObject2.ShapeParam.Bevel != null && drawObject2.ShapeParam.Bevel.OffsetBottomBevel))
                                                    {
                                                        BevelShapeHelper.UpdateOffsetBevelProperty(item.Key, BevelCuttingType.Bottom, bool1: true);
                                                    }
                                                    break;
                                                case BevelCuttingType.Bottom:
                                                    if (item.Key.CloseShapeParam.DrawingObjects.Any(drawObject2 => drawObject2.ShapeParam.Bevel != null && drawObject2.ShapeParam.Bevel.OffsetTopBevel))
                                                    {
                                                        BevelShapeHelper.UpdateOffsetBevelProperty(item.Key, BevelCuttingType.Top, bool1: true);
                                                    }
                                                    break;
                                                case BevelCuttingType.Side:
                                                default:
                                                    break;
                                            }
                                        }
                                        CloseShapeCuttingSequence.SetCloseShapeCuttingSequence(key, CurrentCanvas.ConfigurationSettings.BevelSetting.BevelCuttingSequence);
                                    }
                                    break;
                                }
                            case 2:
                                Method2(cAMShapeTool, ibevel_);
                                CloseShapeCuttingSequence.SetCloseShapeCuttingSequence(cAMShapeTool, CurrentCanvas.ConfigurationSettings.BevelSetting.BevelCuttingSequence);
                                break;
                            default:
                                break;
                        }
                        BevelOffset.CurrentCanvas ??= CurrentCanvas;
                        _ = BevelOffset.ApplyBevelOffset(cAMShapeTool, bool3: true, bool4: true);
                        BevelShapeHelper.AssignBevelOnRemainingObjects(cAMShapeTool, int_1);
                        LoopHelper.CreateLoopsAutomaticOnBevelOperation(CurrentCanvas, cAMShapeTool);
                        BevelShapeHelper.DisableSideCutting(cAMShapeTool);
                        Method7(wPFCamCanvas, cAMShapeTool);
                        CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
                        Method0(wPFCamCanvas);
                        Method_1(wPFCamCanvas, bool_5: false);
                        cAMShapeTool.SetDirtyFlagOn();
                        BevelShapeHelper.AdjustCamShapeInsideSheet(wPFCamCanvas, cAMShapeTool);
                        MIsCanceled = false;
                        CurrentCanvas.DoInvalidate();
                        return;
                    }
            }
            Method0(wPFCamCanvas);
            Method_1(wPFCamCanvas, bool_5: false);
        }

        private void Method0(CamCanvas wpfcamCanvas_0)
        {
            if (wpfcamCanvas_0.CurrentCommand is PartialBevelEdgeCommand)
            {
                switch (int_1)
                {
                    case 0:
                        SelectedEdges = null;
                        CurrentCanvas.CurrentBevelCamShape = null;
                        wpfcamCanvas_0.CurrentBevelCamShapeId = string.Empty;
                        wpfcamCanvas_0.IsBevelEdgeSelectionModeOn = false;
                        wpfcamCanvas_0.DataModel.RemoveSelectedObjects();
                        break;
                    case 1:
                        break;
                    default:
                        break;
                }
            }
        }

        private static void Method_1(CamCanvas wpfcamCanvas_0, bool bool_5)
        {
            wpfcamCanvas_0.SetCommand(new SelectCommand());
            wpfcamCanvas_0.IsBevelEdgeSelectionModeOn = bool_5;
        }

        private void SetBevelParameter(IDrawObject drawingObject, IBevel newBevel)
        {
            if (!BevelShapeHelper.bool_0 && drawingObject.ShapeParam.IsGeneratedObject())
            {
                return;
            }
            if (drawingObject.ShapeParam.Bevel == null)
            {
                drawingObject.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(newBevel);
                drawingObject.ShapeParam.Bevel.OffsetTopBevel = true;
                if (newBevel.TopAngle == 0.0 || newBevel.TopHeight == 0.0)
                {
                    drawingObject.ShapeParam.Bevel.OffsetTopBevel = false;
                }
                drawingObject.ShapeParam.Bevel.OffsetBottomBevel = true;
                if (newBevel.BottomAngle == 0.0 || newBevel.BottomHeight == 0.0)
                {
                    drawingObject.ShapeParam.Bevel.OffsetBottomBevel = false;
                }
                bool_3 = true;
                return;
            }
            IBevel bevel = BevelShapeHelper.CloneBevelParameters(drawingObject.ShapeParam.Bevel);
            bool flag = false;
            bool flag2 = false;
            bool flag3 = false;
            if (bevel.AppliedOn != newBevel.AppliedOn)
            {
                bool_3 = true;
                drawingObject.ShapeParam.Bevel.AppliedOn = newBevel.AppliedOn;
            }
            if (bevel.TopAngle != newBevel.TopAngle || bevel.TopHeight != newBevel.TopHeight)
            {
                flag = true;
                bool_3 = true;
                drawingObject.ShapeParam.Bevel.AppliedOn = newBevel.AppliedOn;
                drawingObject.ShapeParam.Bevel.TopAngle = newBevel.TopAngle;
                drawingObject.ShapeParam.Bevel.TopHeight = newBevel.TopHeight;
                drawingObject.ShapeParam.Bevel.OffsetTopBevel = true;
            }
            if (bevel.SideHeight != newBevel.SideHeight)
            {
                flag2 = true;
                bool_3 = true;
                drawingObject.ShapeParam.Bevel.AppliedOn = newBevel.AppliedOn;
                drawingObject.ShapeParam.Bevel.SideHeight = newBevel.SideHeight;
            }
            if (bevel.BottomAngle != newBevel.BottomAngle || bevel.BottomHeight != newBevel.BottomHeight)
            {
                flag3 = true;
                bool_3 = true;
                drawingObject.ShapeParam.Bevel.AppliedOn = newBevel.AppliedOn;
                drawingObject.ShapeParam.Bevel.BottomAngle = newBevel.BottomAngle;
                drawingObject.ShapeParam.Bevel.BottomHeight = newBevel.BottomHeight;
                drawingObject.ShapeParam.Bevel.OffsetBottomBevel = true;
            }
            if (!flag3 && (flag || flag2))
            {
                bool_3 = true;
                drawingObject.ShapeParam.Bevel.AppliedOn = newBevel.AppliedOn;
                drawingObject.ShapeParam.Bevel.OffsetBottomBevel = true;
            }
        }

        private void Method2(CAMShapeTool camshapeTool_0, IBevel ibevel_0)
        {
            _ = Configuration.GetConfiguration();
            CloseShapeTool closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer(), bool0: true);
            List<IDrawObject> drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
            CloseShapeTool? topBevelCloseShape = closeShapeTool.TopBevelCloseShape;
            CloseShapeTool? bottomBevelCloseShape = closeShapeTool.BottomBevelCloseShape;
            foreach (IDrawObject drawingObject in camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects)
            {
                SetBevelParameter(drawingObject, ibevel_0);
            }
            if (bool_3)
            {
                CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoBevelOffsetExtended(camshapeTool_0.UniqueID, camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().Id, topBevelCloseShape, bottomBevelCloseShape, drawingObjects));
            }
            bool_3 = false;
            foreach (CloseShapeTool closedShapeInnerObject in camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects)
            {
                closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(closedShapeInnerObject, bool0: true);
                drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
                topBevelCloseShape = closeShapeTool.TopBevelCloseShape;
                bottomBevelCloseShape = closeShapeTool.BottomBevelCloseShape;
                foreach (IDrawObject drawingObject2 in closedShapeInnerObject.CloseShapeParam.DrawingObjects)
                {
                    SetBevelParameter(drawingObject2, ibevel_0);
                }
                if (bool_3)
                {
                    CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoBevelOffsetExtended(camshapeTool_0.UniqueID, closedShapeInnerObject.Id, topBevelCloseShape, bottomBevelCloseShape, drawingObjects));
                }
                bool_3 = false;
            }
        }

        private void Method4(IDrawObject idrawObject_0, IBevel ibevel_0)
        {
            SetBevelParameter(idrawObject_0, ibevel_0);
        }

        private void Method5(IBevel ibevel_0, List<IDrawObject> list_1, List<IDrawObject> list_2)
        {
            if (list_2.IsNullOrEmpty())
            {
                return;
            }
            IEnumerable<IDrawObject> enumerable = list_2.Where(idrawObject_0 => idrawObject_0.ShapeParam.IsGeneratedObject());
            if (enumerable.IsNullOrEmpty())
            {
                return;
            }
            enumerable = enumerable.Where(idrawObject_0 => list_1.Any(idrawObject_1 => ShapeHelper.IsObjectsConnected(idrawObject_1, idrawObject_0)));
            if (ibevel_0.TopHeight > 0.0)
            {
                Method6(BevelCuttingType.Top, ibevel_0, enumerable, list_2);
            }
            if (ibevel_0.BottomHeight > 0.0)
            {
                Method6(BevelCuttingType.Bottom, ibevel_0, enumerable, list_2);
            }
        }

        private void Method6(BevelCuttingType bevelCuttingType_0, IBevel ibevel_0, IEnumerable<IDrawObject> ienumerable_0, IEnumerable<IDrawObject> ienumerable_1)
        {
            List<IDrawObject> list = [];
            switch (bevelCuttingType_0)
            {
                case BevelCuttingType.Top:
                    list = BevelShapeHelper.Smethod17(BevelCuttingType.Top, ibevel_0.TopAngle, ibevel_0.TopHeight, ienumerable_1);
                    break;
                case BevelCuttingType.Bottom:
                    list = BevelShapeHelper.Smethod17(BevelCuttingType.Bottom, ibevel_0.BottomAngle, ibevel_0.BottomHeight, ienumerable_1);
                    break;
                case BevelCuttingType.Side:
                default:
                    break;
            }
            if (list.IsNullOrEmpty())
            {
                return;
            }
            List<IDrawObject> edges = [.. ienumerable_0];

            Dictionary<IDrawObject, int> dictionary = [];
            foreach (IDrawObject item in list)
            {
                if (item.ShapeParam.IsGeneratedObject())
                {
                    continue;
                }
                foreach (IDrawObject item2 in edges)
                {
                    if (ShapeHelper.IsObjectsConnected(item, item2))
                    {
                        if (dictionary.TryGetValue(item2, out int value))
                        {
                            dictionary[item2] = value + 1;
                        }
                        else
                        {
                            dictionary.Add(item2, 1);
                        }
                    }
                }
            }
            if (dictionary.IsNullOrEmpty())
            {
                return;
            }
            foreach (KeyValuePair<IDrawObject, int> item3 in dictionary)
            {
                if (item3.Value >= 2)
                {
                    SetBevelParameter(item3.Key, ibevel_0);
                }
            }
        }

        private static bool IsSameBevelParameters(List<IDrawObject> drawingObjects)
        {
            if (drawingObjects != null && drawingObjects.Count != 0)
            {
                int num = 0;
                while (true)
                {
                    if (num < drawingObjects.Count)
                    {
                        IBevel? bevel = drawingObjects[num].ShapeParam.Bevel;
                        if (bevel != null)
                        {
                            int index = (num + 1) % drawingObjects.Count;
                            IBevel? bevel2 = drawingObjects[index].ShapeParam.Bevel;
                            if (bevel2 != null)
                            {
                                if (bevel.AppliedOn == bevel2.AppliedOn)
                                {
                                    if (bevel.BottomAngle == bevel2.BottomAngle)
                                    {
                                        if (bevel.BottomHeight == bevel2.BottomHeight)
                                        {
                                            if (bevel.SideHeight == bevel2.SideHeight)
                                            {
                                                if (bevel.TopAngle == bevel2.TopAngle)
                                                {
                                                    if (bevel.TopHeight != bevel2.TopHeight)
                                                    {
                                                        break;
                                                    }
                                                    num++;
                                                    continue;
                                                }
                                                return false;
                                            }
                                            return false;
                                        }
                                        return false;
                                    }
                                    return false;
                                }
                                return false;
                            }
                            return false;
                        }
                        return false;
                    }
                    return true;
                }
                return false;
            }
            return false;
        }

        private static void Method7(CamCanvas wpfcamCanvas_0, CAMShapeTool? camshapeTool_0)
        {
            if (camshapeTool_0 == null)
            {
                return;
            }
            ToolPath toolPath = wpfcamCanvas_0.ToolPath;
            List<LeadPoint> list = [.. toolPath.Where(leadPoint_0 => leadPoint_0.CamShape != null && leadPoint_0.RequireCamShape().UniqueID == camshapeTool_0.UniqueID)];
            if (list.IsNullOrEmpty())
            {
                return;
            }
            int num = toolPath.IndexOf(list.First());
            if (num < 0)
            {
                return;
            }
            List<LeadPoint>? list2 = LeadHelper.Smethod44(wpfcamCanvas_0, camshapeTool_0);
            if (list2.IsNullOrEmpty())
            {
                return;
            }
            toolPath.DeleteAllLeadsOfCamShape(camshapeTool_0);
            for (int num2 = 0; num2 < list2.Count; num2++)
            {
                if (num >= toolPath.Count)
                {
                    toolPath.Add(list2[num2]);
                }
                else
                {
                    toolPath.Insert(num, list2[num2]);
                }
                num++;
            }
            toolPath.UpdateToolPathDrawing();
        }

        public override bool CanExecute()
        {
            if (CurrentCanvas == null)
            {
                return false;
            }
            if (CurrentCanvas.DataModel.SelectedCount == 0)
            {
                _ = CurrentCanvas.ShowCommandMessage(CommonFunction.GetUIMessage("SELECTION_ERROR_SELECTSHAPE"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxIcon.Error);
                CamCanvas? wPFCamCanvas = CurrentCanvas as CamCanvas;
                Method_1(wPFCamCanvas ?? throw new UnreachableException("wPFCamCanvas has no value."), wPFCamCanvas.IsBevelEdgeSelectionModeOn);
                return false;
            }
            return true;
        }

    }
}
