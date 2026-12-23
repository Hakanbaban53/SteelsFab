using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.Serialization;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.UndoRedo;
using SteelsCAM.CadCam.Canvases;
using SteelsCAM.DrawingGeometry;
using SteelsCAM.CadCam.CAM.Commands;

namespace SteelsCAM.CadCam.CAM.Lead
{
    [Serializable]
    public class ToolPath : Collection<LeadPoint>
    {
        [NonSerialized]
        private CamCanvas _parentCamCanvas;

        [NonSerialized]
        private bool _isToolPathDirty;

        private Dictionary<string, LeadPoint> _originalDrawingObjects;

        private Dictionary<string, List<LeadPoint>> _originalDrawingObjectsEx;
        [NonSerialized]
        private ToolPathGeometryDrawingObjects? _toolPathGeometryDrawingObjects;

        public CamCanvas ParentCamCanvas
        {
            get => _parentCamCanvas; set => _parentCamCanvas = value;
        }

        private UndoRedoBuffer UndoRedoBuffer => ParentCamCanvas.DataModel.UndoRedoBuffer;

        public ToolPath()
        {
            _originalDrawingObjects = [];
            _originalDrawingObjectsEx = [];
        }

        public ToolPath(CamCanvas wpfcamCanvas0)
        {
            ParentCamCanvas = wpfcamCanvas0;
            _originalDrawingObjects = [];
            _originalDrawingObjectsEx = [];
        }

        protected override void SetItem(int index, LeadPoint item)
        {
            if (index >= 0 && index < Count)
            {
                LeadPoint leadPoint = base[index];
                if (ParentCamCanvas != null && UndoRedoBuffer.CanCapture)
                {
                    UndoRedoLeadUpdate iundoRedoBase_ = new(leadPoint, index);
                    UndoRedoBuffer.AddCommand(iundoRedoBase_);
                }
                Smethod1(leadPoint);
                Method7(leadPoint);
                base.SetItem(index, item);
                ArgumentNullException.ThrowIfNull(item);
                if (item.OriginalDrawObject != null)
                {
                    _originalDrawingObjects[item.OriginalDrawObject.Id] = item;
                    Method3(item, leadPoint);
                }
                Smethod0(item);
                UpdateToolPathDrawing();
            }
        }

        protected override void ClearItems()
        {
            if (ParentCamCanvas != null && UndoRedoBuffer.CanCapture)
            {
                for (int i = 0; i < Count; i++)
                {
                    LeadPoint leadPoint_ = base[i];
                    UndoRedoLeadRemove iundoRedoBase_ = new(leadPoint_, i);
                    UndoRedoBuffer.AddCommand(iundoRedoBase_);
                }
            }
            using (IEnumerator<LeadPoint> enumerator = GetEnumerator())
            {
                while (enumerator.MoveNext())
                {
                    LeadPoint current = enumerator.Current;
                    Smethod1(current);
                    FlyCutCommand.CleaupAndReset(current);
                }
            }
            _originalDrawingObjects.Clear();
            _originalDrawingObjectsEx.Clear();
            base.ClearItems();
            UpdateToolPathDrawing();
        }

        protected override void RemoveItem(int index)
        {
            if (index >= 0 && index < Count)
            {
                LeadPoint leadPoint = base[index];
                if (ParentCamCanvas != null && UndoRedoBuffer.CanCapture)
                {
                    UndoRedoLeadRemove iundoRedoBase_ = new(leadPoint, index);
                    UndoRedoBuffer.AddCommand(iundoRedoBase_);
                }
                Smethod1(leadPoint);
                if (leadPoint.OriginalDrawObject != null)
                {
                    _ = _originalDrawingObjects.Remove(leadPoint.OriginalDrawObject.Id);
                    Method5(leadPoint);
                }
                base.RemoveItem(index);
                UpdateToolPathDrawing();
            }
        }

