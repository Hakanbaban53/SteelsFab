using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.ShapeHelpers;

namespace SteelsCAM.CadCam.Command
{
    public class CommonCutLeadPatternRemoveCommand(bool bool4) : BaseCommand
    {
        [field: CompilerGenerated]
        private List<CAMShapeTool> MCommonCutShape
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        private List<CloseShapeTool> MCommonCutOuterCloseShapes
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        private List<IDrawObject> MAllDrawingObjects
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        private CommonCutLeadPatternSelectionHelper.CommonCutLeadDetail MCommonCutLeadDetail
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        private bool MRemoveAllPattern
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        } = bool4;

        public override void Execute()
        {
            if (!CanExecute() || !method_0())
            {
                return;
            }
            if (!MRemoveAllPattern)
            {
                if (method_1() && method_5())
                {
                    ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
                    _ = method_3();
                }
            }
            else
            {
                GuideTool.RemoveGuideFromCanvas(CurrentCanvas, CommonEnums.eShape.CommonCutLeadGuide);
                CommonCutLeadPatternSelectionHelper.DeleteCommonCutPattern(CurrentCanvas, [.. CurrentCanvas.DataModel.SelectedObjects.OfType<CAMShapeTool>()]);
                CurrentCanvas.DataModel.RemoveSelectedObjects();
            }
        }

        public override void Execute(UnitPoint mousePoint, List<IDrawObject> hitList, CommandEnums.CommandSenderType commandSenderType)
        {
            if (CanExecute())
            {
                if (commandSenderType == CommandEnums.CommandSenderType.MouseUp && CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step1 && hitList != null && hitList.Count != 0)
                {
                    _ = method_7(mousePoint);
                }
            }
        }

        public override void ShowCommandStatus()
        {
            string string_ = string.Empty;
            string statusBarMessage = CurrentCanvas.GetStatusBarMessage("DELETE_PATTERN");
            CommandEnums.CommandStatusExtended currentCommandStatusExtended = CurrentCommandStatusExtended;
            if (currentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step1)
            {
                string_ = CurrentCanvas.GetStatusBarMessage("CLICK_ON_PATTERN_TO_DELETE");
            }
            CurrentCanvas.SetStatusBarMessage(statusBarMessage, string_);
        }

        private bool method_0()
        {
            return CurrentCanvas.DataModel.SelectedCount > 0;
        }

        private bool method_1()
        {
            if (CurrentCanvas.DataModel.SelectedObjects.Any(idrawObject_0 => (idrawObject_0 as CAMShapeTool).CommoncutGroupId == CommonConstants.DefaultCommonCutGroupId))
            {
                return false;
            }
            if (CommonCutLeadPatternSelectionHelper.CommonCutLeadDetailList != null && CommonCutLeadPatternSelectionHelper.CommonCutLeadDetailList.Count != 0)
            {
                if (CurrentCanvas.DataModel.SelectedObjects.Select(idrawObject_0 => (idrawObject_0 as CAMShapeTool).CommoncutGroupId).Distinct().ToList()
                    .Count > 1)
                {
                    return false;
                }
                MCommonCutShape = [];
                foreach (IDrawObject selectedObject in CurrentCanvas.DataModel.SelectedObjects)
                {
                    CAMShapeTool? cAMShapeTool = selectedObject as CAMShapeTool;
                    if (cAMShapeTool.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId)
                    {
                        MCommonCutShape.Add(cAMShapeTool);
                        continue;
                    }
                    MCommonCutShape.Clear();
                    return false;
                }
                MAllDrawingObjects = method_2(CommonEnums.eOperationMode.CommoncutIgnore);
                CurrentCanvas.DataModel.RemoveSelectedObjects();
                return true;
            }
            return false;
        }

        private List<IDrawObject>? method_2(CommonEnums.eOperationMode eOperationMode_0)
        {
            if (MCommonCutShape == null)
            {
                return null;
            }
            List<IDrawObject> list = [];
            foreach (CAMShapeTool item in MCommonCutShape)
            {
                list.AddRange(item.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects);
                _ = list.RemoveAll(idrawObject_0 => idrawObject_0.ObjectType == CommonEnums.eShape.Line && idrawObject_0.OperationMode.Mode == eOperationMode_0);
            }
            return list;
        }

