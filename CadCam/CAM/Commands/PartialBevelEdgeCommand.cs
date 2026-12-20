using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.UndoRedo;
using SteelsCAM.CadCam.Canvases;
using SteelsCAM.CadCam.DrawingDialogs;
using SteelsCAM.Data;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;

namespace SteelsCAM.CadCam.Command
{
    public class PartialBevelEdgeCommand : BaseCommand
    {
        private class Class1016
        {
            [CompilerGenerated]
            private double double_1;

            [CompilerGenerated]
            private double double_2;

            [CompilerGenerated]
            private double double_3;

            [CompilerGenerated]
            private double double_4;

            [CompilerGenerated]
            private double double_5;

            [CompilerGenerated]
            private BevelMode bevelMode_0;

            [LocalizedDisplayName("Top_Bevel_Angle")]
            [LocCategory("Top Bevel")]
            public double Double_0
            {
                [CompilerGenerated]
                get
                {
                    return double_1;
                }
                [CompilerGenerated]
                set
                {
                    double_1 = value;
                }
            }

            [LocCategory("Top Bevel")]
            [LocalizedDisplayName("Top_Bevel_Height")]
            public double Double_1
            {
                [CompilerGenerated]
                get
                {
                    return double_2;
                }
                [CompilerGenerated]
                set
                {
                    double_2 = value;
                }
            }

            [LocalizedDisplayName("Bottom_Bevel_Angle")]
            [LocCategory("Bottom Bevel")]
            public double Double_2
            {
                [CompilerGenerated]
                get
                {
                    return double_3;
                }
                [CompilerGenerated]
                set
                {
                    double_3 = value;
                }
            }

            [LocCategory("Bottom Bevel")]
            [LocalizedDisplayName("Bottom_Bevel_Height")]
            public double Double_3
            {
                [CompilerGenerated]
                get
                {
                    return double_4;
                }
                [CompilerGenerated]
                set
                {
                    double_4 = value;
                }
            }

            [LocCategory("Side Bevel")]
            [LocalizedDisplayName("Side_Height")]
            public double Double_4
            {
                [CompilerGenerated]
                get
                {
                    return double_5;
                }
                [CompilerGenerated]
                set
                {
                    double_5 = value;
                }
            }

            [TypeConverter(typeof(Class775))]
            [LocalizedDisplayName("Bevel_Mode")]
            public BevelMode BevelMode_0
            {
                [CompilerGenerated]
                get
                {
                    return bevelMode_0;
                }
                [CompilerGenerated]
                set
                {
                    bevelMode_0 = value;
                }
            }

            public Class1016(double double_6)
            {
            }
        }

        [CompilerGenerated]
        private sealed class Class1019
        {
            private sealed class Class1020
            {

                public IDrawObject idrawObject_0;

                public bool method_0(IDrawObject idrawObject_1)
                {
                    return ShapeHelper.IsObjectsConnected(idrawObject_1, idrawObject_0);
                }
            }

            public List<IDrawObject> list_0;