        protected override void InsertItem(int index, LeadPoint item)
        {
            if (item == null || index < 0 || index > Count)
            {
                return;
            }
            if (index == 0 && item is not OriginLeadPoint)
            {
                if (ParentCamCanvas != null)
                {
                    Insert(0, new OriginLeadPoint(ParentCamCanvas.OriginPoint));
                }
                else
                {
                    Insert(0, new OriginLeadPoint());
                }
                index++;
            }
            if (item.Type == BevelCuttingType.Side)
            {
                if (item is CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint4)
                {
                    if (item.OriginalDrawObject != null && _originalDrawingObjectsEx.TryGetValue(item.OriginalDrawObject.Id, out List<LeadPoint>? list))
                    {
                        double halfLineWidth = 0.1;
                        CutEdgeNotCutEdgeCloseShapeLeadPoint? cutEdgeNotCutEdgeCloseShapeLeadPoint = cutEdgeNotCutEdgeCloseShapeLeadPoint4;
                        for (int i = 0; i < cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints.Count; i++)
                        {
                            CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint = cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints[i];
                            if (cutEdgeNotCutEdgeLeadPoint.FlyCutData != null && cutEdgeNotCutEdgeLeadPoint.FlyCutData.HasLeadGeneratedByFlyCut)
                            {
                                continue;
                            }
                            foreach (LeadPoint item2 in list)
                            {
                                if (item2.IsPointOnLeadPointDrawingObjects(cutEdgeNotCutEdgeLeadPoint.LiPointOnShape, halfLineWidth))
                                {
                                    cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints.RemoveAt(i);
                                    i--;
                                }
                            }
                        }
                        if (cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints.Count == 0)
                        {
                            return;
                        }
                    }
                }
                else if ((item.OriginalDrawObject != null && _originalDrawingObjects.ContainsKey(item.OriginalDrawObject.Id)) || (item is OriginLeadPoint && Count > 0))
                {
                    bool flag = true;
                    if (item is not LastCutCloseShapeLeadPoint)
                    {
                        LeadPoint leadPoint = _originalDrawingObjects[item.OriginalDrawObject.Id];
                        if (leadPoint is not null and LastCutCloseShapeLeadPoint)
                        {
                            LastCutCloseShapeLeadPoint? lastCutCloseShapeLeadPoint = leadPoint as LastCutCloseShapeLeadPoint;
                            CloseShapeTool? closeShapeTool = item.OriginalDrawObject as CloseShapeTool;
                            foreach (LastCutEdgeLeadPoint lastCutEdgeLeadPoint in lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints)
                            {
                                CloseShapeTool? closeShapeTool2 = lastCutEdgeLeadPoint.OriginalDrawObject as CloseShapeTool;
                                switch (item.Type)
                                {
                                    case BevelCuttingType.Side:
                                        if (!(closeShapeTool.Id == closeShapeTool2.Id))
                                        {
                                            flag = false;
                                            break;
                                        }
                                        return;
                                    case BevelCuttingType.Top:
                                        if (closeShapeTool.Id == closeShapeTool2.Id)
                                        {
                                            return;
                                        }
                                        break;
                                    case BevelCuttingType.Bottom:
                                        if (closeShapeTool.Id == closeShapeTool2.Id)
                                        {
                                            return;
                                        }
                                        break;
                                    default:
                                        break;
                                }
                            }
                        }
                        else if (leadPoint.GetType() != item.GetType() && leadPoint.FlyCutData == null)
                        {
                            flag = false;
                        }
                    }
                    if (flag)
                    {
                        return;
                    }
                }
            }
            else
            {
                BevelCloseShapeLeadPoint? bevelCloseShapeLeadPoint = item as BevelCloseShapeLeadPoint;
                LeadPoint? leadPoint2 = FindLeadPointByCloseShapeID(bevelCloseShapeLeadPoint.OriginalSideCloseShape.Id, BevelCuttingType.Side);
                if (leadPoint2 is not null and LastCutCloseShapeLeadPoint)
                {
                    LastCutCloseShapeLeadPoint? lastCutCloseShapeLeadPoint2 = leadPoint2 as LastCutCloseShapeLeadPoint;
                    CloseShapeTool? closeShapeTool3 = item.OriginalDrawObject as CloseShapeTool;
                    bool flag2 = LeadPoint.Smethod_3(lastCutCloseShapeLeadPoint2.OriginalSideCloseShape);
                    switch (item.Type)
                    {
                        case BevelCuttingType.Top:
                            if (!flag2 && closeShapeTool3.Id == lastCutCloseShapeLeadPoint2.OriginalTopCloseShape.Id)
                            {
                                return;
                            }
                            break;
                        case BevelCuttingType.Bottom:
                            if (!flag2 && closeShapeTool3.Id == lastCutCloseShapeLeadPoint2.OriginalBottomCloseShape.Id)
                            {
                                return;
                            }
                            break;
                        case BevelCuttingType.Side:
                        default:
                            break;
                    }
                }
                else if (bevelCloseShapeLeadPoint != null && ApplicationInfo.ApplicationMode.Equals(CommonEnums.eApplicationMode.PipeCam))
                {
                    if (item.OriginalDrawObject != null && _originalDrawingObjectsEx.TryGetValue(item.OriginalDrawObject.Id, out List<LeadPoint>? list2))
                    {
                        double halfLineWidth2 = 0.1;
                        for (int j = 0; j < bevelCloseShapeLeadPoint.BevelLeadPoints.Count; j++)
                        {
                            BevelLeadPoint bevelLeadPoint = bevelCloseShapeLeadPoint.BevelLeadPoints[j];
                            foreach (LeadPoint item3 in list2)
                            {
                                BevelCloseShapeLeadPoint? bevelCloseShapeLeadPoint2 = item3 as BevelCloseShapeLeadPoint;
                                if (bevelCloseShapeLeadPoint2.IsPointOnLeadPointDrawingObjects(bevelLeadPoint.LiPointOnShape, halfLineWidth2))
                                {
                                    bevelCloseShapeLeadPoint.BevelLeadPoints.RemoveAt(j);
                                    j--;
                                }
                            }
                        }
                        if (bevelCloseShapeLeadPoint.BevelLeadPoints.Count == 0)
                        {
                            return;
                        }
                    }
                }
                else if (FindLeadPointByCloseShapeID(item.OriginalDrawObject.Id, item.Type) != null || (item is OriginLeadPoint && Count > 0))
                {
                    return;
                }
            }
            base.InsertItem(index, item);
            if (item.OriginalDrawObject != null)
            {
                if (ApplicationInfo.ApplicationMode.Equals(CommonEnums.eApplicationMode.PipeCam))
                {
                    if (_originalDrawingObjects.ContainsKey(item.OriginalDrawObject.Id))
                    {
                        if (_originalDrawingObjects[item.OriginalDrawObject.Id] is BevelCloseShapeLeadPoint)
                        {
                            BevelCloseShapeLeadPoint? bevelCloseShapeLeadPoint3 = _originalDrawingObjects[item.OriginalDrawObject.Id].Clone() as BevelCloseShapeLeadPoint;
                            BevelCloseShapeLeadPoint? bevelCloseShapeLeadPoint4 = item as BevelCloseShapeLeadPoint;
                            bevelCloseShapeLeadPoint3.BevelLeadPoints.AddRange(bevelCloseShapeLeadPoint4.BevelLeadPoints);
                            _originalDrawingObjects[item.OriginalDrawObject.Id] = bevelCloseShapeLeadPoint3;
                        }
                        else if (_originalDrawingObjects[item.OriginalDrawObject.Id] is CutEdgeNotCutEdgeCloseShapeLeadPoint)
                        {
                            CutEdgeNotCutEdgeCloseShapeLeadPoint? cutEdgeNotCutEdgeCloseShapeLeadPoint2 = _originalDrawingObjects[item.OriginalDrawObject.Id].Clone() as CutEdgeNotCutEdgeCloseShapeLeadPoint;
                            CutEdgeNotCutEdgeCloseShapeLeadPoint? cutEdgeNotCutEdgeCloseShapeLeadPoint3 = item as CutEdgeNotCutEdgeCloseShapeLeadPoint;
                            cutEdgeNotCutEdgeCloseShapeLeadPoint2.CutEdgeNotCutEdgeLeadPoints.AddRange(cutEdgeNotCutEdgeCloseShapeLeadPoint3.CutEdgeNotCutEdgeLeadPoints);
                            _originalDrawingObjects[item.OriginalDrawObject.Id] = cutEdgeNotCutEdgeCloseShapeLeadPoint2;
                        }
                        else
                        {
                            _originalDrawingObjects[item.OriginalDrawObject.Id] = item;
                        }
                    }
                    else
                    {
                        _originalDrawingObjects[item.OriginalDrawObject.Id] = item;
                    }
                    Method4(item);
                }
                else
                {
                    LeadPoint? leadPoint_ = null;
                    if (_originalDrawingObjects.TryGetValue(item.OriginalDrawObject.Id, out LeadPoint? value))
                    {
                        leadPoint_ = value;
                    }
                    _originalDrawingObjects[item.OriginalDrawObject.Id] = item;
                    Method3(item, leadPoint_);
                }
            }
            Smethod0(item);
            if (ApplicationInfo.ApplicationMode.Equals(CommonEnums.eApplicationMode.PipeCam) && (item is BevelCloseShapeLeadPoint || item is CutEdgeNotCutEdgeCloseShapeLeadPoint))
            {
                (item.OriginalDrawObject as CloseShapeTool).LeadPoint = GetleadPointFromDictionary(item);
            }
            if (ParentCamCanvas != null && UndoRedoBuffer.CanCapture)
            {
                UndoRedoLeadAdd iundoRedoBase_ = new(item, index);
                UndoRedoBuffer.AddCommand(iundoRedoBase_);
            }
            UpdateToolPathDrawing();
        }

