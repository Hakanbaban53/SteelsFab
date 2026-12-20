using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.Serialization;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.UndoRedo;
using SteelsCAM.CadCam.Canvases;
using SteelsCAM.DrawingGeometry;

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

        private ToolPathGeometryDrawingObjects _toolPathGeometryDrawingObjects;

        public CamCanvas ParentCamCanvas
        {
            get
            {
                return _parentCamCanvas;
            }
            set
            {
                _parentCamCanvas = value;
            }
        }

        private UndoRedoBuffer UndoRedoBuffer => ParentCamCanvas.DataModel.UndoRedoBuffer;

        public ToolPath()
        {
            _originalDrawingObjects = new Dictionary<string, LeadPoint>();
            _originalDrawingObjectsEx = new Dictionary<string, List<LeadPoint>>();
        }

        public ToolPath(CamCanvas wpfcamCanvas_0)
        {
            ParentCamCanvas = wpfcamCanvas_0;
            _originalDrawingObjects = new Dictionary<string, LeadPoint>();
            _originalDrawingObjectsEx = new Dictionary<string, List<LeadPoint>>();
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
                smethod_1(leadPoint);
                method_7(leadPoint);
                base.SetItem(index, item);
                if (item.OriginalDrawObject != null)
                {
                    _originalDrawingObjects[item.OriginalDrawObject.Id] = item;
                    method_3(item, leadPoint);
                }
                smethod_0(item);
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
                    smethod_1(current);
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
                smethod_1(leadPoint);
                if (leadPoint.OriginalDrawObject != null)
                {
                    _originalDrawingObjects.Remove(leadPoint.OriginalDrawObject.Id);
                    method_5(leadPoint);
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
            if (index == 0 && !(item is OriginLeadPoint))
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
                if (item is CutEdgeNotCutEdgeCloseShapeLeadPoint)
                {
                    if (item.OriginalDrawObject != null && _originalDrawingObjectsEx.ContainsKey(item.OriginalDrawObject.Id))
                    {
                        List<LeadPoint> list = _originalDrawingObjectsEx[item.OriginalDrawObject.Id];
                        double halfLineWidth = 0.1;
                        CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint = item as CutEdgeNotCutEdgeCloseShapeLeadPoint;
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
                    if (!(item is LastCutCloseShapeLeadPoint))
                    {
                        LeadPoint leadPoint = _originalDrawingObjects[item.OriginalDrawObject.Id];
                        if (leadPoint != null && leadPoint is LastCutCloseShapeLeadPoint)
                        {
                            LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint = leadPoint as LastCutCloseShapeLeadPoint;
                            CloseShapeTool closeShapeTool = item.OriginalDrawObject as CloseShapeTool;
                            foreach (LastCutEdgeLeadPoint lastCutEdgeLeadPoint in lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints)
                            {
                                CloseShapeTool closeShapeTool2 = lastCutEdgeLeadPoint.OriginalDrawObject as CloseShapeTool;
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
                BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint = item as BevelCloseShapeLeadPoint;
                LeadPoint leadPoint2 = FindLeadPointByCloseShapeID(bevelCloseShapeLeadPoint.OriginalSideCloseShape.Id, BevelCuttingType.Side);
                if (leadPoint2 != null && leadPoint2 is LastCutCloseShapeLeadPoint)
                {
                    LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint2 = leadPoint2 as LastCutCloseShapeLeadPoint;
                    CloseShapeTool closeShapeTool3 = item.OriginalDrawObject as CloseShapeTool;
                    bool flag2 = LeadPoint.smethod_3(lastCutCloseShapeLeadPoint2.OriginalSideCloseShape);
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
                    }
                }
                else if (bevelCloseShapeLeadPoint != null && ApplicationInfo.ApplicationMode.Equals(CommonEnums.eApplicationMode.PipeCam))
                {
                    if (item.OriginalDrawObject != null && _originalDrawingObjectsEx.ContainsKey(item.OriginalDrawObject.Id))
                    {
                        List<LeadPoint> list2 = _originalDrawingObjectsEx[item.OriginalDrawObject.Id];
                        double halfLineWidth2 = 0.1;
                        for (int j = 0; j < bevelCloseShapeLeadPoint.BevelLeadPoints.Count; j++)
                        {
                            BevelLeadPoint bevelLeadPoint = bevelCloseShapeLeadPoint.BevelLeadPoints[j];
                            foreach (LeadPoint item3 in list2)
                            {
                                BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint2 = item3 as BevelCloseShapeLeadPoint;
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
                            BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint3 = _originalDrawingObjects[item.OriginalDrawObject.Id].Clone() as BevelCloseShapeLeadPoint;
                            BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint4 = item as BevelCloseShapeLeadPoint;
                            bevelCloseShapeLeadPoint3.BevelLeadPoints.AddRange(bevelCloseShapeLeadPoint4.BevelLeadPoints);
                            _originalDrawingObjects[item.OriginalDrawObject.Id] = bevelCloseShapeLeadPoint3;
                        }
                        else if (_originalDrawingObjects[item.OriginalDrawObject.Id] is CutEdgeNotCutEdgeCloseShapeLeadPoint)
                        {
                            CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint2 = _originalDrawingObjects[item.OriginalDrawObject.Id].Clone() as CutEdgeNotCutEdgeCloseShapeLeadPoint;
                            CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint3 = item as CutEdgeNotCutEdgeCloseShapeLeadPoint;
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
                    method_4(item);
                }
                else
                {
                    LeadPoint leadPoint_ = null;
                    if (_originalDrawingObjects.ContainsKey(item.OriginalDrawObject.Id))
                    {
                        leadPoint_ = _originalDrawingObjects[item.OriginalDrawObject.Id];
                    }
                    _originalDrawingObjects[item.OriginalDrawObject.Id] = item;
                    method_3(item, leadPoint_);
                }
            }
            smethod_0(item);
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

        public int FindIndex(Func<LeadPoint, bool> func_0)
        {
            if (this == null)
            {
                throw new ArgumentNullException("items");
            }
            if (func_0 == null)
            {
                throw new ArgumentNullException("predicate");
            }
            int num = 0;
            using (IEnumerator<LeadPoint> enumerator = GetEnumerator())
            {
                while (enumerator.MoveNext())
                {
                    LeadPoint current = enumerator.Current;
                    if (!func_0(current))
                    {
                        num++;
                        continue;
                    }
                    return num;
                }
            }
            return -1;
        }

        public List<LeadPoint> FindAll(Func<LeadPoint, bool> func_0)
        {
            if (this == null)
            {
                throw new ArgumentNullException("items");
            }
            if (func_0 == null)
            {
                throw new ArgumentNullException("predicate");
            }
            List<LeadPoint> list = new();
            using IEnumerator<LeadPoint> enumerator = GetEnumerator();
            while (enumerator.MoveNext())
            {
                LeadPoint current = enumerator.Current;
                if (func_0(current))
                {
                    list.Add(current);
                }
            }
            return list;
        }

        public void RemoveAll(Predicate<LeadPoint> predicate_0)
        {
            for (int i = 0; i < Count; i++)
            {
                LeadPoint leadPoint = base[i];
                if (predicate_0(leadPoint))
                {
                    Remove(leadPoint);
                    i--;
                }
            }
            UpdateToolPathDrawing();
        }

        public void AddRange(IEnumerable<LeadPoint> ienumerable_0)
        {
            foreach (LeadPoint item in ienumerable_0)
            {
                Add(item);
            }
            UpdateToolPathDrawing();
        }

        public void MoveLeadPoint(CAMShapeTool camshapeTool_0, UnitPoint unitPoint_0)
        {
            FindAllLeadPoint(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer).ForEach((LeadPoint leadPoint_0) =>
            {
                LeadHelper.MoveLeadPoint(leadPoint_0, unitPoint_0);
            });
            if (camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.TopBevelCloseShape != null)
            {
                int num = FindIndex((LeadPoint leadPoint_0) => leadPoint_0.OriginalDrawObject != null && leadPoint_0.OriginalDrawObject.Id == camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.TopBevelCloseShape.Id);
                if (num != -1)
                {
                    LeadHelper.MoveLeadPoint(base[num], unitPoint_0);
                }
            }
            if (camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape != null)
            {
                int num2 = FindIndex((LeadPoint leadPoint_0) => leadPoint_0.OriginalDrawObject != null && leadPoint_0.OriginalDrawObject.Id == camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape.Id);
                if (num2 != -1)
                {
                    LeadHelper.MoveLeadPoint(base[num2], unitPoint_0);
                }
            }
            foreach (CloseShapeTool closeShapeTool_0 in camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects)
            {
                FindAllLeadPoint(closeShapeTool_0).ForEach((LeadPoint leadPoint_0) =>
                {
                    LeadHelper.MoveLeadPoint(leadPoint_0, unitPoint_0);
                });
                if (closeShapeTool_0.TopBevelCloseShape != null)
                {
                    int num3 = FindIndex((LeadPoint leadPoint_0) => leadPoint_0.OriginalDrawObject != null && leadPoint_0.OriginalDrawObject.Id == closeShapeTool_0.TopBevelCloseShape.Id);
                    if (num3 != -1)
                    {
                        LeadHelper.MoveLeadPoint(base[num3], unitPoint_0);
                    }
                }
                if (closeShapeTool_0.BottomBevelCloseShape != null)
                {
                    int num4 = FindIndex((LeadPoint leadPoint_0) => leadPoint_0.OriginalDrawObject != null && leadPoint_0.OriginalDrawObject.Id == closeShapeTool_0.BottomBevelCloseShape.Id);
                    if (num4 != -1)
                    {
                        LeadHelper.MoveLeadPoint(base[num4], unitPoint_0);
                    }
                }
            }
            foreach (CloseShapeTool markingShape in camshapeTool_0.CAMShapeParam.MarkingShapes)
            {
                LeadHelper.MoveLeadPoint(FindLeadPoint(markingShape), unitPoint_0);
            }
            foreach (CloseShapeTool openShape in camshapeTool_0.CAMShapeParam.OpenShapes)
            {
                LeadHelper.MoveLeadPoint(FindLeadPoint(openShape), unitPoint_0);
            }
            foreach (IDrawObject commonCutObject in camshapeTool_0.CAMShapeParam.CommonCutObjects)
            {
                LeadHelper.MoveLeadPoint(FindLeadPoint(commonCutObject), unitPoint_0);
            }
            camshapeTool_0.UpdateMeasurementsAndLocation();
            UpdateToolPathDrawing();
        }

        public bool RotateLeadPoint(CAMShapeTool camshapeTool_0, double double_0, UnitPoint unitPoint_0, CamCanvas wpfcamCanvas_0 = null)
        {
            bool result = true;
            int num = FindIndex((LeadPoint leadPoint_0) => leadPoint_0.IsMatching(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer));
            bool bool_ = false;
            if (num != -1 && !(base[num] is MicroJointCloseShapeLeadPoint))
            {
                UnitPoint liloPointOnShape = base[num].LiloPointOnShape;
                liloPointOnShape = PointHelper.GetRotatedPoint(liloPointOnShape, unitPoint_0, double_0);
                result = LeadHelper.MoveLeadPointManually(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, camshapeTool_0, liloPointOnShape, wpfcamCanvas_0, bool_2: false, ref bool_);
            }
            if (camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.TopBevelCloseShape != null)
            {
                int num2 = FindIndex((LeadPoint leadPoint_0) => leadPoint_0.OriginalDrawObject != null && leadPoint_0.OriginalDrawObject.Id == camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.TopBevelCloseShape.Id);
                if (num2 != -1)
                {
                    result = LeadHelper.RotateLeadPoint(base[num2], double_0, unitPoint_0);
                }
            }
            if (camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape != null)
            {
                int num3 = FindIndex((LeadPoint leadPoint_0) => leadPoint_0.OriginalDrawObject != null && leadPoint_0.OriginalDrawObject.Id == camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape.Id);
                if (num3 != -1)
                {
                    result = LeadHelper.RotateLeadPoint(base[num3], double_0, unitPoint_0);
                }
            }
            using (List<CloseShapeTool>.Enumerator enumerator = camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects.GetEnumerator())
            {
                while (enumerator.MoveNext())
                {
                    Func<LeadPoint, bool> func = null;
                    CloseShapeTool closeShapeTool_0 = enumerator.Current;
                    func = (LeadPoint leadPoint_0) => leadPoint_0.IsMatching(closeShapeTool_0);
                    num = FindIndex(func);
                    if (num != -1)
                    {
                        UnitPoint liloPointOnShape2 = base[num].LiloPointOnShape;
                        liloPointOnShape2 = PointHelper.GetRotatedPoint(liloPointOnShape2, unitPoint_0, double_0);
                        if (!(base[num] is MicroJointCloseShapeLeadPoint))
                        {
                            result = LeadHelper.MoveLeadPointManually(closeShapeTool_0, camshapeTool_0, liloPointOnShape2, wpfcamCanvas_0, bool_2: true, ref bool_);
                        }
                    }
                    if (closeShapeTool_0.TopBevelCloseShape != null)
                    {
                        int num4 = FindIndex((LeadPoint leadPoint_0) => leadPoint_0.OriginalDrawObject != null && leadPoint_0.OriginalDrawObject.Id == closeShapeTool_0.TopBevelCloseShape.Id);
                        if (num4 != -1)
                        {
                            result = LeadHelper.RotateLeadPoint(base[num4], double_0, unitPoint_0);
                        }
                    }
                    if (closeShapeTool_0.BottomBevelCloseShape != null)
                    {
                        int num5 = FindIndex((LeadPoint leadPoint_0) => leadPoint_0.OriginalDrawObject != null && leadPoint_0.OriginalDrawObject.Id == closeShapeTool_0.BottomBevelCloseShape.Id);
                        if (num5 != -1)
                        {
                            result = LeadHelper.RotateLeadPoint(base[num5], double_0, unitPoint_0);
                        }
                    }
                }
            }
            foreach (CloseShapeTool markingShape in camshapeTool_0.CAMShapeParam.MarkingShapes)
            {
                LeadPoint leadPoint = FindLeadPoint(markingShape);
                if (leadPoint != null)
                {
                    result = LeadHelper.RotateLeadPoint(leadPoint, double_0, unitPoint_0);
                }
            }
            foreach (CloseShapeTool openShape in camshapeTool_0.CAMShapeParam.OpenShapes)
            {
                LeadPoint leadPoint2 = FindLeadPoint(openShape);
                if (leadPoint2 != null)
                {
                    result = LeadHelper.RotateLeadPoint(leadPoint2, double_0, unitPoint_0);
                }
            }
            foreach (IDrawObject commonCutObject in camshapeTool_0.CAMShapeParam.CommonCutObjects)
            {
                LeadPoint leadPoint3 = FindLeadPoint(commonCutObject);
                if (leadPoint3 != null)
                {
                    result = LeadHelper.RotateLeadPoint(leadPoint3, double_0, unitPoint_0);
                }
            }
            UpdateToolPathDrawing();
            return result;
        }

        public bool RotateLeadPoints(CamCanvas wpfcamCanvas_0, CAMShapeTool camshapeTool_0, double double_0, UnitPoint unitPoint_0, bool bool_0, bool bool_1 = true)
        {
            if (!bool_1)
            {
                return RotateLeadPoints(wpfcamCanvas_0, camshapeTool_0, double_0, unitPoint_0, bool_0);
            }
            Tuple<bool, Dictionary<int, LeadPoint>> rotatedLeadPoints = RotationHelper.GetRotatedLeadPoints(camshapeTool_0, wpfcamCanvas_0.GetCamShapes().ToList(), this, wpfcamCanvas_0.ConfigurationSettings, double_0, unitPoint_0);
            if (rotatedLeadPoints.Item1)
            {
                if (!rotatedLeadPoints.Item2.IsNullOrEmpty())
                {
                    LeadHelper.smethod_92(wpfcamCanvas_0, this, rotatedLeadPoints.Item2, bool_0);
                    UpdateToolPathDrawing();
                }
                return true;
            }
            return false;
        }

        public bool RotateLeadPoints(CamCanvas wpfcamCanvas_0, CAMShapeTool camshapeTool_0, double double_0, UnitPoint unitPoint_0, bool bool_0)
        {
            if (Count < 2)
            {
                return true;
            }
            Configuration.GetConfiguration();
            Dictionary<int, LeadPoint> dictionary = new();
            int num = -1;
            foreach (LeadPoint item in FindAllLeadPoint(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer))
            {
                num = IndexOf(item);
                if (num != -1)
                {
                    LeadPoint leadPoint = LeadHelper.smethod_94(item);
                    if (!LeadHelper.RotateLeadPoint(leadPoint, double_0, unitPoint_0))
                    {
                        return false;
                    }
                    dictionary.Add(num, leadPoint);
                }
            }
            if (camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.TopBevelCloseShape != null)
            {
                int num2 = FindIndex((LeadPoint leadPoint_0) => leadPoint_0.OriginalDrawObject != null && leadPoint_0.OriginalDrawObject.Id == camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.TopBevelCloseShape.Id);
                if (num2 != -1)
                {
                    LeadPoint leadPoint2 = LeadHelper.smethod_94(base[num2]);
                    if (!LeadHelper.RotateLeadPoint(leadPoint2, double_0, unitPoint_0))
                    {
                        return false;
                    }
                    dictionary.Add(num2, leadPoint2);
                }
            }
            if (camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape != null)
            {
                int num3 = FindIndex((LeadPoint leadPoint_0) => leadPoint_0.OriginalDrawObject != null && leadPoint_0.OriginalDrawObject.Id == camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape.Id);
                if (num3 != -1)
                {
                    LeadPoint leadPoint3 = LeadHelper.smethod_94(base[num3]);
                    if (!LeadHelper.RotateLeadPoint(leadPoint3, double_0, unitPoint_0))
                    {
                        return false;
                    }
                    dictionary.Add(num3, leadPoint3);
                }
            }
            foreach (CloseShapeTool closeShapeTool_0 in camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects)
            {
                foreach (LeadPoint item2 in FindAllLeadPoint(closeShapeTool_0))
                {
                    num = IndexOf(item2);
                    if (num != -1)
                    {
                        LeadPoint leadPoint4 = LeadHelper.smethod_94(item2);
                        if (!LeadHelper.RotateLeadPoint(leadPoint4, double_0, unitPoint_0))
                        {
                            return false;
                        }
                        dictionary.Add(num, leadPoint4);
                    }
                }
                if (closeShapeTool_0.TopBevelCloseShape != null)
                {
                    int num4 = FindIndex((LeadPoint leadPoint_0) => leadPoint_0.OriginalDrawObject != null && leadPoint_0.OriginalDrawObject.Id == closeShapeTool_0.TopBevelCloseShape.Id);
                    if (num4 != -1)
                    {
                        LeadPoint leadPoint5 = LeadHelper.smethod_94(base[num4]);
                        if (!LeadHelper.RotateLeadPoint(leadPoint5, double_0, unitPoint_0))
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
                int num5 = FindIndex((LeadPoint leadPoint_0) => leadPoint_0.OriginalDrawObject != null && leadPoint_0.OriginalDrawObject.Id == closeShapeTool_0.BottomBevelCloseShape.Id);
                if (num5 != -1)
                {
                    LeadPoint leadPoint6 = LeadHelper.smethod_94(base[num5]);
                    if (!LeadHelper.RotateLeadPoint(leadPoint6, double_0, unitPoint_0))
                    {
                        return false;
                    }
                    dictionary.Add(num5, leadPoint6);
                }
            }
            foreach (CloseShapeTool markingShape in camshapeTool_0.CAMShapeParam.MarkingShapes)
            {
                LeadPoint leadPoint7 = FindLeadPoint(markingShape);
                if (leadPoint7 != null)
                {
                    LeadPoint leadPoint8 = LeadHelper.smethod_94(leadPoint7);
                    if (!LeadHelper.RotateLeadPoint(leadPoint8, double_0, unitPoint_0))
                    {
                        return false;
                    }
                    num = IndexOf(leadPoint7);
                    dictionary.Add(num, leadPoint8);
                }
            }
            foreach (CloseShapeTool openShape in camshapeTool_0.CAMShapeParam.OpenShapes)
            {
                LeadPoint leadPoint9 = FindLeadPoint(openShape);
                if (leadPoint9 != null)
                {
                    LeadPoint leadPoint10 = LeadHelper.smethod_94(leadPoint9);
                    if (!LeadHelper.RotateLeadPoint(leadPoint10, double_0, unitPoint_0))
                    {
                        return false;
                    }
                    num = IndexOf(leadPoint9);
                    dictionary.Add(num, leadPoint10);
                }
            }
            foreach (IDrawObject commonCutObject in camshapeTool_0.CAMShapeParam.CommonCutObjects)
            {
                LeadPoint leadPoint11 = FindLeadPoint(commonCutObject);
                if (leadPoint11 != null)
                {
                    LeadPoint leadPoint12 = LeadHelper.smethod_94(leadPoint11);
                    if (!LeadHelper.RotateLeadPoint(leadPoint12, double_0, unitPoint_0))
                    {
                        return false;
                    }
                    num = IndexOf(leadPoint11);
                    dictionary.Add(num, leadPoint12);
                }
            }
            if (dictionary != null && dictionary.Count != 0)
            {
                LeadHelper.smethod_92(wpfcamCanvas_0, this, dictionary, bool_0);
                UpdateToolPathDrawing();
                return true;
            }
            return true;
        }

        public bool MirrorLeadPoints(CAMShapeTool camshapeTool_0, CommonEnums.eFlipType eFlipType_0, CamCanvas wpfcamCanvas_0 = null, double double_0 = -1.0, bool bool_0 = true)
        {
            new Dictionary<int, LeadPoint>();
            RectangleF boundingRectWOThreshold = camshapeTool_0.GetBoundingRectWOThreshold();
            PointF location = boundingRectWOThreshold.Location;
            if (double_0 == -1.0)
            {
                double_0 = (eFlipType_0 == CommonEnums.eFlipType.XFlip) ? LineHelper.LineMidpoint(new UnitPoint(location), new UnitPoint(location.X + boundingRectWOThreshold.Width, location.Y)).X : LineHelper.LineMidpoint(new UnitPoint(location), new UnitPoint(location.X, location.Y + boundingRectWOThreshold.Height)).Y;
            }
            Tuple<bool, Dictionary<int, LeadPoint>> mirroredLeadPoints = MirrorHelper.GetMirroredLeadPoints(eFlipType_0, camshapeTool_0, wpfcamCanvas_0.GetCamShapes().ToList(), wpfcamCanvas_0, double_0, bool_0);
            if (mirroredLeadPoints.Item1)
            {
                if (!mirroredLeadPoints.Item2.IsNullOrEmpty())
                {
                    LeadHelper.smethod_92(wpfcamCanvas_0, this, mirroredLeadPoints.Item2, bool_2: true);
                    UpdateToolPathDrawing();
                }
                return true;
            }
            return false;
        }

        public bool DeleteLeadPoint(string string_0)
        {
            int num = FindLeadInOutPointByCloseShapeID(string_0);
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
            if (Count > 1)
            {
                _toolPathGeometryDrawingObjects = ShapeHelper.GetToolPathGeometryDrawingObjects(this.ToList(), method_0(BevelCuttingType.Side), method_0(BevelCuttingType.Top), method_0(BevelCuttingType.Bottom));
            }
            else
            {
                _toolPathGeometryDrawingObjects = null;
            }
            return _toolPathGeometryDrawingObjects;
        }

        public int FindLeadInOutPointByCloseShapeID(string string_0)
        {
            return FindIndex((LeadPoint leadPoint_0) => leadPoint_0.OriginalDrawObject != null && leadPoint_0.OriginalDrawObject.Id == string_0);
        }

        public LeadPoint FindLeadPointByCloseShapeID(string string_0)
        {
            LeadPoint value;
            _originalDrawingObjects.TryGetValue(string_0, out value);
            return value;
        }

        public int FindLeadPointIndexByCloseShapeID(string string_0, BevelCuttingType bevelCuttingType_0)
        {
            return FindIndex((LeadPoint leadPoint_0) => leadPoint_0.OriginalDrawObject != null && leadPoint_0.OriginalDrawObject.Id == string_0 && leadPoint_0.Type == bevelCuttingType_0);
        }

        public LeadPoint FindLeadPointByCloseShapeID(CloseShapeTool closeShapeTool_0, BevelCuttingType bevelCuttingType_0)
        {
            if (closeShapeTool_0 == null)
            {
                return null;
            }
            return FindLeadPointByCloseShapeID(closeShapeTool_0.Id, bevelCuttingType_0);
        }

        public LeadPoint FindLeadPointByCloseShapeID(string string_0, BevelCuttingType bevelCuttingType_0)
        {
            LeadPoint value;
            if (_originalDrawingObjects.TryGetValue(string_0, out value) && value.Type == bevelCuttingType_0)
            {
                return value;
            }
            return null;
        }

        public int FindLeadPointIndex(IDrawObject idrawObject_0)
        {
            return FindIndex((LeadPoint leadPoint_0) => leadPoint_0.IsMatching(idrawObject_0));
        }

        public int FindLeadPointIndex(IDrawObject idrawObject_0, UnitPoint unitPoint_0)
        {
            return FindIndex((LeadPoint leadPoint_0) => leadPoint_0.IsMatching(idrawObject_0, unitPoint_0));
        }

        public LeadPoint FindLeadPoint(IDrawObject idrawObject_0)
        {
            LeadPoint value;
            _originalDrawingObjects.TryGetValue(idrawObject_0.Id, out value);
            return value;
        }

        public List<LeadPoint> FindAllLeadPoint(IDrawObject idrawObject_0)
        {
            List<LeadPoint> value;
            if (_originalDrawingObjectsEx.TryGetValue(idrawObject_0.Id, out value))
            {
                return value.ToList();
            }
            return new List<LeadPoint>();
        }

        public void DeleteAllLeadsOfCamShape(CAMShapeTool camshapeTool_0)
        {
            RemoveAll((LeadPoint leadPoint_0) => leadPoint_0.CamShape != null && string.Equals(leadPoint_0.CamShape.UniqueID, camshapeTool_0.UniqueID, StringComparison.InvariantCulture));
        }

        public void DeleteAllLeadsOfRemnantShape(RemnantTool remnantTool_0)
        {
            RemoveAll((LeadPoint leadPoint_0) => leadPoint_0.OriginalDrawObject != null && leadPoint_0.OriginalDrawObject == remnantTool_0);
        }

        public LeadPoint FindSlicingLeadPoint(CAMShapeTool camshapeTool_0)
        {
            List<LeadPoint> list = (from leadPoint_0 in this.Skip(1)
                                    where LeadHelper.IsSliceCutLeadPoint(leadPoint_0) && leadPoint_0.CamShape.CommoncutGroupId == camshapeTool_0.CommoncutGroupId
                                    select leadPoint_0).ToList();
            if (list.Count != 1)
            {
                return null;
            }
            return list[0];
        }

        public List<LeadPoint> GetLeadPoints(CAMShapeTool camshapeTool_0)
        {
            if (camshapeTool_0 == null)
            {
                return null;
            }
            List<LeadPoint> list = new();
            List<LeadPoint> leadPoints = GetLeadPoints(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer);
            if (leadPoints != null)
            {
                list.AddRange(leadPoints);
            }
            List<CloseShapeTool> closedShapeInnerObjects = camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects;
            foreach (CloseShapeTool item in closedShapeInnerObjects)
            {
                List<LeadPoint> leadPoints2 = GetLeadPoints(item);
                if (leadPoints2 != null)
                {
                    list.AddRange(leadPoints2);
                }
            }
            List<CloseShapeTool> markingShapes = camshapeTool_0.CAMShapeParam.MarkingShapes;
            foreach (CloseShapeTool item2 in markingShapes)
            {
                List<LeadPoint> leadPoints3 = GetLeadPoints(item2);
                if (leadPoints3 != null)
                {
                    list.AddRange(leadPoints3);
                }
            }
            List<CloseShapeTool> openShapes = camshapeTool_0.CAMShapeParam.OpenShapes;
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

        public List<LeadPoint> GetLeadPoints(CloseShapeTool closeShapeTool_0)
        {
            if (closeShapeTool_0 == null)
            {
                return null;
            }
            List<LeadPoint> list = new();
            LeadPoint leadPoint = FindLeadPoint(closeShapeTool_0);
            if (leadPoint != null)
            {
                list.Add(leadPoint);
            }
            if (closeShapeTool_0.TopBevelCloseShape != null)
            {
                LeadPoint leadPoint2 = FindLeadPointByCloseShapeID(closeShapeTool_0.TopBevelCloseShape, BevelCuttingType.Top);
                if (leadPoint2 != null)
                {
                    list.Add(leadPoint2);
                }
            }
            if (closeShapeTool_0.BottomBevelCloseShape != null)
            {
                LeadPoint leadPoint3 = FindLeadPointByCloseShapeID(closeShapeTool_0.BottomBevelCloseShape, BevelCuttingType.Bottom);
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

        private static void smethod_0(LeadPoint leadPoint_0)
        {
            if ((leadPoint_0 is CloseShapeLeadPoint || leadPoint_0 is MarkingShapeLeadPoint) && !(leadPoint_0 is GroupedCommonCutLeadPoint))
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
            if (leadPoint_0 is BevelCloseShapeLeadPoint || leadPoint_0 is LastCutCloseShapeLeadPoint || leadPoint_0 is MicroJointCloseShapeLeadPoint || leadPoint_0 is CutEdgeNotCutEdgeCloseShapeLeadPoint || leadPoint_0 is OuterCloseShapeLeadPoint)
            {
                if (leadPoint_0 is BevelCloseShapeLeadPoint)
                {
                    BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint = leadPoint_0 as BevelCloseShapeLeadPoint;
                    LeadHelper.smethod_98(bevelCloseShapeLeadPoint, bevelCloseShapeLeadPoint.OriginalSideCloseShape, CommonEnums.eOperationMode.MicroJoint);
                }
                else if (leadPoint_0 is OuterCloseShapeLeadPoint && leadPoint_0.LeadPointType == CommonEnums.LeadPointType.TransitBevelLeadpoint)
                {
                    LeadHelper.smethod_99(leadPoint_0 as OuterCloseShapeLeadPoint, leadPoint_0.OriginalDrawObject as CloseShapeTool, CommonEnums.eOperationMode.MicroJoint);
                }
                (leadPoint_0.OriginalDrawObject as CloseShapeTool).LeadPoint = leadPoint_0;
                if (leadPoint_0.CamShape != null)
                {
                    leadPoint_0.CamShape.InvalidateOverlayGeometry();
                }
            }
        }

        public LeadPoint GetleadPointFromDictionary(LeadPoint leadPoint_0)
        {
            if (!ApplicationInfo.ApplicationMode.Equals(CommonEnums.eApplicationMode.PipeCam))
            {
                return leadPoint_0;
            }
            if (!_originalDrawingObjects.ContainsKey(leadPoint_0.OriginalDrawObject.Id))
            {
                return leadPoint_0;
            }
            if (_originalDrawingObjects[leadPoint_0.OriginalDrawObject.Id] is BevelCloseShapeLeadPoint)
            {
                return _originalDrawingObjects[leadPoint_0.OriginalDrawObject.Id] as BevelCloseShapeLeadPoint;
            }
            if (_originalDrawingObjects[leadPoint_0.OriginalDrawObject.Id] is CutEdgeNotCutEdgeCloseShapeLeadPoint)
            {
                return _originalDrawingObjects[leadPoint_0.OriginalDrawObject.Id] as CutEdgeNotCutEdgeCloseShapeLeadPoint;
            }
            return leadPoint_0;
        }

        private static void smethod_1(LeadPoint leadPoint_0)
        {
            if ((leadPoint_0 is CloseShapeLeadPoint || leadPoint_0 is MarkingShapeLeadPoint) && !(leadPoint_0 is GroupedCommonCutLeadPoint))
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
            if (leadPoint_0 is BevelCloseShapeLeadPoint || leadPoint_0 is LastCutCloseShapeLeadPoint || leadPoint_0 is MicroJointCloseShapeLeadPoint || leadPoint_0 is CutEdgeNotCutEdgeCloseShapeLeadPoint || leadPoint_0 is OuterCloseShapeLeadPoint)
            {
                if (leadPoint_0 is BevelCloseShapeLeadPoint)
                {
                    BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint = leadPoint_0 as BevelCloseShapeLeadPoint;
                    LeadHelper.smethod_98(bevelCloseShapeLeadPoint, bevelCloseShapeLeadPoint.OriginalSideCloseShape, CommonEnums.eOperationMode.Cutting);
                }
                else if (leadPoint_0 is OuterCloseShapeLeadPoint)
                {
                    LeadHelper.smethod_99(leadPoint_0 as OuterCloseShapeLeadPoint, leadPoint_0.OriginalDrawObject as CloseShapeTool, CommonEnums.eOperationMode.MicroJoint);
                }
                (leadPoint_0.OriginalDrawObject as CloseShapeTool).LeadPoint = null;
                leadPoint_0.CamShape.InvalidateOverlayGeometry();
            }
        }

        public void GenerateToolPathAsPerSequence()
        {
            if (ParentCamCanvas.GetCamShapes().Count() == 0)
            {
                return;
            }
            IEnumerable<CAMShapeTool> camShapes = ParentCamCanvas.GetCamShapes();
            foreach (CAMShapeTool item in camShapes)
            {
                if (item.NeedToPreviewBevel)
                {
                    if (BevelOffset.CurrentCanvas == null)
                    {
                        BevelOffset.CurrentCanvas = ParentCamCanvas;
                    }
                    BevelOffset.ApplyBevelOffset(item, bool_3: true, bool_4: true);
                }
            }
            List<LeadPoint> list = LeadHelper.GenerateToolPathInParentToChildOrder(ParentCamCanvas.GetCamShapes(), ParentCamCanvas);
            if (list != null)
            {
                LeadHelper.smethod_42(this, list, ParentCamCanvas.ConfigurationSettings);
            }
            ParentCamCanvas.MarkToolPathCurrent();
        }

        private bool method_0(BevelCuttingType bevelCuttingType_0)
        {
            if (ParentCamCanvas == null)
            {
                return false;
            }
            return bevelCuttingType_0 switch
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
            if (_originalDrawingObjects == null)
            {
                _originalDrawingObjects = new Dictionary<string, LeadPoint>();
            }
            if (_originalDrawingObjectsEx == null)
            {
                _originalDrawingObjectsEx = new Dictionary<string, List<LeadPoint>>();
            }
        }

        private int method_2(LeadPoint leadPoint_0)
        {
            if (leadPoint_0 != null && leadPoint_0.OriginalDrawObject != null)
            {
                string id = leadPoint_0.OriginalDrawObject.Id;
                if (_originalDrawingObjectsEx.ContainsKey(id))
                {
                    List<LeadPoint> list = _originalDrawingObjectsEx[id];
                    for (int i = 0; i < list.Count; i++)
                    {
                        LeadPoint leadPoint = list[i];
                        if (leadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint)
                        {
                            CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint = leadPoint as CutEdgeNotCutEdgeCloseShapeLeadPoint;
                            CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint = cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints[0];
                            CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint2 = leadPoint_0 as CutEdgeNotCutEdgeCloseShapeLeadPoint;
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

        private void method_3(LeadPoint leadPoint_0, LeadPoint leadPoint_1 = null)
        {
            string id = leadPoint_0.OriginalDrawObject.Id;
            if (_originalDrawingObjectsEx.ContainsKey(id))
            {
                int num = -1;
                if (leadPoint_1 == null)
                {
                    num = method_2(leadPoint_0);
                }
                else if (!(leadPoint_1 is MarkingShapeLeadPoint))
                {
                    num = method_2(leadPoint_0);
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
                _originalDrawingObjectsEx[id] = new List<LeadPoint> { leadPoint_0 };
            }
        }

        private void method_4(LeadPoint leadPoint_0, LeadPoint leadPoint_1 = null)
        {
            string id = leadPoint_0.OriginalDrawObject.Id;
            if (_originalDrawingObjectsEx.ContainsKey(id))
            {
                int num = (leadPoint_1 != null) ? method_2(leadPoint_0) : method_2(leadPoint_0);
                if (num > -1)
                {
                    if (ApplicationInfo.ApplicationMode.Equals(CommonEnums.eApplicationMode.PipeCam))
                    {
                        if (_originalDrawingObjectsEx[id][num] is BevelCloseShapeLeadPoint)
                        {
                            BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint = _originalDrawingObjectsEx[id][num].Clone() as BevelCloseShapeLeadPoint;
                            BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint2 = leadPoint_0 as BevelCloseShapeLeadPoint;
                            bevelCloseShapeLeadPoint.BevelLeadPoints.AddRange(bevelCloseShapeLeadPoint2.BevelLeadPoints);
                            _originalDrawingObjectsEx[id][num] = bevelCloseShapeLeadPoint;
                        }
                        else if (_originalDrawingObjectsEx[id][num] is CutEdgeNotCutEdgeCloseShapeLeadPoint)
                        {
                            CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint = _originalDrawingObjectsEx[id][num].Clone() as CutEdgeNotCutEdgeCloseShapeLeadPoint;
                            CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint2 = leadPoint_0 as CutEdgeNotCutEdgeCloseShapeLeadPoint;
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
                _originalDrawingObjectsEx[id] = new List<LeadPoint> { leadPoint_0 };
            }
        }

        private void method_5(LeadPoint leadPoint_0)
        {
            string id = leadPoint_0.OriginalDrawObject.Id;
            if (!_originalDrawingObjectsEx.ContainsKey(id))
            {
                return;
            }
            int num = method_2(leadPoint_0);
            if (num > -1)
            {
                _originalDrawingObjectsEx[id].RemoveAt(num);
                if (_originalDrawingObjectsEx[id].Count == 0)
                {
                    _originalDrawingObjectsEx.Remove(id);
                }
            }
        }

        internal void method_6(CommonEnums.CuttingPathStragtegyMode cuttingPathStragtegyMode_0)
        {
            if (ParentCamCanvas.GetCamShapes().Count() == 0)
            {
                return;
            }
            IEnumerable<CAMShapeTool> camShapes = ParentCamCanvas.GetCamShapes();
            foreach (CAMShapeTool item in camShapes)
            {
                if (item.NeedToPreviewBevel)
                {
                    if (BevelOffset.CurrentCanvas == null)
                    {
                        BevelOffset.CurrentCanvas = ParentCamCanvas;
                    }
                    BevelOffset.ApplyBevelOffset(item, bool_3: true, bool_4: true);
                }
            }
            List<LeadPoint> list = LeadHelper.GenerateToolPathAsPerCuttingPathStrategy(ParentCamCanvas.GetCamShapes(), ParentCamCanvas, cuttingPathStragtegyMode_0);
            if (list != null)
            {
                LeadHelper.smethod_42(this, list, ParentCamCanvas.ConfigurationSettings);
            }
            ParentCamCanvas.MarkToolPathCurrent();
        }

        private void method_7(LeadPoint leadPoint_0)
        {
            if (leadPoint_0 is RemnantLeadPoint && ParentCamCanvas != null)
            {
                ParentCamCanvas.DataModel.ActiveLayer.IsDirty = true;
            }
        }

    }
}