            public bool method_0(IDrawObject idrawObject_0)
            {
                return list_0.Any((IDrawObject idrawObject_1) => ShapeHelper.IsObjectsConnected(idrawObject_1, idrawObject_0));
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

        [CompilerGenerated]
        private bool bool_4;

        [CompilerGenerated]
        private List<IDrawObject> list_0;

        private bool mIsCanceled
        {
            [CompilerGenerated]
            get
            {
                return bool_4;
            }
            [CompilerGenerated]
            set
            {
                bool_4 = value;
            }
        }

        public bool IsCanceled => mIsCanceled;

        public List<IDrawObject> SelectedEdges
        {
            [CompilerGenerated]
            get
            {
                return list_0;
            }
            [CompilerGenerated]
            set
            {
                list_0 = value;
            }
        }

        public PartialBevelEdgeCommand()
        {
            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
        }

        public override async void Execute()
        {
            mIsCanceled = true;
            if (!CanExecute())
            {
                return;
            }
            CamCanvas wPFCamCanvas = CurrentCanvas as CamCanvas;
            bool isBevelEdgeSelectionModeOn;
            if (!(isBevelEdgeSelectionModeOn = wPFCamCanvas.IsBevelEdgeSelectionModeOn) && wPFCamCanvas.DataModel.SelectedCount > 1)
            {
                method_1(wPFCamCanvas, isBevelEdgeSelectionModeOn);
                return;
            }
            CAMShapeTool cAMShapeTool = null;
            List<string> list_0 = new();
            BevelCuttingSequence bevelCuttingSequence_ = null;
            CloseShapeCuttingSequence closeShapeCuttingSequence = null;
            switch (CurrentCommandStatusExtended)
            {
                case CommandEnums.CommandStatusExtended.Step1:
                    if (!(wPFCamCanvas.DataModel.SelectedObjects.First() is CAMShapeTool cAMShapeTool2))
                    {
                        method_0(wPFCamCanvas);
                        method_1(wPFCamCanvas, isBevelEdgeSelectionModeOn);
                    }
                    else
                    {
                        closeShapeCuttingSequence = cAMShapeTool2.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeCuttingSequence;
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
                        SelectedEdges.ToList().ForEach((IDrawObject drawObject2) =>
                        {
                            list_0.Add(drawObject2.Id);
                        });
                        int_1 = 0;
                        IDrawObject idrawObject_0 = SelectedEdges.Last();
                        CloseShapeTool closeShapeTool = null;
                        closeShapeTool = (!cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.Any((IDrawObject drawObject2) => drawObject2.Id == idrawObject_0.Id)) ? cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.FirstOrDefault((CloseShapeTool closeShapeTool2) => closeShapeTool2.CloseShapeParam.DrawingObjects.Any((IDrawObject drawObject2) => drawObject2.Id == idrawObject_0.Id)) : cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer;
                        if (closeShapeTool != null)
                        {
                            closeShapeCuttingSequence = closeShapeTool.CloseShapeCuttingSequence;
                        }
                        goto default;
                    }
                default:
                    {
                        if (!CloseShapeCuttingSequence.IsNullOrEmpty(closeShapeCuttingSequence) && closeShapeCuttingSequence.BevelCuttingSequence.Count() == 3)
                        {
                            List<BevelCuttingType> list = closeShapeCuttingSequence.BevelCuttingSequence.ToList();
                            bevelCuttingSequence_ = new BevelCuttingSequence(new KeyValuePair<BevelCuttingType, string>(list[0], list[0].ToString()), new KeyValuePair<BevelCuttingType, string>(list[1], list[1].ToString()), new KeyValuePair<BevelCuttingType, string>(list[2], list[2].ToString()));
                        }
                        List<CAMShapeTool> list2 = new();
                        list2.Add(cAMShapeTool);
                        Dictionary<IPartInfo, int> partInfosFromCamShapes = PartPanelHelper.GetPartInfosFromCamShapes(list2, wPFCamCanvas);
                        if (partInfosFromCamShapes != null && partInfosFromCamShapes.Count > 0 && partInfosFromCamShapes.Any((KeyValuePair<IPartInfo, int> keyValuePair_0) => keyValuePair_0.Key is ConnectedPartInfo))
                        {
                            await CurrentCanvas.ShowCommandMessage(CommonFunction.GetUIMessage("BEVEL_CAN_NOT_PERFORM_ON_CONNECTED_PARTS"), CommonFunction.GetUIMessage("OPERATION_FAILED"), MessageBoxIcon.Information);
                            method_1(wPFCamCanvas, isBevelEdgeSelectionModeOn);
                            return;
                        }
                        string text = new MaterialThickness().FetchThicknessByMaterialThicknessID(CurrentCanvas.ConfigurationSettings.MaterialThicknessId);
                        double_2 = text.ConvertToDoubleSafe();
                        BevelOffsetInput bevelOffsetInput = new();
                        bevelOffsetInput.TopAngle = double_0;
                        bevelOffsetInput.TopHeight = double_1;
                        bevelOffsetInput.SideHeight = double_2;
                        bevelOffsetInput.BottomAngle = double_3;
                        bevelOffsetInput.BottomHeight = double_4;
                        bevelOffsetInput.Type = int_0;
                        bevelOffsetInput.Mode = int_1;
                        BevelOffsetInput bevelOffsetInput_ = bevelOffsetInput;
                        IDrawObject drawObject = null;
                        if (!isBevelEdgeSelectionModeOn)
                        {
                            drawObject = cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.Where((IDrawObject drawObject2) => drawObject2.ShapeParam.Bevel != null).FirstOrDefault();
                        }
                        else if (IsSameBevelParameters(wPFCamCanvas.DataModel.SelectedObjects.ToList()))
                        {
                            drawObject = wPFCamCanvas.DataModel.SelectedObjects.FirstOrDefault();
                        }
                        if (drawObject != null && drawObject.ShapeParam.Bevel != null)
                        {
                            BevelOffsetInput bevelOffsetInput2 = new();
                            bevelOffsetInput2.TopAngle = drawObject.ShapeParam.Bevel.TopAngle;
                            bevelOffsetInput2.TopHeight = drawObject.ShapeParam.Bevel.TopHeight;
                            bevelOffsetInput2.SideHeight = drawObject.ShapeParam.Bevel.SideHeight;
                            bevelOffsetInput2.BottomAngle = drawObject.ShapeParam.Bevel.BottomAngle;
                            bevelOffsetInput2.BottomHeight = drawObject.ShapeParam.Bevel.BottomHeight;
                            bevelOffsetInput2.Type = int_0;
                            bevelOffsetInput2.Mode = int_1;
                            bevelOffsetInput_ = bevelOffsetInput2;
                        }
                        if (BevelOffset.CurrentCanvas == null)
                        {
                            BevelOffset.CurrentCanvas = CurrentCanvas;
                        }
                        BevelOffset.FetchMaterialThicknessDetails();
                        BevelInputWithPreview form = new(wPFCamCanvas, bevelOffsetInput_, cAMShapeTool, text.ConvertToDoubleSafe(), list_0, bevelCuttingSequence_);
                        await wPFCamCanvas.EditBevel(form);
                        if (form.ApplyOperationMode == CommonEnums.ApplyOperationMode.Cancel)
                        {
                            method_0(wPFCamCanvas);
                            method_1(wPFCamCanvas, bool_5: false);
                            return;
                        }
                        BevelVGroove bevelVGroove = new();
                        bevelVGroove.TopAngle = form.BevelOffsetInput.TopAngle % 360.0;
                        bevelVGroove.TopHeight = form.BevelOffsetInput.TopHeight;
                        bevelVGroove.SideHeight = form.BevelOffsetInput.SideHeight;
                        bevelVGroove.BottomAngle = form.BevelOffsetInput.BottomAngle % 360.0;
                        bevelVGroove.BottomHeight = form.BevelOffsetInput.BottomHeight;
                        bevelVGroove.AppliedOn = form.BevelOffsetInput.Mode;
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
                                    Dictionary<CloseShapeTool, List<IDrawObject>> dictionary = BevelOffset.smethod_15(cAMShapeTool, list_0);
                                    foreach (KeyValuePair<CloseShapeTool, List<IDrawObject>> item in dictionary)
                                    {
                                        CloseShapeTool key = item.Key;
                                        List<IDrawObject> list3 = key.CloseShapeParam.DrawingObjects.CloneWithSameId();
                                        CloseShapeTool closeShapeTool_ = ShapeHelper.CloneCloseShapeWithSameId(key.TopBevelCloseShape);
                                        CloseShapeTool closeShapeTool_2 = ShapeHelper.CloneCloseShapeWithSameId(key.BottomBevelCloseShape);
                                        foreach (IDrawObject item2 in item.Value)
                                        {
                                            method_4(item2, ibevel_);
                                        }
                                        method_5(ibevel_, item.Value, key.CloseShapeParam.DrawingObjects);
                                        if (bool_3)
                                        {
                                            CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoBevelOffsetExtended(cAMShapeTool.UniqueID, key.Id, closeShapeTool_, closeShapeTool_2, list3));
                                        }
                                        if (int_0 == 0 || int_0 == 2)
                                        {
                                            BevelCuttingType bevelCuttingType = BevelCuttingType.Top;
                                            if (int_0 == 2)
                                            {
                                                bevelCuttingType = BevelCuttingType.Bottom;
                                            }
                                            BevelShapeHelper.UpdateOffsetBevelProperty(item.Key, bevelCuttingType, bool_1: true);
                                            switch (bevelCuttingType)
                                            {
                                                case BevelCuttingType.Top:
                                                    if (item.Key.CloseShapeParam.DrawingObjects.Any((IDrawObject drawObject2) => drawObject2.ShapeParam.Bevel != null && drawObject2.ShapeParam.Bevel.OffsetBottomBevel))
                                                    {
                                                        BevelShapeHelper.UpdateOffsetBevelProperty(item.Key, BevelCuttingType.Bottom, bool_1: true);
                                                    }
                                                    break;
                                                case BevelCuttingType.Bottom:
                                                    if (item.Key.CloseShapeParam.DrawingObjects.Any((IDrawObject drawObject2) => drawObject2.ShapeParam.Bevel != null && drawObject2.ShapeParam.Bevel.OffsetTopBevel))
                                                    {
                                                        BevelShapeHelper.UpdateOffsetBevelProperty(item.Key, BevelCuttingType.Top, bool_1: true);
                                                    }
                                                    break;
                                            }
                                        }
                                        CloseShapeCuttingSequence.SetCloseShapeCuttingSequence(key, CurrentCanvas.ConfigurationSettings.BevelSetting.BevelCuttingSequence);
                                    }
                                    break;
                                }
                            case 2:
                                method_2(cAMShapeTool, ibevel_);
                                CloseShapeCuttingSequence.SetCloseShapeCuttingSequence(cAMShapeTool, CurrentCanvas.ConfigurationSettings.BevelSetting.BevelCuttingSequence);
                                break;
                        }
                        if (BevelOffset.CurrentCanvas == null)
                        {
                            BevelOffset.CurrentCanvas = CurrentCanvas;
                        }
                        BevelOffset.ApplyBevelOffset(cAMShapeTool, bool_3: true, bool_4: true);
                        BevelShapeHelper.AssignBevelOnRemainingObjects(cAMShapeTool, int_1);
                        LoopHelper.CreateLoopsAutomaticOnBevelOperation(CurrentCanvas, cAMShapeTool);
                        BevelShapeHelper.DisableSideCutting(cAMShapeTool);
                        method_7(wPFCamCanvas, cAMShapeTool);
                        CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
                        method_0(wPFCamCanvas);
                        method_1(wPFCamCanvas, bool_5: false);
                        cAMShapeTool.SetDirtyFlagOn();
                        BevelShapeHelper.AdjustCamShapeInsideSheet(wPFCamCanvas, cAMShapeTool);
                        mIsCanceled = false;
                        CurrentCanvas.DoInvalidate();
                        return;
                    }
            }
            method_0(wPFCamCanvas);
            method_1(wPFCamCanvas, bool_5: false);
        }