        public int FindIndex(Func<LeadPoint, bool> func0)
        {
            if (this == null)
            {
                throw new ArgumentNullException("items");
            }
            ArgumentNullException.ThrowIfNull(func0);
            int num = 0;
            using IEnumerator<LeadPoint> enumerator = GetEnumerator();
            while (enumerator.MoveNext())
            {
                LeadPoint current = enumerator.Current;
                if (!func0(current))
                {
                    num++;
                    continue;
                }
                return num;
            }
            return -1;
        }

        public List<LeadPoint> FindAll(Func<LeadPoint, bool> func0)
        {
            if (this == null)
            {
                throw new ArgumentNullException("items");
            }
            ArgumentNullException.ThrowIfNull(func0);
            List<LeadPoint> list = [];
            using IEnumerator<LeadPoint> enumerator = GetEnumerator();
            while (enumerator.MoveNext())
            {
                LeadPoint current = enumerator.Current;
                if (func0(current))
                {
                    list.Add(current);
                }
            }
            return list;
        }

        public void RemoveAll(Predicate<LeadPoint> predicate0)
        {
            ArgumentNullException.ThrowIfNull(predicate0);
            for (int i = 0; i < Count; i++)
            {
                LeadPoint leadPoint = base[i];
                if (predicate0(leadPoint))
                {
                    _ = Remove(leadPoint);
                    i--;
                }
            }
            UpdateToolPathDrawing();
        }

        public void AddRange(IEnumerable<LeadPoint> ienumerable0)
        {
            ArgumentNullException.ThrowIfNull(ienumerable0);
            foreach (LeadPoint item in ienumerable0)
            {
                Add(item);
            }
            UpdateToolPathDrawing();
        }

        public void MoveLeadPoint(CAMShapeTool camshapeTool0, UnitPoint unitPoint0)
        {
            ArgumentNullException.ThrowIfNull(camshapeTool0);
            FindAllLeadPoint(camshapeTool0.CAMShapeParam.ClosedShapeOuterLayer).ForEach(leadPoint_0 =>
            {
                LeadHelper.MoveLeadPoint(leadPoint_0, unitPoint0);
            });
            if (camshapeTool0.CAMShapeParam.ClosedShapeOuterLayer.TopBevelCloseShape != null)
            {
                int num = FindIndex(leadPoint_0 => leadPoint_0.OriginalDrawObject != null && leadPoint_0.OriginalDrawObject.Id == camshapeTool0.CAMShapeParam.ClosedShapeOuterLayer.TopBevelCloseShape.Id);
                if (num != -1)
                {
                    LeadHelper.MoveLeadPoint(base[num], unitPoint0);
                }
            }
            if (camshapeTool0.CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape != null)
            {
                int num2 = FindIndex(leadPoint_0 => leadPoint_0.OriginalDrawObject != null && leadPoint_0.OriginalDrawObject.Id == camshapeTool0.CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape.Id);
                if (num2 != -1)
                {
                    LeadHelper.MoveLeadPoint(base[num2], unitPoint0);
                }
            }
            foreach (CloseShapeTool closeShapeTool_0 in camshapeTool0.CAMShapeParam.ClosedShapeInnerObjects)
            {
                FindAllLeadPoint(closeShapeTool_0).ForEach(leadPoint_0 =>
                {
                    LeadHelper.MoveLeadPoint(leadPoint_0, unitPoint0);
                });
                if (closeShapeTool_0.TopBevelCloseShape != null)
                {
                    int num3 = FindIndex(leadPoint_0 => leadPoint_0.OriginalDrawObject != null && leadPoint_0.OriginalDrawObject.Id == closeShapeTool_0.TopBevelCloseShape.Id);
                    if (num3 != -1)
                    {
                        LeadHelper.MoveLeadPoint(base[num3], unitPoint0);
                    }
                }
                if (closeShapeTool_0.BottomBevelCloseShape != null)
                {
                    int num4 = FindIndex(leadPoint_0 => leadPoint_0.OriginalDrawObject != null && leadPoint_0.OriginalDrawObject.Id == closeShapeTool_0.BottomBevelCloseShape.Id);
                    if (num4 != -1)
                    {
                        LeadHelper.MoveLeadPoint(base[num4], unitPoint0);
                    }
                }
            }
            foreach (CloseShapeTool markingShape in camshapeTool0.CAMShapeParam.MarkingShapes)
            {
                LeadHelper.MoveLeadPoint(FindLeadPoint(markingShape), unitPoint0);
            }
            foreach (CloseShapeTool openShape in camshapeTool0.CAMShapeParam.OpenShapes)
            {
                LeadHelper.MoveLeadPoint(FindLeadPoint(openShape), unitPoint0);
            }
            foreach (IDrawObject commonCutObject in camshapeTool0.CAMShapeParam.CommonCutObjects)
            {
                LeadHelper.MoveLeadPoint(FindLeadPoint(commonCutObject), unitPoint0);
            }
            camshapeTool0.UpdateMeasurementsAndLocation();
            UpdateToolPathDrawing();
        }