        private bool method_3()
        {
            if (CommonCutLeadPatternSelectionHelper.CommonCutLeadDetailList != null && CommonCutLeadPatternSelectionHelper.CommonCutLeadDetailList.Count != 0)
            {
                MCommonCutLeadDetail = CommonCutLeadPatternSelectionHelper.CommonCutLeadDetailList.FirstOrDefault(commonCutLeadDetail_1 => commonCutLeadDetail_1.CommonCutGroupId == MCommonCutShape.First().CommoncutGroupId);
                return MCommonCutLeadDetail != null;
            }
            return false;
        }

        private bool method_5()
        {
            if (MCommonCutShape == null)
            {
                return false;
            }
            if (MCommonCutOuterCloseShapes == null)
            {
                MCommonCutOuterCloseShapes = [];
            }
            else
            {
                MCommonCutOuterCloseShapes.Clear();
            }
            foreach (CAMShapeTool item in MCommonCutShape)
            {
                MCommonCutOuterCloseShapes.Add(item.CAMShapeParam.ClosedShapeOuterLayer);
            }
            return MCommonCutOuterCloseShapes != null && MCommonCutOuterCloseShapes.Count != 0;
        }

        private bool method_6(UnitPoint unitPoint_1)
        {
            if (MCommonCutOuterCloseShapes != null && MCommonCutOuterCloseShapes.Count != 0)
            {
                foreach (CloseShapeTool mCommonCutOuterCloseShape in MCommonCutOuterCloseShapes)
                {
                    if (mCommonCutOuterCloseShape.IsPointInside(unitPoint_1))
                    {
                        return true;
                    }
                }
                return false;
            }
            return false;
        }

        private bool method_7(UnitPoint unitPoint_1)
        {
            if (CurrentCanvas == null)
            {
                return false;
            }
            if (MCommonCutLeadDetail == null)
            {
                return false;
            }
            if (MAllDrawingObjects != null && MAllDrawingObjects.Count != 0)
            {
                if (MCommonCutOuterCloseShapes != null && MCommonCutOuterCloseShapes.Count != 0)
                {
                    if (!method_6(unitPoint_1))
                    {
                        return false;
                    }
                    Guid guid_0 = Guid.Empty;
                    foreach (CommonCutLeadPatternSelectionHelper.LeadObjectDetail leadObject in MCommonCutLeadDetail.LeadObjects)
                    {
                        if (leadObject.LeadObject.PointInObject(CurrentCanvas, unitPoint_1))
                        {
                            guid_0 = leadObject.LeadGroupId;
                            break;
                        }
                    }
                    if (guid_0 == Guid.Empty)
                    {
                        return false;
                    }
                    List<CommonCutLeadPatternSelectionHelper.LeadObjectDetail> source = [.. MCommonCutLeadDetail.LeadObjects.Where(leadObjectDetail_0 => leadObjectDetail_0.LeadGroupId == guid_0)];
                    foreach (CommonCutLeadPatternSelectionHelper.LeadObjectDetail item in source.ToList())
                    {
                        GuideTool.RemoveGuideFromCanvas(CurrentCanvas, item.LeadDirectionGuideArrow);
                    }
                    _ = CommonCutLeadPatternSelectionHelper.CommonCutLeadDetailList.FirstOrDefault(commonCutLeadDetail_1 => commonCutLeadDetail_1.CommonCutGroupId == MCommonCutLeadDetail.CommonCutGroupId).LeadObjects.RemoveAll(leadObjectDetail_0 => leadObjectDetail_0.LeadGroupId == guid_0);
                    foreach (CommonCutLeadPatternSelectionHelper.CommonCutLeadDetail item2 in CommonCutLeadPatternSelectionHelper.CommonCutLeadDetailList.ToList())
                    {
                        if (item2.LeadObjects.Count == 0)
                        {
                            _ = CommonCutLeadPatternSelectionHelper.CommonCutLeadDetailList.Remove(item2);
                        }
                    }
                    return true;
                }
                return false;
            }
            return false;
        }
    }
}