        private void method_0(CamCanvas wpfcamCanvas_0)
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
                }
            }
        }

        private void method_1(CamCanvas wpfcamCanvas_0, bool bool_5)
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

        private void method_2(CAMShapeTool camshapeTool_0, IBevel ibevel_0)
        {
            Configuration.GetConfiguration();
            CloseShapeTool closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, bool_0: true);
            List<IDrawObject> drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
            CloseShapeTool topBevelCloseShape = closeShapeTool.TopBevelCloseShape;
            CloseShapeTool bottomBevelCloseShape = closeShapeTool.BottomBevelCloseShape;
            foreach (IDrawObject drawingObject in camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects)
            {
                SetBevelParameter(drawingObject, ibevel_0);
            }
            if (bool_3)
            {
                CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoBevelOffsetExtended(camshapeTool_0.UniqueID, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.Id, topBevelCloseShape, bottomBevelCloseShape, drawingObjects));
            }
            bool_3 = false;
            foreach (CloseShapeTool closedShapeInnerObject in camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects)
            {
                closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(closedShapeInnerObject, bool_0: true);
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

        private void method_4(IDrawObject idrawObject_0, IBevel ibevel_0)
        {
            SetBevelParameter(idrawObject_0, ibevel_0);
        }

        private void method_5(IBevel ibevel_0, List<IDrawObject> list_1, List<IDrawObject> list_2)
        {
            if (list_2.IsNullOrEmpty())
            {
                return;
            }
            IEnumerable<IDrawObject> enumerable = list_2.Where((IDrawObject idrawObject_0) => idrawObject_0.ShapeParam.IsGeneratedObject());
            if (enumerable.IsNullOrEmpty())
            {
                return;
            }
            enumerable = enumerable.Where((IDrawObject idrawObject_0) => list_1.Any((IDrawObject idrawObject_1) => ShapeHelper.IsObjectsConnected(idrawObject_1, idrawObject_0)));
            if (ibevel_0.TopHeight > 0.0)
            {
                method_6(BevelCuttingType.Top, ibevel_0, enumerable, list_2);
            }
            if (ibevel_0.BottomHeight > 0.0)
            {
                method_6(BevelCuttingType.Bottom, ibevel_0, enumerable, list_2);
            }
        }

        private void method_6(BevelCuttingType bevelCuttingType_0, IBevel ibevel_0, IEnumerable<IDrawObject> ienumerable_0, IEnumerable<IDrawObject> ienumerable_1)
        {
            List<IDrawObject> list = new();
            switch (bevelCuttingType_0)
            {
                case BevelCuttingType.Top:
                    list = BevelShapeHelper.smethod_17(BevelCuttingType.Top, ibevel_0.TopAngle, ibevel_0.TopHeight, ienumerable_1);
                    break;
                case BevelCuttingType.Bottom:
                    list = BevelShapeHelper.smethod_17(BevelCuttingType.Bottom, ibevel_0.BottomAngle, ibevel_0.BottomHeight, ienumerable_1);
                    break;
            }
            if (list.IsNullOrEmpty())
            {
                return;
            }
            Dictionary<IDrawObject, int> dictionary = new();
            foreach (IDrawObject item in list)
            {
                if (item.ShapeParam.IsGeneratedObject())
                {
                    continue;
                }
                foreach (IDrawObject item2 in ienumerable_0)
                {
                    if (ShapeHelper.IsObjectsConnected(item, item2))
                    {
                        int value;
                        if (dictionary.TryGetValue(item2, out value))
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

        private bool IsSameBevelParameters(List<IDrawObject> drawingObjects)
        {
            if (drawingObjects != null && drawingObjects.Count != 0)
            {
                int num = 0;
                while (true)
                {
                    if (num < drawingObjects.Count)
                    {
                        IBevel bevel = drawingObjects[num].ShapeParam.Bevel;
                        if (bevel != null)
                        {
                            int index = (num + 1) % drawingObjects.Count;
                            IBevel bevel2 = drawingObjects[index].ShapeParam.Bevel;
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

        private void method_7(CamCanvas wpfcamCanvas_0, CAMShapeTool camshapeTool_0)
        {
            if (camshapeTool_0 == null)
            {
                return;
            }
            ToolPath toolPath = wpfcamCanvas_0.ToolPath;
            List<LeadPoint> list = toolPath.Where((LeadPoint leadPoint_0) => leadPoint_0.CamShape != null && leadPoint_0.CamShape.UniqueID == camshapeTool_0.UniqueID).ToList();
            if (list.IsNullOrEmpty())
            {
                return;
            }
            int num = toolPath.IndexOf(list.First());
            if (num < 0)
            {
                return;
            }
            List<LeadPoint> list2 = LeadHelper.smethod_44(wpfcamCanvas_0, camshapeTool_0);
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
                CamCanvas wPFCamCanvas = CurrentCanvas as CamCanvas;
                method_1(wPFCamCanvas, wPFCamCanvas.IsBevelEdgeSelectionModeOn);
                return false;
            }
            return true;
        }

    }
}