        public bool RotateLeadPoint(CAMShapeTool camshapeTool0, double double0, UnitPoint unitPoint0, CamCanvas? wpfcamCanvas0 = null)
        {
            bool result = true;
            int num = FindIndex(leadPoint_0 => leadPoint_0.IsMatching(camshapeTool0.CAMShapeParam.ClosedShapeOuterLayer));
            bool bool_ = false;
            if (num != -1 && base[num] is not MicroJointCloseShapeLeadPoint)
            {
                UnitPoint liloPointOnShape = base[num].LiloPointOnShape;
                liloPointOnShape = PointHelper.GetRotatedPoint(liloPointOnShape, unitPoint0, double0);
                ArgumentNullException.ThrowIfNull(camshapeTool0);
                result = LeadHelper.MoveLeadPointManually(camshapeTool0.CAMShapeParam.ClosedShapeOuterLayer, camshapeTool0, liloPointOnShape, wpfcamCanvas0, bool2: false, ref bool_);
            }
            ArgumentNullException.ThrowIfNull(camshapeTool0);
            if (camshapeTool0.CAMShapeParam.ClosedShapeOuterLayer.TopBevelCloseShape != null)
            {
                int num2 = FindIndex(leadPoint_0 => leadPoint_0.OriginalDrawObject != null && leadPoint_0.OriginalDrawObject.Id == camshapeTool0.CAMShapeParam.ClosedShapeOuterLayer.TopBevelCloseShape.Id);
                if (num2 != -1)
                {
                    result = LeadHelper.RotateLeadPoint(base[num2], double0, unitPoint0);
                }
            }
            if (camshapeTool0.CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape != null)
            {
                int num3 = FindIndex(leadPoint_0 => leadPoint_0.OriginalDrawObject != null && leadPoint_0.OriginalDrawObject.Id == camshapeTool0.CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape.Id);
                if (num3 != -1)
                {
                    result = LeadHelper.RotateLeadPoint(base[num3], double0, unitPoint0);
                }
            }
            using (List<CloseShapeTool>.Enumerator enumerator = camshapeTool0.CAMShapeParam.ClosedShapeInnerObjects.GetEnumerator())
            {
                while (enumerator.MoveNext())
                {
                    Func<LeadPoint, bool>? func = null;
                    CloseShapeTool closeShapeTool_0 = enumerator.Current;
                    func = leadPoint_0 => leadPoint_0.IsMatching(closeShapeTool_0);
                    num = FindIndex(func);
                    if (num != -1)
                    {
                        UnitPoint liloPointOnShape2 = base[num].LiloPointOnShape;
                        liloPointOnShape2 = PointHelper.GetRotatedPoint(liloPointOnShape2, unitPoint0, double0);
                        if (base[num] is not MicroJointCloseShapeLeadPoint)
                        {
                            result = LeadHelper.MoveLeadPointManually(closeShapeTool_0, camshapeTool0, liloPointOnShape2, wpfcamCanvas0, bool2: true, ref bool_);
                        }
                    }
                    if (closeShapeTool_0.TopBevelCloseShape != null)
                    {
                        int num4 = FindIndex(leadPoint_0 => leadPoint_0.OriginalDrawObject != null && leadPoint_0.OriginalDrawObject.Id == closeShapeTool_0.TopBevelCloseShape.Id);
                        if (num4 != -1)
                        {
                            result = LeadHelper.RotateLeadPoint(base[num4], double0, unitPoint0);
                        }
                    }
                    if (closeShapeTool_0.BottomBevelCloseShape != null)
                    {
                        int num5 = FindIndex(leadPoint_0 => leadPoint_0.OriginalDrawObject != null && leadPoint_0.OriginalDrawObject.Id == closeShapeTool_0.BottomBevelCloseShape.Id);
                        if (num5 != -1)
                        {
                            result = LeadHelper.RotateLeadPoint(base[num5], double0, unitPoint0);
                        }
                    }
                }
            }
            foreach (CloseShapeTool markingShape in camshapeTool0.CAMShapeParam.MarkingShapes)
            {
                LeadPoint leadPoint = FindLeadPoint(markingShape);
                if (leadPoint != null)
                {
                    result = LeadHelper.RotateLeadPoint(leadPoint, double0, unitPoint0);
                }
            }
            foreach (CloseShapeTool openShape in camshapeTool0.CAMShapeParam.OpenShapes)
            {
                LeadPoint leadPoint2 = FindLeadPoint(openShape);
                if (leadPoint2 != null)
                {
                    result = LeadHelper.RotateLeadPoint(leadPoint2, double0, unitPoint0);
                }
            }
            foreach (IDrawObject commonCutObject in camshapeTool0.CAMShapeParam.CommonCutObjects)
            {
                LeadPoint leadPoint3 = FindLeadPoint(commonCutObject);
                if (leadPoint3 != null)
                {
                    result = LeadHelper.RotateLeadPoint(leadPoint3, double0, unitPoint0);
                }
            }
            UpdateToolPathDrawing();
            return result;
        }

        public bool RotateLeadPoints(CamCanvas wpfcamCanvas0, CAMShapeTool camshapeTool0, double double0, UnitPoint unitPoint0, bool bool0, bool bool1 = true)
        {
            if (!bool1)
            {
                return RotateLeadPoints(wpfcamCanvas0, camshapeTool0, double0, unitPoint0, bool0);
            }
            ArgumentNullException.ThrowIfNull(wpfcamCanvas0);
            Tuple<bool, Dictionary<int, LeadPoint>> rotatedLeadPoints = RotationHelper.GetRotatedLeadPoints(camshapeTool0, [.. wpfcamCanvas0.GetCamShapes()], this, wpfcamCanvas0.ConfigurationSettings, double0, unitPoint0);
            if (rotatedLeadPoints.Item1)
            {
                if (!rotatedLeadPoints.Item2.IsNullOrEmpty())
                {
                    LeadHelper.Smethod92(wpfcamCanvas0, this, rotatedLeadPoints.Item2, bool0);
                    UpdateToolPathDrawing();
                }
                return true;
            }
            return false;
        }

        public bool RotateLeadPoints(CamCanvas wpfcamCanvas0, CAMShapeTool camshapeTool0, double double0, UnitPoint unitPoint0, bool bool0)
        {
            if (Count < 2)
            {
                return true;
            }
            ArgumentNullException.ThrowIfNull(wpfcamCanvas0);
            _ = Configuration.GetConfiguration();
            Dictionary<int, LeadPoint> dictionary = [];
            int num = -1;
            ArgumentNullException.ThrowIfNull(camshapeTool0);
            foreach (LeadPoint item in FindAllLeadPoint(camshapeTool0.CAMShapeParam.ClosedShapeOuterLayer))
            {
                num = IndexOf(item);
                if (num != -1)
                {
                    LeadPoint? leadPoint = LeadHelper.Smethod94(item);
                    if (!LeadHelper.RotateLeadPoint(leadPoint, double0, unitPoint0))
                    {
                        return false;
                    }
                    dictionary.Add(num, leadPoint);
                }
            }
            if (camshapeTool0.CAMShapeParam.ClosedShapeOuterLayer.TopBevelCloseShape != null)
            {
                int num2 = FindIndex(leadPoint_0 => leadPoint_0.OriginalDrawObject != null && leadPoint_0.OriginalDrawObject.Id == camshapeTool0.CAMShapeParam.ClosedShapeOuterLayer.TopBevelCloseShape.Id);
                if (num2 != -1)
                {
                    LeadPoint? leadPoint2 = LeadHelper.Smethod94(base[num2]);
                    if (!LeadHelper.RotateLeadPoint(leadPoint2, double0, unitPoint0))
                    {
                        return false;
                    }
                    dictionary.Add(num2, leadPoint2);
                }
            }
            if (camshapeTool0.CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape != null)
            {
                int num3 = FindIndex(leadPoint_0 => leadPoint_0.OriginalDrawObject != null && leadPoint_0.OriginalDrawObject.Id == camshapeTool0.CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape.Id);
                if (num3 != -1)
                {
                    LeadPoint? leadPoint3 = LeadHelper.Smethod94(base[num3]);
                    if (!LeadHelper.RotateLeadPoint(leadPoint3, double0, unitPoint0))
                    {
                        return false;
                    }
                    dictionary.Add(num3, leadPoint3);
                }
            }
            foreach (CloseShapeTool closeShapeTool_0 in camshapeTool0.CAMShapeParam.ClosedShapeInnerObjects)
            {
                foreach (LeadPoint item2 in FindAllLeadPoint(closeShapeTool_0))
                {
                    num = IndexOf(item2);
                    if (num != -1)
                    {
                        LeadPoint? leadPoint4 = LeadHelper.Smethod94(item2);
                        if (!LeadHelper.RotateLeadPoint(leadPoint4, double0, unitPoint0))
                        {
                            return false;
                        }
                        dictionary.Add(num, leadPoint4);
                    }
                }
                if (closeShapeTool_0.TopBevelCloseShape != null)
                {
                    int num4 = FindIndex(leadPoint_0 => leadPoint_0.OriginalDrawObject != null && leadPoint_0.OriginalDrawObject.Id == closeShapeTool_0.TopBevelCloseShape.Id);
                    if (num4 != -1)
                    {
                        LeadPoint? leadPoint5 = LeadHelper.Smethod94(base[num4]);
                        if (!LeadHelper.RotateLeadPoint(leadPoint5, double0, unitPoint0))
                        {
                            return false;
                        }
                        dictionary.Add(num4, leadPoint5);
                    }
                }
                if (closeShapeTool_0.BottomBevelCloseShape == null)
                {
                    continue;
                }
                int num5 = FindIndex(leadPoint_0 => leadPoint_0.OriginalDrawObject != null && leadPoint_0.OriginalDrawObject.Id == closeShapeTool_0.BottomBevelCloseShape.Id);
                if (num5 != -1)
                {
                    LeadPoint? leadPoint6 = LeadHelper.Smethod94(base[num5]);
                    if (!LeadHelper.RotateLeadPoint(leadPoint6, double0, unitPoint0))
                    {
                        return false;
                    }
                    dictionary.Add(num5, leadPoint6);
                }
            }
            foreach (CloseShapeTool markingShape in camshapeTool0.CAMShapeParam.MarkingShapes)
            {
                LeadPoint leadPoint7 = FindLeadPoint(markingShape);
                if (leadPoint7 != null)
                {
                    LeadPoint? leadPoint8 = LeadHelper.Smethod94(leadPoint7);
                    if (!LeadHelper.RotateLeadPoint(leadPoint8, double0, unitPoint0))
                    {
                        return false;
                    }
                    num = IndexOf(leadPoint7);
                    dictionary.Add(num, leadPoint8);
                }
            }
            foreach (CloseShapeTool openShape in camshapeTool0.CAMShapeParam.OpenShapes)
            {
                LeadPoint leadPoint9 = FindLeadPoint(openShape);
                if (leadPoint9 != null)
                {
                    LeadPoint? leadPoint10 = LeadHelper.Smethod94(leadPoint9);
                    if (!LeadHelper.RotateLeadPoint(leadPoint10, double0, unitPoint0))
                    {
                        return false;
                    }
                    num = IndexOf(leadPoint9);
                    dictionary.Add(num, leadPoint10);
                }
            }
            foreach (IDrawObject commonCutObject in camshapeTool0.CAMShapeParam.CommonCutObjects)
            {
                LeadPoint leadPoint11 = FindLeadPoint(commonCutObject);
                if (leadPoint11 != null)
                {
                    LeadPoint? leadPoint12 = LeadHelper.Smethod94(leadPoint11);
                    if (!LeadHelper.RotateLeadPoint(leadPoint12, double0, unitPoint0))
                    {
                        return false;
                    }
                    num = IndexOf(leadPoint11);
                    dictionary.Add(num, leadPoint12);
                }
            }
            if (dictionary != null && dictionary.Count != 0)
            {
                LeadHelper.Smethod92(wpfcamCanvas0, this, dictionary, bool0);
                UpdateToolPathDrawing();
                return true;
            }
            return true;
        }

        public bool MirrorLeadPoints(CAMShapeTool camshapeTool0, CommonEnums.eFlipType eFlipType0, CamCanvas? wpfcamCanvas0 = null, double double0 = -1.0, bool bool0 = true)
        {
            _ = new Dictionary<int, LeadPoint>();
            ArgumentNullException.ThrowIfNull(wpfcamCanvas0);
            ArgumentNullException.ThrowIfNull(camshapeTool0);
            RectangleF boundingRectWOThreshold = camshapeTool0.GetBoundingRectWOThreshold();
            PointF location = boundingRectWOThreshold.Location;
            if (double0 == -1.0)
            {
                double0 = (eFlipType0 == CommonEnums.eFlipType.XFlip) ? LineHelper.LineMidpoint(new UnitPoint(location), new UnitPoint(location.X + boundingRectWOThreshold.Width, location.Y)).X : LineHelper.LineMidpoint(new UnitPoint(location), new UnitPoint(location.X, location.Y + boundingRectWOThreshold.Height)).Y;
            }
            Tuple<bool, Dictionary<int, LeadPoint>> mirroredLeadPoints = MirrorHelper.GetMirroredLeadPoints(eFlipType0, camshapeTool0, [.. wpfcamCanvas0.GetCamShapes()], wpfcamCanvas0, double0, bool0);
            if (mirroredLeadPoints.Item1)
            {
                if (!mirroredLeadPoints.Item2.IsNullOrEmpty())
                {
                    LeadHelper.Smethod92(wpfcamCanvas0, this, mirroredLeadPoints.Item2, bool_2: true);
                    UpdateToolPathDrawing();
                }
                return true;
            }
            return false;
        }

        public bool DeleteLeadPoint(string string0)
        {
            int num = FindLeadInOutPointByCloseShapeID(string0);
            if (num < 0)
            {
                return false;
            }
            RemoveAt(num);
            return true;
        }

        public void UpdateToolPathDrawing()
        {
            _isToolPathDirty = true;
        }

        public ToolPathGeometryDrawingObjects GetToolPathGeometryDrawingObjects()
        {
            if (!_isToolPathDirty)
            {
                return _toolPathGeometryDrawingObjects;
            }
            _isToolPathDirty = false;
            _toolPathGeometryDrawingObjects = Count > 1
                ? ShapeHelper.GetToolPathGeometryDrawingObjects([.. this], Method0(BevelCuttingType.Side), Method0(BevelCuttingType.Top), Method0(BevelCuttingType.Bottom))
                : null;
            return _toolPathGeometryDrawingObjects;
        }

        public int FindLeadInOutPointByCloseShapeID(string string0)
        {
            return FindIndex(leadPoint_0 => leadPoint_0.OriginalDrawObject != null && leadPoint_0.OriginalDrawObject.Id == string0);
        }

        public LeadPoint? FindLeadPointByCloseShapeID(string string0)
        {
            _ = _originalDrawingObjects.TryGetValue(string0, out LeadPoint? value);
            return value;
        }

        public int FindLeadPointIndexByCloseShapeID(string string0, BevelCuttingType bevelCuttingType0)
        {
            return FindIndex(leadPoint_0 => leadPoint_0.OriginalDrawObject != null && leadPoint_0.OriginalDrawObject.Id == string0 && leadPoint_0.Type == bevelCuttingType0);
        }

        public LeadPoint? FindLeadPointByCloseShapeID(CloseShapeTool? closeShapeTool0, BevelCuttingType bevelCuttingType0)
        {
            return closeShapeTool0 == null ? null : FindLeadPointByCloseShapeID(closeShapeTool0.Id, bevelCuttingType0);
        }

        public LeadPoint? FindLeadPointByCloseShapeID(string string0, BevelCuttingType bevelCuttingType0)
        {
            return _originalDrawingObjects.TryGetValue(string0, out LeadPoint? value) && value.Type == bevelCuttingType0 ? value : null;
        }

        public int FindLeadPointIndex(IDrawObject idrawObject0)
        {
            return FindIndex(leadPoint_0 => leadPoint_0.IsMatching(idrawObject0));
        }

        public int FindLeadPointIndex(IDrawObject idrawObject0, UnitPoint unitPoint0)
        {
            return FindIndex(leadPoint_0 => leadPoint_0.IsMatching(idrawObject0, unitPoint0));
        }

        public LeadPoint FindLeadPoint(IDrawObject idrawObject0)
        {
            ArgumentNullException.ThrowIfNull(idrawObject0);
            _ = _originalDrawingObjects.TryGetValue(idrawObject0.Id, out LeadPoint? value);
            return value;
        }

        public List<LeadPoint> FindAllLeadPoint(IDrawObject idrawObject0)
        {
            ArgumentNullException.ThrowIfNull(idrawObject0);
            return _originalDrawingObjectsEx.TryGetValue(idrawObject0.Id, out List<LeadPoint>? value) ? [.. value] : [];
        }

        public void DeleteAllLeadsOfCamShape(CAMShapeTool camshapeTool0)
        {
            RemoveAll(leadPoint_0 => leadPoint_0.CamShape != null && string.Equals(leadPoint_0.CamShape.UniqueID, camshapeTool0.UniqueID, StringComparison.Ordinal));
        }

        public void DeleteAllLeadsOfRemnantShape(RemnantTool remnantTool0)
        {
            RemoveAll(leadPoint_0 => leadPoint_0.OriginalDrawObject != null && leadPoint_0.OriginalDrawObject == remnantTool0);
        }

        public LeadPoint FindSlicingLeadPoint(CAMShapeTool camshapeTool0)
        {
            List<LeadPoint> list = [.. from leadPoint_0 in this.Skip(1)
                                    where LeadHelper.IsSliceCutLeadPoint(leadPoint_0) && leadPoint_0.CamShape.CommoncutGroupId == camshapeTool0.CommoncutGroupId
                                    select leadPoint_0];
            return list.Count != 1 ? null : list[0];
        }

        public List<LeadPoint> GetLeadPoints(CAMShapeTool? camshapeTool0)
        {
            if (camshapeTool0 == null)
            {
                return null;
            }
            List<LeadPoint> list = [];
            List<LeadPoint> leadPoints = GetLeadPoints(camshapeTool0.CAMShapeParam.ClosedShapeOuterLayer);
            if (leadPoints != null)
            {
                list.AddRange(leadPoints);
            }
            List<CloseShapeTool> closedShapeInnerObjects = camshapeTool0.CAMShapeParam.ClosedShapeInnerObjects;
            foreach (CloseShapeTool item in closedShapeInnerObjects)
            {
                List<LeadPoint> leadPoints2 = GetLeadPoints(item);
                if (leadPoints2 != null)
                {
                    list.AddRange(leadPoints2);
                }
            }
            List<CloseShapeTool> markingShapes = camshapeTool0.CAMShapeParam.MarkingShapes;
            foreach (CloseShapeTool item2 in markingShapes)
            {
                List<LeadPoint> leadPoints3 = GetLeadPoints(item2);
                if (leadPoints3 != null)
                {
                    list.AddRange(leadPoints3);
                }
            }
            List<CloseShapeTool> openShapes = camshapeTool0.CAMShapeParam.OpenShapes;
            foreach (CloseShapeTool item3 in openShapes)
            {
                List<LeadPoint> leadPoints4 = GetLeadPoints(item3);
                if (leadPoints4 != null)
                {
                    list.AddRange(leadPoints4);
                }
            }
            return list;
        }

        public List<LeadPoint> GetLeadPoints(CloseShapeTool? closeShapeTool0)
        {
            if (closeShapeTool0 == null)
            {
                return null;
            }
            List<LeadPoint> list = [];
            LeadPoint leadPoint = FindLeadPoint(closeShapeTool0);
            if (leadPoint != null)
            {
                list.Add(leadPoint);
            }
            if (closeShapeTool0.TopBevelCloseShape != null)
            {
                LeadPoint? leadPoint2 = FindLeadPointByCloseShapeID(closeShapeTool0.TopBevelCloseShape, BevelCuttingType.Top);
                if (leadPoint2 != null)
                {
                    list.Add(leadPoint2);
                }
            }
            if (closeShapeTool0.BottomBevelCloseShape != null)
            {
                LeadPoint? leadPoint3 = FindLeadPointByCloseShapeID(closeShapeTool0.BottomBevelCloseShape, BevelCuttingType.Bottom);
                if (leadPoint3 != null)
                {
                    list.Add(leadPoint3);
                }
            }
            return list;
        }

        public void SetGeometryNull()
        {
            _toolPathGeometryDrawingObjects = null;
        }

        private static void Smethod0(LeadPoint leadPoint_0)
        {
            if (leadPoint_0 is (CloseShapeLeadPoint or MarkingShapeLeadPoint) and not GroupedCommonCutLeadPoint)
            {
                (leadPoint_0.OriginalDrawObject as CloseShapeTool).LeadPoint = leadPoint_0;
                if (leadPoint_0 is OuterCloseShapeLeadPoint && leadPoint_0.CamShape != null)
                {
                    leadPoint_0.CamShape.InvalidateOverlayGeometry();
                }
            }
            if (leadPoint_0 is AutoOrderedCommonCutCloseShapeLeadPoint)
            {
                (leadPoint_0.OriginalDrawObject as CloseShapeTool).LeadPoint = leadPoint_0;
                leadPoint_0.CamShape.InvalidateOverlayGeometry();
            }
            if (leadPoint_0 is BevelCloseShapeLeadPoint or LastCutCloseShapeLeadPoint or MicroJointCloseShapeLeadPoint or CutEdgeNotCutEdgeCloseShapeLeadPoint or OuterCloseShapeLeadPoint)
            {
                if (leadPoint_0 is BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint)
                {
                    LeadHelper.Smethod98(bevelCloseShapeLeadPoint, bevelCloseShapeLeadPoint.OriginalSideCloseShape, CommonEnums.eOperationMode.MicroJoint);
                }
                else if (leadPoint_0 is OuterCloseShapeLeadPoint outerCloseShapeLeadPoint && leadPoint_0.LeadPointType == CommonEnums.LeadPointType.TransitBevelLeadpoint)
                {
                    LeadHelper.Smethod99(outerCloseShapeLeadPoint, leadPoint_0.OriginalDrawObject as CloseShapeTool, CommonEnums.eOperationMode.MicroJoint);
                }
                (leadPoint_0.OriginalDrawObject as CloseShapeTool).LeadPoint = leadPoint_0;
                leadPoint_0.CamShape?.InvalidateOverlayGeometry();
            }
        }

        public LeadPoint GetleadPointFromDictionary(LeadPoint leadPoint0)
        {
            ArgumentNullException.ThrowIfNull(leadPoint0);
            return !ApplicationInfo.ApplicationMode.Equals(CommonEnums.eApplicationMode.PipeCam)
                ? leadPoint0
                : !_originalDrawingObjects.TryGetValue(leadPoint0.OriginalDrawObject.Id, out LeadPoint? value)
                ? leadPoint0
                : value is BevelCloseShapeLeadPoint
                ? value as BevelCloseShapeLeadPoint
                : _originalDrawingObjects[leadPoint0.OriginalDrawObject.Id] is CutEdgeNotCutEdgeCloseShapeLeadPoint
                ? _originalDrawingObjects[leadPoint0.OriginalDrawObject.Id] as CutEdgeNotCutEdgeCloseShapeLeadPoint
                : leadPoint0;
        }

        private static void Smethod1(LeadPoint leadPoint_0)
        {
            if (leadPoint_0 is (CloseShapeLeadPoint or MarkingShapeLeadPoint) and not GroupedCommonCutLeadPoint)
            {
                (leadPoint_0.OriginalDrawObject as CloseShapeTool).LeadPoint = null;
                if (leadPoint_0 is OuterCloseShapeLeadPoint && leadPoint_0.CamShape != null)
                {
                    leadPoint_0.CamShape.InvalidateOverlayGeometry();
                }
            }
            if (leadPoint_0 is AutoOrderedCommonCutCloseShapeLeadPoint)
            {
                (leadPoint_0.OriginalDrawObject as CloseShapeTool).LeadPoint = null;
                leadPoint_0.CamShape.InvalidateOverlayGeometry();
            }
            if (leadPoint_0 is BevelCloseShapeLeadPoint or LastCutCloseShapeLeadPoint or MicroJointCloseShapeLeadPoint or CutEdgeNotCutEdgeCloseShapeLeadPoint or OuterCloseShapeLeadPoint)
            {
                if (leadPoint_0 is BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint)
                {
                    LeadHelper.Smethod98(bevelCloseShapeLeadPoint, bevelCloseShapeLeadPoint.OriginalSideCloseShape, CommonEnums.eOperationMode.Cutting);
                }
                else if (leadPoint_0 is OuterCloseShapeLeadPoint outerCloseShapeLeadPoint)
                {
                    LeadHelper.Smethod99(outerCloseShapeLeadPoint, leadPoint_0.OriginalDrawObject as CloseShapeTool, CommonEnums.eOperationMode.MicroJoint);
                }
                (leadPoint_0.OriginalDrawObject as CloseShapeTool).LeadPoint = null;
                leadPoint_0.CamShape.InvalidateOverlayGeometry();
            }
        }

        public void GenerateToolPathAsPerSequence()
        {
            if (!ParentCamCanvas.GetCamShapes().Any())
            {
                return;
            }
            IEnumerable<CAMShapeTool> camShapes = ParentCamCanvas.GetCamShapes();
            foreach (CAMShapeTool item in camShapes)
            {
                if (item.NeedToPreviewBevel)
                {
                    BevelOffset.CurrentCanvas ??= ParentCamCanvas;
                    _ = BevelOffset.ApplyBevelOffset(item, bool3: true, bool4: true);
                }
            }
            List<LeadPoint>? list = LeadHelper.GenerateToolPathInParentToChildOrder(ParentCamCanvas.GetCamShapes(), ParentCamCanvas);
            if (list != null)
            {
                LeadHelper.Smethod42(this, list, ParentCamCanvas.ConfigurationSettings);
            }
            ParentCamCanvas.MarkToolPathCurrent();
        }

        private bool Method0(BevelCuttingType bevelCuttingType_0)
        {
            return ParentCamCanvas != null && bevelCuttingType_0 switch
            {
                BevelCuttingType.Side => ParentCamCanvas.ConfigurationSettings.ShowBevelSideObjects,
                BevelCuttingType.Top => ParentCamCanvas.ConfigurationSettings.ShowBevelTopObjects,
                BevelCuttingType.Bottom => ParentCamCanvas.ConfigurationSettings.ShowBevelBottomObjects,
                _ => false,
            };
        }

        [OnDeserialized]
        private void method_1(StreamingContext streamingContext_0)
        {
            _originalDrawingObjects ??= [];
            _originalDrawingObjectsEx ??= [];
        }

        private int Method2(LeadPoint leadPoint_0)
        {
            if (leadPoint_0 != null && leadPoint_0.OriginalDrawObject != null)
            {
                string id = leadPoint_0.OriginalDrawObject.Id;
                if (_originalDrawingObjectsEx.TryGetValue(id, out List<LeadPoint>? list))
                {
                    for (int i = 0; i < list.Count; i++)
                    {
                        LeadPoint leadPoint = list[i];
                        if (leadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint)
                        {
                            CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint = cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints[0];
                            CutEdgeNotCutEdgeCloseShapeLeadPoint? cutEdgeNotCutEdgeCloseShapeLeadPoint2 = leadPoint_0 as CutEdgeNotCutEdgeCloseShapeLeadPoint;
                            CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint2 = cutEdgeNotCutEdgeCloseShapeLeadPoint2.CutEdgeNotCutEdgeLeadPoints[0];
                            IDrawObject drawObject = cutEdgeNotCutEdgeLeadPoint.DrawObjects.First();
                            IDrawObject drawObject2 = cutEdgeNotCutEdgeLeadPoint2.DrawObjects.First();
                            IDrawObject drawObject3 = cutEdgeNotCutEdgeLeadPoint.DrawObjects.Last();
                            IDrawObject drawObject4 = cutEdgeNotCutEdgeLeadPoint2.DrawObjects.Last();
                            if (drawObject.Id == drawObject2.Id || drawObject3.Id == drawObject4.Id)
                            {
                                return i;
                            }
                        }
                        else if (leadPoint.LiPointOnShape.EqualsInPrecision4(leadPoint_0.LiPointOnShape))
                        {
                            return i;
                        }
                    }
                }
            }
            return -1;
        }

        private void Method3(LeadPoint leadPoint_0, LeadPoint? leadPoint_1 = null)
        {
            string id = leadPoint_0.OriginalDrawObject.Id;
            if (_originalDrawingObjectsEx.ContainsKey(id))
            {
                int num = -1;
                if (leadPoint_1 == null)
                {
                    num = Method2(leadPoint_0);
                }
                else if (leadPoint_1 is not MarkingShapeLeadPoint)
                {
                    num = Method2(leadPoint_0);
                }
                if (num > -1)
                {
                    _originalDrawingObjectsEx[id][num] = leadPoint_0;
                }
                else
                {
                    _originalDrawingObjectsEx[id].Add(leadPoint_0);
                }
            }
            else
            {
                _originalDrawingObjectsEx[id] = [leadPoint_0];
            }
        }

        private void Method4(LeadPoint leadPoint_0, LeadPoint? leadPoint_1 = null)
        {
            string id = leadPoint_0.OriginalDrawObject.Id;
            if (_originalDrawingObjectsEx.ContainsKey(id))
            {
                int num = (leadPoint_1 != null) ? Method2(leadPoint_0) : Method2(leadPoint_0);
                if (num > -1)
                {
                    if (ApplicationInfo.ApplicationMode.Equals(CommonEnums.eApplicationMode.PipeCam))
                    {
                        if (_originalDrawingObjectsEx[id][num] is BevelCloseShapeLeadPoint)
                        {
                            BevelCloseShapeLeadPoint? bevelCloseShapeLeadPoint = _originalDrawingObjectsEx[id][num].Clone() as BevelCloseShapeLeadPoint;
                            BevelCloseShapeLeadPoint? bevelCloseShapeLeadPoint2 = leadPoint_0 as BevelCloseShapeLeadPoint;
                            bevelCloseShapeLeadPoint.BevelLeadPoints.AddRange(bevelCloseShapeLeadPoint2.BevelLeadPoints);
                            _originalDrawingObjectsEx[id][num] = bevelCloseShapeLeadPoint;
                        }
                        else if (_originalDrawingObjectsEx[id][num] is CutEdgeNotCutEdgeCloseShapeLeadPoint)
                        {
                            CutEdgeNotCutEdgeCloseShapeLeadPoint? cutEdgeNotCutEdgeCloseShapeLeadPoint = _originalDrawingObjectsEx[id][num].Clone() as CutEdgeNotCutEdgeCloseShapeLeadPoint;
                            CutEdgeNotCutEdgeCloseShapeLeadPoint? cutEdgeNotCutEdgeCloseShapeLeadPoint2 = leadPoint_0 as CutEdgeNotCutEdgeCloseShapeLeadPoint;
                            cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints.AddRange(cutEdgeNotCutEdgeCloseShapeLeadPoint2.CutEdgeNotCutEdgeLeadPoints);
                            _originalDrawingObjectsEx[id][num] = cutEdgeNotCutEdgeCloseShapeLeadPoint;
                        }
                        else
                        {
                            _originalDrawingObjectsEx[id][num] = leadPoint_0;
                        }
                    }
                    else
                    {
                        _originalDrawingObjectsEx[id][num] = leadPoint_0;
                    }
                }
                else
                {
                    _originalDrawingObjectsEx[id].Add(leadPoint_0);
                }
            }
            else
            {
                _originalDrawingObjectsEx[id] = [leadPoint_0];
            }
        }

        private void Method5(LeadPoint leadPoint_0)
        {
            string id = leadPoint_0.OriginalDrawObject.Id;
            if (!_originalDrawingObjectsEx.TryGetValue(id, out List<LeadPoint>? value))
            {
                return;
            }
            int num = Method2(leadPoint_0);
            if (num > -1)
            {
                value.RemoveAt(num);
                if (_originalDrawingObjectsEx[id].Count == 0)
                {
                    _ = _originalDrawingObjectsEx.Remove(id);
                }
            }
        }

        internal void Method_6(CommonEnums.CuttingPathStragtegyMode cuttingPathStragtegyMode_0)
        {
            if (!ParentCamCanvas.GetCamShapes().Any())
            {
                return;
            }
            IEnumerable<CAMShapeTool> camShapes = ParentCamCanvas.GetCamShapes();
            foreach (CAMShapeTool item in camShapes)
            {
                if (item.NeedToPreviewBevel)
                {
                    BevelOffset.CurrentCanvas ??= ParentCamCanvas;
                    _ = BevelOffset.ApplyBevelOffset(item, bool3: true, bool4: true);
                }
            }
            List<LeadPoint>? list = LeadHelper.GenerateToolPathAsPerCuttingPathStrategy(ParentCamCanvas.GetCamShapes(), ParentCamCanvas, cuttingPathStragtegyMode_0);
            if (list != null)
            {
                LeadHelper.Smethod42(this, list, ParentCamCanvas.ConfigurationSettings);
            }
            ParentCamCanvas.MarkToolPathCurrent();
        }

        private void Method7(LeadPoint leadPoint_0)
        {
            if (leadPoint_0 is RemnantLeadPoint && ParentCamCanvas != null)
            {
                ParentCamCanvas.DataModel.ActiveLayer.IsDirty = true;
            }
        }

    }
}
