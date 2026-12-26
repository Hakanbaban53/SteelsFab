using SteelsFab.CadCam.Shared.ImportExport;
using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.CAM.Remnants;
using SteelsFab.CadCam.CAM.Rendering;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using SteelsFab.CadCam.Shared.UndoRedo;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.Serialization;
using SteelsFab.CadCam.CAM.Commands;

namespace SteelsFab.CadCam.CAM.Lead
{
    internal class ToolPath : Collection<LeadPoint>
    {
        [NonSerialized]
        private bool _isToolPathDirty;

        private Dictionary<string, LeadPoint> _originalDrawingObjects;

        private Dictionary<string, List<LeadPoint>> _originalDrawingObjectsEx;
        [NonSerialized]
        private ToolPathGeometryDrawingObjects? _toolPathGeometryDrawingObjects;

        [field: NonSerialized]
        [LegacyName("_parentCamCanvas")]
        public CamCanvas? ParentCamCanvas { get; set; }

        private UndoRedoBuffer UndoRedoBuffer => ParentCamCanvas?.DataModel.UndoRedoBuffer
            ?? throw new InvalidOperationException("The tool path is not attached to a CAM canvas.");

        public ToolPath()
        {
            _originalDrawingObjects = [];
            _originalDrawingObjectsEx = [];
        }

        public ToolPath(CamCanvas camCanvas)
        {
            ParentCamCanvas = camCanvas;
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
                    UndoRedoLeadUpdate undoRedoLeadUpdate = new(leadPoint, index);
                    UndoRedoBuffer.AddCommand(undoRedoLeadUpdate);
                }
                DetachFromContour(leadPoint);
                MarkRemnantLayerDirty(leadPoint);
                base.SetItem(index, item);
                ArgumentNullException.ThrowIfNull(item);
                if (item.OriginalDrawObject != null)
                {
                    _originalDrawingObjects[item.RequireOriginalDrawObject().Id] = item;
                    AddToContourIndex(item, leadPoint);
                }
                AttachToContour(item);
                UpdateToolPathDrawing();
            }
        }

        protected override void ClearItems()
        {
            if (ParentCamCanvas != null && UndoRedoBuffer.CanCapture)
            {
                for (int i = 0; i < Count; i++)
                {
                    LeadPoint leadPoint = base[i];
                    UndoRedoLeadRemove undoRedoLeadRemove = new(leadPoint, i);
                    UndoRedoBuffer.AddCommand(undoRedoLeadRemove);
                }
            }
            using (IEnumerator<LeadPoint> enumerator = GetEnumerator())
            {
                while (enumerator.MoveNext())
                {
                    LeadPoint current = enumerator.Current;
                    DetachFromContour(current);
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
                    UndoRedoLeadRemove undoRedoLeadRemove = new(leadPoint, index);
                    UndoRedoBuffer.AddCommand(undoRedoLeadRemove);
                }
                DetachFromContour(leadPoint);
                if (leadPoint.OriginalDrawObject != null)
                {
                    _ = _originalDrawingObjects.Remove(leadPoint.RequireOriginalDrawObject().Id);
                    RemoveFromContourIndex(leadPoint);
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
                if (item is CutEdgeNotCutEdgeCloseShapeLeadPoint otherCutEdgeNotCutEdgeCloseShapeLeadPoint)
                {
                    if (item.OriginalDrawObject != null && _originalDrawingObjectsEx.TryGetValue(item.RequireOriginalDrawObject().Id, out List<LeadPoint>? list))
                    {
                        double halfLineWidth = 0.1;
                        CutEdgeNotCutEdgeCloseShapeLeadPoint? cutEdgeNotCutEdgeCloseShapeLeadPoint = otherCutEdgeNotCutEdgeCloseShapeLeadPoint;
                        for (int i = 0; i < cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints.Count; i++)
                        {
                            CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint = cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints[i];
                            if (cutEdgeNotCutEdgeLeadPoint.FlyCutData != null && cutEdgeNotCutEdgeLeadPoint.FlyCutData.HasLeadGeneratedByFlyCut)
                            {
                                continue;
                            }
                            foreach (LeadPoint otherLeadPoint in list)
                            {
                                if (otherLeadPoint.IsPointOnLeadPointDrawingObjects(cutEdgeNotCutEdgeLeadPoint.LiPointOnShape, halfLineWidth))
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
                else if ((item.OriginalDrawObject != null && _originalDrawingObjects.ContainsKey(item.RequireOriginalDrawObject().Id)) || (item is OriginLeadPoint && Count > 0))
                {
                    bool flag = true;
                    if (item is not LastCutCloseShapeLeadPoint)
                    {
                        LeadPoint leadPoint = _originalDrawingObjects[item.RequireOriginalDrawObject().Id];
                        if (leadPoint is LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint)
                        {
                            CloseShapeTool closeShapeTool = item.OriginalDrawObject as CloseShapeTool ?? throw new LeadPointFailedException();
                            foreach (LastCutEdgeLeadPoint lastCutEdgeLeadPoint in lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints)
                            {
                                CloseShapeTool closeShape = lastCutEdgeLeadPoint.OriginalDrawObject as CloseShapeTool ?? throw new LeadPointFailedException();
                                switch (item.Type)
                                {
                                    case BevelCuttingType.Side:
                                        if (!(closeShapeTool.Id == closeShape.Id))
                                        {
                                            flag = false;
                                            break;
                                        }
                                        return;
                                    case BevelCuttingType.Top:
                                        if (closeShapeTool.Id == closeShape.Id)
                                        {
                                            return;
                                        }
                                        break;
                                    case BevelCuttingType.Bottom:
                                        if (closeShapeTool.Id == closeShape.Id)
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
                BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint = item as BevelCloseShapeLeadPoint ?? throw new LeadPointFailedException();
                LeadPoint? leadPointByCloseShapeID = FindLeadPointByCloseShapeID(bevelCloseShapeLeadPoint.RequireOriginalSideCloseShape().Id, BevelCuttingType.Side);
                if (leadPointByCloseShapeID is LastCutCloseShapeLeadPoint otherLastCutCloseShapeLeadPoint)
                {
                    CloseShapeTool otherCloseShape = item.OriginalDrawObject as CloseShapeTool ?? throw new LeadPointFailedException();
                    bool hasSideAndBevelTransition = LeadPoint.HasSideAndBevelTransition(otherLastCutCloseShapeLeadPoint.OriginalSideCloseShape);
                    switch (item.Type)
                    {
                        case BevelCuttingType.Top:
                            if (!hasSideAndBevelTransition && otherLastCutCloseShapeLeadPoint.OriginalTopCloseShape is { } topCloseShape && otherCloseShape.Id == topCloseShape.Id)
                            {
                                return;
                            }
                            break;
                        case BevelCuttingType.Bottom:
                            if (!hasSideAndBevelTransition && otherLastCutCloseShapeLeadPoint.OriginalBottomCloseShape is { } bottomCloseShape && otherCloseShape.Id == bottomCloseShape.Id)
                            {
                                return;
                            }
                            break;
                        case BevelCuttingType.Side:
                        default:
                            break;
                    }
                }
                else if (ApplicationInfo.ApplicationMode.Equals(CommonEnums.EApplicationMode.PipeCam))
                {
                    if (item.OriginalDrawObject != null && _originalDrawingObjectsEx.TryGetValue(item.RequireOriginalDrawObject().Id, out List<LeadPoint>? leadPoints))
                    {
                        double otherHalfLineWidth = 0.1;
                        for (int j = 0; j < bevelCloseShapeLeadPoint.BevelLeadPoints.Count; j++)
                        {
                            BevelLeadPoint bevelLeadPoint = bevelCloseShapeLeadPoint.BevelLeadPoints[j];
                            foreach (LeadPoint thirdLeadPoint in leadPoints)
                            {
                                if (thirdLeadPoint is BevelCloseShapeLeadPoint otherBevelCloseShapeLeadPoint && otherBevelCloseShapeLeadPoint.IsPointOnLeadPointDrawingObjects(bevelLeadPoint.LiPointOnShape, otherHalfLineWidth))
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
                else if (FindLeadPointByCloseShapeID(item.RequireOriginalDrawObject().Id, item.Type) != null || (item is OriginLeadPoint && Count > 0))
                {
                    return;
                }
            }
            base.InsertItem(index, item);
            if (item.OriginalDrawObject != null)
            {
                if (ApplicationInfo.ApplicationMode.Equals(CommonEnums.EApplicationMode.PipeCam))
                {
                    if (_originalDrawingObjects.ContainsKey(item.RequireOriginalDrawObject().Id))
                    {
                        if (_originalDrawingObjects[item.RequireOriginalDrawObject().Id] is BevelCloseShapeLeadPoint)
                        {
                            BevelCloseShapeLeadPoint secondBevelCloseShapeLeadPoint = _originalDrawingObjects[item.RequireOriginalDrawObject().Id].Clone() as BevelCloseShapeLeadPoint ?? throw new LeadPointFailedException();
                            BevelCloseShapeLeadPoint thirdBevelCloseShapeLeadPoint = item as BevelCloseShapeLeadPoint ?? throw new LeadPointFailedException();
                            secondBevelCloseShapeLeadPoint.BevelLeadPoints.AddRange(thirdBevelCloseShapeLeadPoint.BevelLeadPoints);
                            _originalDrawingObjects[item.RequireOriginalDrawObject().Id] = secondBevelCloseShapeLeadPoint;
                        }
                        else if (_originalDrawingObjects[item.RequireOriginalDrawObject().Id] is CutEdgeNotCutEdgeCloseShapeLeadPoint)
                        {
                            CutEdgeNotCutEdgeCloseShapeLeadPoint secondCutEdgeNotCutEdgeCloseShapeLeadPoint = _originalDrawingObjects[item.RequireOriginalDrawObject().Id].Clone() as CutEdgeNotCutEdgeCloseShapeLeadPoint ?? throw new LeadPointFailedException();
                            CutEdgeNotCutEdgeCloseShapeLeadPoint thirdCutEdgeNotCutEdgeCloseShapeLeadPoint = item as CutEdgeNotCutEdgeCloseShapeLeadPoint ?? throw new LeadPointFailedException();
                            secondCutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints.AddRange(thirdCutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints);
                            _originalDrawingObjects[item.RequireOriginalDrawObject().Id] = secondCutEdgeNotCutEdgeCloseShapeLeadPoint;
                        }
                        else
                        {
                            _originalDrawingObjects[item.RequireOriginalDrawObject().Id] = item;
                        }
                    }
                    else
                    {
                        _originalDrawingObjects[item.RequireOriginalDrawObject().Id] = item;
                    }
                    MergeBevelIntoContourIndex(item);
                }
                else
                {
                    LeadPoint? secondLeadPoint = null;
                    if (_originalDrawingObjects.TryGetValue(item.RequireOriginalDrawObject().Id, out LeadPoint? value))
                    {
                        secondLeadPoint = value;
                    }
                    _originalDrawingObjects[item.RequireOriginalDrawObject().Id] = item;
                    AddToContourIndex(item, secondLeadPoint);
                }
            }
            AttachToContour(item);
            if (ApplicationInfo.ApplicationMode.Equals(CommonEnums.EApplicationMode.PipeCam) && (item is BevelCloseShapeLeadPoint || item is CutEdgeNotCutEdgeCloseShapeLeadPoint))
            {
                CloseShapeTool originalCloseShape = item.OriginalDrawObject as CloseShapeTool ?? throw new LeadPointFailedException();
                originalCloseShape.LeadPoint = GetleadPointFromDictionary(item);
            }
            if (ParentCamCanvas != null && UndoRedoBuffer.CanCapture)
            {
                UndoRedoLeadAdd undoRedoLeadAdd = new(item, index);
                UndoRedoBuffer.AddCommand(undoRedoLeadAdd);
            }
            UpdateToolPathDrawing();
        }

        public int FindIndex(Func<LeadPoint, bool> func)
        {
            ArgumentNullException.ThrowIfNull(func);
            int num = 0;
            using IEnumerator<LeadPoint> enumerator = GetEnumerator();
            while (enumerator.MoveNext())
            {
                LeadPoint current = enumerator.Current;
                if (!func(current))
                {
                    num++;
                    continue;
                }
                return num;
            }
            return -1;
        }

        public IReadOnlyList<LeadPoint> FindAll(Func<LeadPoint, bool> func)
        {
            ArgumentNullException.ThrowIfNull(func);
            List<LeadPoint> list = [];
            using IEnumerator<LeadPoint> enumerator = GetEnumerator();
            while (enumerator.MoveNext())
            {
                LeadPoint current = enumerator.Current;
                if (func(current))
                {
                    list.Add(current);
                }
            }
            return list;
        }

        public void RemoveAll(Predicate<LeadPoint> predicate)
        {
            ArgumentNullException.ThrowIfNull(predicate);
            for (int i = 0; i < Count; i++)
            {
                LeadPoint leadPoint = base[i];
                if (predicate(leadPoint))
                {
                    _ = Remove(leadPoint);
                    i--;
                }
            }
            UpdateToolPathDrawing();
        }

        public void AddRange(IEnumerable<LeadPoint> items)
        {
            ArgumentNullException.ThrowIfNull(items);
            foreach (LeadPoint item in items)
            {
                Add(item);
            }
            UpdateToolPathDrawing();
        }

        public void MoveLeadPoint(CAMShapeTool? camShapeTool, UnitPoint unitPoint)
        {
            ArgumentNullException.ThrowIfNull(camShapeTool);
            CloseShapeTool outerShape = camShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer();
            foreach (LeadPoint leadPoint in FindAllLeadPoint(camShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer()))
            {
                LeadHelper.MoveLeadPoint(leadPoint, unitPoint);
            }
            if (outerShape.TopBevelCloseShape is { } outerTopBevelCloseShape)
            {
                int num = FindIndex(otherLeadPoint => otherLeadPoint.OriginalDrawObject != null && otherLeadPoint.RequireOriginalDrawObject().Id == outerTopBevelCloseShape.Id);
                if (num != -1)
                {
                    LeadHelper.MoveLeadPoint(base[num], unitPoint);
                }
            }
            if (outerShape.BottomBevelCloseShape is { } outerBottomBevelCloseShape)
            {
                int index = FindIndex(secondLeadPoint => secondLeadPoint.OriginalDrawObject != null && secondLeadPoint.RequireOriginalDrawObject().Id == outerBottomBevelCloseShape.Id);
                if (index != -1)
                {
                    LeadHelper.MoveLeadPoint(base[index], unitPoint);
                }
            }
            foreach (CloseShapeTool closeShape in camShapeTool.CAMShapeParam.ClosedShapeInnerObjects)
            {
                foreach (LeadPoint leadPoint in FindAllLeadPoint(closeShape))
                {
                    LeadHelper.MoveLeadPoint(leadPoint, unitPoint);
                }
                if (closeShape.TopBevelCloseShape is { } topBevelCloseShape)
                {
                    int sideIndex = FindIndex(thirdLeadPoint => thirdLeadPoint.OriginalDrawObject != null && thirdLeadPoint.RequireOriginalDrawObject().Id == topBevelCloseShape.Id);
                    if (sideIndex != -1)
                    {
                        LeadHelper.MoveLeadPoint(base[sideIndex], unitPoint);
                    }
                }
                if (closeShape.BottomBevelCloseShape is { } bottomBevelCloseShape)
                {
                    int secondSideIndex = FindIndex(fourthLeadPoint => fourthLeadPoint.OriginalDrawObject != null && fourthLeadPoint.RequireOriginalDrawObject().Id == bottomBevelCloseShape.Id);
                    if (secondSideIndex != -1)
                    {
                        LeadHelper.MoveLeadPoint(base[secondSideIndex], unitPoint);
                    }
                }
            }
            foreach (CloseShapeTool markingShape in camShapeTool.CAMShapeParam.MarkingShapes)
            {
                if (FindLeadPoint(markingShape) is { } leadPoint)
                {
                    LeadHelper.MoveLeadPoint(leadPoint, unitPoint);
                }
            }
            foreach (CloseShapeTool openShape in camShapeTool.CAMShapeParam.OpenShapes)
            {
                if (FindLeadPoint(openShape) is { } leadPoint)
                {
                    LeadHelper.MoveLeadPoint(leadPoint, unitPoint);
                }
            }
            foreach (IDrawObject commonCutObject in camShapeTool.CAMShapeParam.CommonCutObjects)
            {
                if (FindLeadPoint(commonCutObject) is { } leadPoint)
                {
                    LeadHelper.MoveLeadPoint(leadPoint, unitPoint);
                }
            }
            camShapeTool.UpdateMeasurementsAndLocation();
            UpdateToolPathDrawing();
        }

        public bool RotateLeadPoint(CAMShapeTool camShapeTool, double degree, UnitPoint unitPoint, CamCanvas? otherCamCanvas = null)
        {
            ArgumentNullException.ThrowIfNull(camShapeTool);
            CamCanvas camCanvas = otherCamCanvas ?? ParentCamCanvas
                ?? throw new InvalidOperationException("The tool path is not attached to a CAM canvas.");
            bool result = true;
            int num = FindIndex(secondLeadPoint => secondLeadPoint.IsMatching(camShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer()));
            bool isCheckIntersectionWithOtherShapes = false;
            if (num != -1 && base[num] is not MicroJointCloseShapeLeadPoint)
            {
                UnitPoint liloPointOnShape = base[num].LiloPointOnShape;
                liloPointOnShape = PointHelper.GetRotatedPoint(liloPointOnShape, unitPoint, degree);
                result = LeadHelper.MoveLeadPointManually(camShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer(), camShapeTool, liloPointOnShape, camCanvas, isInner: false, ref isCheckIntersectionWithOtherShapes);
            }
            CloseShapeTool outerShape = camShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer();
            if (outerShape.TopBevelCloseShape is { } outerTopBevelCloseShape)
            {
                int index = FindIndex(fourthLeadPoint => fourthLeadPoint.OriginalDrawObject != null && fourthLeadPoint.RequireOriginalDrawObject().Id == outerTopBevelCloseShape.Id);
                if (index != -1)
                {
                    result = LeadHelper.RotateLeadPoint(base[index], degree, unitPoint);
                }
            }
            if (outerShape.BottomBevelCloseShape is { } outerBottomBevelCloseShape)
            {
                int sideIndex = FindIndex(fifthLeadPoint => fifthLeadPoint.OriginalDrawObject != null && fifthLeadPoint.RequireOriginalDrawObject().Id == outerBottomBevelCloseShape.Id);
                if (sideIndex != -1)
                {
                    result = LeadHelper.RotateLeadPoint(base[sideIndex], degree, unitPoint);
                }
            }
            using (List<CloseShapeTool>.Enumerator enumerator = camShapeTool.CAMShapeParam.ClosedShapeInnerObjects.GetEnumerator())
            {
                while (enumerator.MoveNext())
                {
                    Func<LeadPoint, bool>? func = null;
                    CloseShapeTool closeShape = enumerator.Current;
                    func = sixthLeadPoint => sixthLeadPoint.IsMatching(closeShape);
                    num = FindIndex(func);
                    if (num != -1)
                    {
                        UnitPoint otherLiloPointOnShape = base[num].LiloPointOnShape;
                        otherLiloPointOnShape = PointHelper.GetRotatedPoint(otherLiloPointOnShape, unitPoint, degree);
                        if (base[num] is not MicroJointCloseShapeLeadPoint)
                        {
                            result = LeadHelper.MoveLeadPointManually(closeShape, camShapeTool, otherLiloPointOnShape, camCanvas, isInner: true, ref isCheckIntersectionWithOtherShapes);
                        }
                    }
                    if (closeShape.TopBevelCloseShape is { } topBevelCloseShape)
                    {
                        int secondSideIndex = FindIndex(seventhLeadPoint => seventhLeadPoint.OriginalDrawObject != null && seventhLeadPoint.RequireOriginalDrawObject().Id == topBevelCloseShape.Id);
                        if (secondSideIndex != -1)
                        {
                            result = LeadHelper.RotateLeadPoint(base[secondSideIndex], degree, unitPoint);
                        }
                    }
                    if (closeShape.BottomBevelCloseShape is { } bottomBevelCloseShape)
                    {
                        int thirdSideIndex = FindIndex(eighthLeadPoint => eighthLeadPoint.OriginalDrawObject != null && eighthLeadPoint.RequireOriginalDrawObject().Id == bottomBevelCloseShape.Id);
                        if (thirdSideIndex != -1)
                        {
                            result = LeadHelper.RotateLeadPoint(base[thirdSideIndex], degree, unitPoint);
                        }
                    }
                }
            }
            foreach (CloseShapeTool markingShape in camShapeTool.CAMShapeParam.MarkingShapes)
            {
                LeadPoint? leadPoint = FindLeadPoint(markingShape);
                if (leadPoint != null)
                {
                    result = LeadHelper.RotateLeadPoint(leadPoint, degree, unitPoint);
                }
            }
            foreach (CloseShapeTool openShape in camShapeTool.CAMShapeParam.OpenShapes)
            {
                LeadPoint? otherLeadPoint = FindLeadPoint(openShape);
                if (otherLeadPoint != null)
                {
                    result = LeadHelper.RotateLeadPoint(otherLeadPoint, degree, unitPoint);
                }
            }
            foreach (IDrawObject commonCutObject in camShapeTool.CAMShapeParam.CommonCutObjects)
            {
                LeadPoint? thirdLeadPoint = FindLeadPoint(commonCutObject);
                if (thirdLeadPoint != null)
                {
                    result = LeadHelper.RotateLeadPoint(thirdLeadPoint, degree, unitPoint);
                }
            }
            UpdateToolPathDrawing();
            return result;
        }

        public bool RotateLeadPoints(CamCanvas camCanvas, CAMShapeTool camShapeTool, double rotationAngle, UnitPoint unitPoint, bool isUndoable, bool skipUndo = true)
        {
            if (!skipUndo)
            {
                return RotateLeadPoints(camCanvas, camShapeTool, rotationAngle, unitPoint, isUndoable);
            }
            ArgumentNullException.ThrowIfNull(camCanvas);
            Tuple<bool, Dictionary<int, LeadPoint>> rotatedLeadPoints = RotationHelper.GetRotatedLeadPoints(camShapeTool, [.. camCanvas.GetCamShapes()], this, camCanvas.ConfigurationSettings, rotationAngle, unitPoint);
            if (rotatedLeadPoints.Item1)
            {
                if (!rotatedLeadPoints.Item2.IsNullOrEmpty())
                {
                    LeadHelper.ReplaceLeadPointsWithUndo(camCanvas, this, rotatedLeadPoints.Item2, isUndoable);
                    UpdateToolPathDrawing();
                }
                return true;
            }
            return false;
        }

        public bool RotateLeadPoints(CamCanvas camCanvas, CAMShapeTool camShapeTool, double degree, UnitPoint unitPoint, bool isUndoable)
        {
            if (Count < 2)
            {
                return true;
            }
            ArgumentNullException.ThrowIfNull(camCanvas);
            _ = Configuration.GetConfiguration();
            Dictionary<int, LeadPoint> dictionary = [];
            int num = -1;
            ArgumentNullException.ThrowIfNull(camShapeTool);
            foreach (LeadPoint item in FindAllLeadPoint(camShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer()))
            {
                num = IndexOf(item);
                if (num != -1)
                {
                    LeadPoint leadPoint = LeadHelper.CloneLeadPoint(item)
                        ?? throw new LeadPointFailedException();
                    if (!LeadHelper.RotateLeadPoint(leadPoint, degree, unitPoint))
                    {
                        return false;
                    }
                    dictionary.Add(num, leadPoint);
                }
            }
            CloseShapeTool outerShape = camShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer();
            if (outerShape.TopBevelCloseShape is { } outerTopBevelCloseShape)
            {
                int index = FindIndex(secondLeadPoint => secondLeadPoint.OriginalDrawObject != null && secondLeadPoint.RequireOriginalDrawObject().Id == outerTopBevelCloseShape.Id);
                if (index != -1)
                {
                    LeadPoint otherLeadPoint = LeadHelper.CloneLeadPoint(base[index])
                        ?? throw new LeadPointFailedException();
                    if (!LeadHelper.RotateLeadPoint(otherLeadPoint, degree, unitPoint))
                    {
                        return false;
                    }
                    dictionary.Add(index, otherLeadPoint);
                }
            }
            if (outerShape.BottomBevelCloseShape is { } outerBottomBevelCloseShape)
            {
                int sideIndex = FindIndex(fifthLeadPoint => fifthLeadPoint.OriginalDrawObject != null && fifthLeadPoint.RequireOriginalDrawObject().Id == outerBottomBevelCloseShape.Id);
                if (sideIndex != -1)
                {
                    LeadPoint thirdLeadPoint = LeadHelper.CloneLeadPoint(base[sideIndex])
                        ?? throw new LeadPointFailedException();
                    if (!LeadHelper.RotateLeadPoint(thirdLeadPoint, degree, unitPoint))
                    {
                        return false;
                    }
                    dictionary.Add(sideIndex, thirdLeadPoint);
                }
            }
            foreach (CloseShapeTool closeShape in camShapeTool.CAMShapeParam.ClosedShapeInnerObjects)
            {
                foreach (LeadPoint fourthLeadPoint in FindAllLeadPoint(closeShape))
                {
                    num = IndexOf(fourthLeadPoint);
                    if (num != -1)
                    {
                        LeadPoint sixthLeadPoint = LeadHelper.CloneLeadPoint(fourthLeadPoint)
                            ?? throw new LeadPointFailedException();
                        if (!LeadHelper.RotateLeadPoint(sixthLeadPoint, degree, unitPoint))
                        {
                            return false;
                        }
                        dictionary.Add(num, sixthLeadPoint);
                    }
                }
                if (closeShape.TopBevelCloseShape is { } topBevelCloseShape)
                {
                    int secondSideIndex = FindIndex(seventhLeadPoint => seventhLeadPoint.OriginalDrawObject != null && seventhLeadPoint.RequireOriginalDrawObject().Id == topBevelCloseShape.Id);
                    if (secondSideIndex != -1)
                    {
                        LeadPoint eighthLeadPoint = LeadHelper.CloneLeadPoint(base[secondSideIndex])
                            ?? throw new LeadPointFailedException();
                        if (!LeadHelper.RotateLeadPoint(eighthLeadPoint, degree, unitPoint))
                        {
                            return false;
                        }
                        dictionary.Add(secondSideIndex, eighthLeadPoint);
                    }
                }
                if (closeShape.BottomBevelCloseShape is not { } bottomBevelCloseShape)
                {
                    continue;
                }
                int thirdSideIndex = FindIndex(ninthLeadPoint => ninthLeadPoint.OriginalDrawObject != null && ninthLeadPoint.RequireOriginalDrawObject().Id == bottomBevelCloseShape.Id);
                if (thirdSideIndex != -1)
                {
                    LeadPoint tenthLeadPoint = LeadHelper.CloneLeadPoint(base[thirdSideIndex])
                        ?? throw new LeadPointFailedException();
                    if (!LeadHelper.RotateLeadPoint(tenthLeadPoint, degree, unitPoint))
                    {
                        return false;
                    }
                    dictionary.Add(thirdSideIndex, tenthLeadPoint);
                }
            }
            foreach (CloseShapeTool markingShape in camShapeTool.CAMShapeParam.MarkingShapes)
            {
                LeadPoint? eleventhLeadPoint = FindLeadPoint(markingShape);
                if (eleventhLeadPoint != null)
                {
                    LeadPoint twelfthLeadPoint = LeadHelper.CloneLeadPoint(eleventhLeadPoint)
                        ?? throw new LeadPointFailedException();
                    if (!LeadHelper.RotateLeadPoint(twelfthLeadPoint, degree, unitPoint))
                    {
                        return false;
                    }
                    num = IndexOf(eleventhLeadPoint);
                    dictionary.Add(num, twelfthLeadPoint);
                }
            }
            foreach (CloseShapeTool openShape in camShapeTool.CAMShapeParam.OpenShapes)
            {
                LeadPoint? leadPoint9 = FindLeadPoint(openShape);
                if (leadPoint9 != null)
                {
                    LeadPoint leadPoint10 = LeadHelper.CloneLeadPoint(leadPoint9)
                        ?? throw new LeadPointFailedException();
                    if (!LeadHelper.RotateLeadPoint(leadPoint10, degree, unitPoint))
                    {
                        return false;
                    }
                    num = IndexOf(leadPoint9);
                    dictionary.Add(num, leadPoint10);
                }
            }
            foreach (IDrawObject commonCutObject in camShapeTool.CAMShapeParam.CommonCutObjects)
            {
                LeadPoint? leadPoint11 = FindLeadPoint(commonCutObject);
                if (leadPoint11 != null)
                {
                    LeadPoint leadPoint12 = LeadHelper.CloneLeadPoint(leadPoint11)
                        ?? throw new LeadPointFailedException();
                    if (!LeadHelper.RotateLeadPoint(leadPoint12, degree, unitPoint))
                    {
                        return false;
                    }
                    num = IndexOf(leadPoint11);
                    dictionary.Add(num, leadPoint12);
                }
            }
            if (dictionary != null && dictionary.Count != 0)
            {
                LeadHelper.ReplaceLeadPointsWithUndo(camCanvas, this, dictionary, isUndoable);
                UpdateToolPathDrawing();
                return true;
            }
            return true;
        }

        public bool MirrorLeadPoints(CAMShapeTool camShapeTool, CommonEnums.EFlipType flipType, CamCanvas? camCanvas = null, double axisForFlip = -1.0, bool isFirstOfGroup = true)
        {
            _ = new Dictionary<int, LeadPoint>();
            ArgumentNullException.ThrowIfNull(camCanvas);
            ArgumentNullException.ThrowIfNull(camShapeTool);
            RectangleF boundingRectWOThreshold = camShapeTool.GetBoundingRectWOThreshold();
            PointF location = boundingRectWOThreshold.Location;
            if (axisForFlip == -1.0)
            {
                axisForFlip = (flipType == CommonEnums.EFlipType.XFlip) ? LineHelper.LineMidpoint(new UnitPoint(location), new UnitPoint(location.X + boundingRectWOThreshold.Width, location.Y)).X : LineHelper.LineMidpoint(new UnitPoint(location), new UnitPoint(location.X, location.Y + boundingRectWOThreshold.Height)).Y;
            }
            Tuple<bool, Dictionary<int, LeadPoint>> mirroredLeadPoints = MirrorHelper.GetMirroredLeadPoints(flipType, camShapeTool, [.. camCanvas.GetCamShapes()], camCanvas, axisForFlip, isFirstOfGroup);
            if (mirroredLeadPoints.Item1)
            {
                if (!mirroredLeadPoints.Item2.IsNullOrEmpty())
                {
                    LeadHelper.ReplaceLeadPointsWithUndo(camCanvas, this, mirroredLeadPoints.Item2, recordUndo: true);
                    UpdateToolPathDrawing();
                }
                return true;
            }
            return false;
        }

        public bool DeleteLeadPoint(string closeShapeId)
        {
            int num = FindLeadInOutPointByCloseShapeID(closeShapeId);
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

        public ToolPathGeometryDrawingObjects? GetToolPathGeometryDrawingObjects()
        {
            if (!_isToolPathDirty)
            {
                return _toolPathGeometryDrawingObjects;
            }
            _isToolPathDirty = false;
            _toolPathGeometryDrawingObjects = Count > 1
                ? ShapeHelper.GetToolPathGeometryDrawingObjects([.. this], IsBevelSideVisible(BevelCuttingType.Side), IsBevelSideVisible(BevelCuttingType.Top), IsBevelSideVisible(BevelCuttingType.Bottom))
                : null;
            return _toolPathGeometryDrawingObjects;
        }

        public int FindLeadInOutPointByCloseShapeID(string closeShapeId)
        {
            return FindIndex(leadPoint => leadPoint.OriginalDrawObject != null && leadPoint.RequireOriginalDrawObject().Id == closeShapeId);
        }

        public LeadPoint? FindLeadPointByCloseShapeID(string closeShapeId)
        {
            _ = _originalDrawingObjects.TryGetValue(closeShapeId, out LeadPoint? value);
            return value;
        }

        public int FindLeadPointIndexByCloseShapeID(string closeShapeId, BevelCuttingType bevelCuttingType)
        {
            return FindIndex(leadPoint => leadPoint.OriginalDrawObject != null && leadPoint.RequireOriginalDrawObject().Id == closeShapeId && leadPoint.Type == bevelCuttingType);
        }

        public LeadPoint? FindLeadPointByCloseShapeID(CloseShapeTool? closeShape, BevelCuttingType bevelCuttingType)
        {
            return closeShape == null ? null : FindLeadPointByCloseShapeID(closeShape.Id, bevelCuttingType);
        }

        public LeadPoint? FindLeadPointByCloseShapeID(string closeShapeId, BevelCuttingType bevelCuttingType)
        {
            return _originalDrawingObjects.TryGetValue(closeShapeId, out LeadPoint? value) && value.Type == bevelCuttingType ? value : null;
        }

        public int FindLeadPointIndex(IDrawObject? drawObject)
        {
            return FindIndex(leadPoint => leadPoint.IsMatching(drawObject));
        }

        public int FindLeadPointIndex(IDrawObject drawObject, UnitPoint unitPoint)
        {
            return FindIndex(leadPoint => leadPoint.IsMatching(drawObject, unitPoint));
        }

        public LeadPoint? FindLeadPoint(IDrawObject drawObject)
        {
            ArgumentNullException.ThrowIfNull(drawObject);
            _ = _originalDrawingObjects.TryGetValue(drawObject.Id, out LeadPoint? value);
            return value;
        }

        public IReadOnlyList<LeadPoint> FindAllLeadPoint(IDrawObject drawObject)
        {
            ArgumentNullException.ThrowIfNull(drawObject);
            return _originalDrawingObjectsEx.TryGetValue(drawObject.Id, out List<LeadPoint>? value) ? [.. value] : [];
        }

        public void DeleteAllLeadsOfCamShape(CAMShapeTool camShapeTool)
        {
            RemoveAll(leadPoint => leadPoint.CamShape != null && string.Equals(leadPoint.RequireCamShape().UniqueID, camShapeTool.UniqueID, StringComparison.Ordinal));
        }

        public void DeleteAllLeadsOfRemnantShape(RemnantTool remnantTool)
        {
            RemoveAll(leadPoint => leadPoint.OriginalDrawObject != null && leadPoint.OriginalDrawObject == remnantTool);
        }

        public LeadPoint? FindSlicingLeadPoint(CAMShapeTool camShapeTool)
        {
            List<LeadPoint> list = [.. from leadPoint in this.Skip(1)
                                    where LeadHelper.IsSliceCutLeadPoint(leadPoint) && leadPoint.RequireCamShape().CommoncutGroupId == camShapeTool.CommoncutGroupId
                                    select leadPoint];
            return list.Count != 1 ? null : list[0];
        }

        public IReadOnlyList<LeadPoint>? GetLeadPoints(CAMShapeTool? camShapeTool)
        {
            if (camShapeTool == null)
            {
                return null;
            }
            List<LeadPoint> list = [];
            list.AddRange(GetLeadPoints(camShapeTool.CAMShapeParam.ClosedShapeOuterLayer) ?? []);
            List<CloseShapeTool> closedShapeInnerObjects = camShapeTool.CAMShapeParam.ClosedShapeInnerObjects;
            foreach (CloseShapeTool item in closedShapeInnerObjects)
            {
                list.AddRange(GetLeadPoints(item) ?? []);
            }
            List<CloseShapeTool> markingShapes = camShapeTool.CAMShapeParam.MarkingShapes;
            foreach (CloseShapeTool closeShape in markingShapes)
            {
                list.AddRange(GetLeadPoints(closeShape) ?? []);
            }
            List<CloseShapeTool> openShapes = camShapeTool.CAMShapeParam.OpenShapes;
            foreach (CloseShapeTool otherCloseShape in openShapes)
            {
                list.AddRange(GetLeadPoints(otherCloseShape) ?? []);
            }
            return list;
        }

        public IReadOnlyList<LeadPoint>? GetLeadPoints(CloseShapeTool? closeShape)
        {
            if (closeShape == null)
            {
                return null;
            }
            List<LeadPoint> list = [];
            LeadPoint? leadPoint = FindLeadPoint(closeShape);
            if (leadPoint != null)
            {
                list.Add(leadPoint);
            }
            if (closeShape.TopBevelCloseShape != null)
            {
                LeadPoint? leadPointByCloseShapeID = FindLeadPointByCloseShapeID(closeShape.TopBevelCloseShape, BevelCuttingType.Top);
                if (leadPointByCloseShapeID != null)
                {
                    list.Add(leadPointByCloseShapeID);
                }
            }
            if (closeShape.BottomBevelCloseShape != null)
            {
                LeadPoint? otherLeadPointByCloseShapeID = FindLeadPointByCloseShapeID(closeShape.BottomBevelCloseShape, BevelCuttingType.Bottom);
                if (otherLeadPointByCloseShapeID != null)
                {
                    list.Add(otherLeadPointByCloseShapeID);
                }
            }
            return list;
        }

        public void SetGeometryNull()
        {
            _toolPathGeometryDrawingObjects = null;
        }

        private static void AttachToContour(LeadPoint leadPoint)
        {
            if (leadPoint is (CloseShapeLeadPoint or MarkingShapeLeadPoint) and not GroupedCommonCutLeadPoint)
            {
                CloseShapeTool closeShape = leadPoint.OriginalDrawObject as CloseShapeTool
                    ?? throw new LeadPointFailedException();
                closeShape.LeadPoint = leadPoint;
                if (leadPoint is OuterCloseShapeLeadPoint && leadPoint.CamShape != null)
                {
                    leadPoint.RequireCamShape().InvalidateOverlayGeometry();
                }
            }
            if (leadPoint is AutoOrderedCommonCutCloseShapeLeadPoint)
            {
                CloseShapeTool closeShape = leadPoint.OriginalDrawObject as CloseShapeTool
                    ?? throw new LeadPointFailedException();
                closeShape.LeadPoint = leadPoint;
                leadPoint.RequireCamShape().InvalidateOverlayGeometry();
            }
            if (leadPoint is BevelCloseShapeLeadPoint or LastCutCloseShapeLeadPoint or MicroJointCloseShapeLeadPoint or CutEdgeNotCutEdgeCloseShapeLeadPoint or OuterCloseShapeLeadPoint)
            {
                CloseShapeTool originalCloseShape = leadPoint.OriginalDrawObject as CloseShapeTool
                    ?? throw new InvalidOperationException("A close-shape lead point must reference a closed shape.");
                if (leadPoint is BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint)
                {
                    LeadHelper.SetBevelShapesOperationMode(bevelCloseShapeLeadPoint, bevelCloseShapeLeadPoint.OriginalSideCloseShape, CommonEnums.EOperationMode.MicroJoint);
                }
                else if (leadPoint is OuterCloseShapeLeadPoint outerCloseShapeLeadPoint && leadPoint.LeadPointType == CommonEnums.LeadPointType.TransitBevelLeadpoint)
                {
                    LeadHelper.SetOuterShapesOperationMode(outerCloseShapeLeadPoint, originalCloseShape, CommonEnums.EOperationMode.MicroJoint);
                }
                originalCloseShape.LeadPoint = leadPoint;
                leadPoint.CamShape?.InvalidateOverlayGeometry();
            }
        }

        public LeadPoint GetleadPointFromDictionary(LeadPoint leadPoint)
        {
            ArgumentNullException.ThrowIfNull(leadPoint);
            return !ApplicationInfo.ApplicationMode.Equals(CommonEnums.EApplicationMode.PipeCam)
                || !_originalDrawingObjects.TryGetValue(leadPoint.RequireOriginalDrawObject().Id, out LeadPoint? value)
                ? leadPoint
                : value is BevelCloseShapeLeadPoint or CutEdgeNotCutEdgeCloseShapeLeadPoint
                ? value
                : leadPoint;
        }

        private static void DetachFromContour(LeadPoint leadPoint)
        {
            if (leadPoint is (CloseShapeLeadPoint or MarkingShapeLeadPoint) and not GroupedCommonCutLeadPoint)
            {
                CloseShapeTool closeShape = leadPoint.OriginalDrawObject as CloseShapeTool
                    ?? throw new LeadPointFailedException();
                closeShape.LeadPoint = null;
                if (leadPoint is OuterCloseShapeLeadPoint && leadPoint.CamShape != null)
                {
                    leadPoint.RequireCamShape().InvalidateOverlayGeometry();
                }
            }
            if (leadPoint is AutoOrderedCommonCutCloseShapeLeadPoint)
            {
                CloseShapeTool closeShape = leadPoint.OriginalDrawObject as CloseShapeTool
                    ?? throw new LeadPointFailedException();
                closeShape.LeadPoint = null;
                leadPoint.RequireCamShape().InvalidateOverlayGeometry();
            }
            if (leadPoint is BevelCloseShapeLeadPoint or LastCutCloseShapeLeadPoint or MicroJointCloseShapeLeadPoint or CutEdgeNotCutEdgeCloseShapeLeadPoint or OuterCloseShapeLeadPoint)
            {
                CloseShapeTool originalCloseShape = leadPoint.OriginalDrawObject as CloseShapeTool
                    ?? throw new InvalidOperationException("A close-shape lead point must reference a closed shape.");
                if (leadPoint is BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint)
                {
                    LeadHelper.SetBevelShapesOperationMode(bevelCloseShapeLeadPoint, bevelCloseShapeLeadPoint.OriginalSideCloseShape, CommonEnums.EOperationMode.Cutting);
                }
                else if (leadPoint is OuterCloseShapeLeadPoint outerCloseShapeLeadPoint)
                {
                    LeadHelper.SetOuterShapesOperationMode(outerCloseShapeLeadPoint, originalCloseShape, CommonEnums.EOperationMode.MicroJoint);
                }
                originalCloseShape.LeadPoint = null;
                leadPoint.RequireCamShape().InvalidateOverlayGeometry();
            }
        }

        public void GenerateToolPathAsPerSequence()
        {
            CamCanvas camCanvas = ParentCamCanvas
                ?? throw new InvalidOperationException("The tool path is not attached to a CAM canvas.");
            if (!camCanvas.GetCamShapes().Any())
            {
                return;
            }
            IEnumerable<CAMShapeTool> camShapes = camCanvas.GetCamShapes();
            foreach (CAMShapeTool item in camShapes)
            {
                if (item.NeedToPreviewBevel)
                {
                    BevelOffset.CurrentCanvas ??= camCanvas;
                    _ = BevelOffset.ApplyBevelOffset(item, recordUndo: true, resolveLoops: true);
                }
            }
            List<LeadPoint>? list = LeadHelper.GenerateToolPathInParentToChildOrder(camCanvas.GetCamShapes(), camCanvas);
            if (list != null)
            {
                LeadHelper.MergeIntoToolPath(this, list, camCanvas.ConfigurationSettings);
            }
            camCanvas.MarkToolPathCurrent();
        }

        private bool IsBevelSideVisible(BevelCuttingType bevelCuttingType)
        {
            CamCanvas? camCanvas = ParentCamCanvas;
            return camCanvas != null && bevelCuttingType switch
            {
                BevelCuttingType.Side => camCanvas.ConfigurationSettings.ShowBevelSideObjects,
                BevelCuttingType.Top => camCanvas.ConfigurationSettings.ShowBevelTopObjects,
                BevelCuttingType.Bottom => camCanvas.ConfigurationSettings.ShowBevelBottomObjects,
                _ => false,
            };
        }

        [OnDeserialized]
        private void OnDeserialized(StreamingContext streamingContext)
        {
            _originalDrawingObjects ??= [];
            _originalDrawingObjectsEx ??= [];
        }

        private int IndexOfLeadPoint(LeadPoint firstLeadPoint)
        {
            if (firstLeadPoint != null && firstLeadPoint.OriginalDrawObject != null)
            {
                string id = firstLeadPoint.RequireOriginalDrawObject().Id;
                if (_originalDrawingObjectsEx.TryGetValue(id, out List<LeadPoint>? list))
                {
                    for (int i = 0; i < list.Count; i++)
                    {
                        LeadPoint leadPoint = list[i];
                        if (leadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint
                            && firstLeadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint otherCutEdgeNotCutEdgeCloseShapeLeadPoint
                            && cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints.Count > 0
                            && otherCutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints.Count > 0)
                        {
                            CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint = cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints[0];
                            CutEdgeNotCutEdgeLeadPoint otherCutEdgeNotCutEdgeLeadPoint = otherCutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints[0];
                            IDrawObject drawObject = cutEdgeNotCutEdgeLeadPoint.DrawObjects.First();
                            IDrawObject otherDrawObject = otherCutEdgeNotCutEdgeLeadPoint.DrawObjects.First();
                            IDrawObject thirdDrawObject = cutEdgeNotCutEdgeLeadPoint.DrawObjects.Last();
                            IDrawObject fourthDrawObject = otherCutEdgeNotCutEdgeLeadPoint.DrawObjects.Last();
                            if (drawObject.Id == otherDrawObject.Id || thirdDrawObject.Id == fourthDrawObject.Id)
                            {
                                return i;
                            }
                        }
                        else if (leadPoint.LiPointOnShape.EqualsInPrecision4(firstLeadPoint.LiPointOnShape))
                        {
                            return i;
                        }
                    }
                }
            }
            return -1;
        }

        private void AddToContourIndex(LeadPoint firstLeadPoint, LeadPoint? secondLeadPoint = null)
        {
            string id = firstLeadPoint.RequireOriginalDrawObject().Id;
            if (_originalDrawingObjectsEx.ContainsKey(id))
            {
                int num = -1;
                if (secondLeadPoint == null)
                {
                    num = IndexOfLeadPoint(firstLeadPoint);
                }
                else if (secondLeadPoint is not MarkingShapeLeadPoint)
                {
                    num = IndexOfLeadPoint(firstLeadPoint);
                }
                if (num > -1)
                {
                    _originalDrawingObjectsEx[id][num] = firstLeadPoint;
                }
                else
                {
                    _originalDrawingObjectsEx[id].Add(firstLeadPoint);
                }
            }
            else
            {
                _originalDrawingObjectsEx[id] = [firstLeadPoint];
            }
        }

        private void MergeBevelIntoContourIndex(LeadPoint firstLeadPoint, LeadPoint? secondLeadPoint = null)
        {
            string id = firstLeadPoint.RequireOriginalDrawObject().Id;
            if (_originalDrawingObjectsEx.ContainsKey(id))
            {
                int num = (secondLeadPoint != null) ? IndexOfLeadPoint(firstLeadPoint) : IndexOfLeadPoint(firstLeadPoint);
                if (num > -1)
                {
                    if (ApplicationInfo.ApplicationMode.Equals(CommonEnums.EApplicationMode.PipeCam))
                    {
                        if (_originalDrawingObjectsEx[id][num] is BevelCloseShapeLeadPoint)
                        {
                            BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint = _originalDrawingObjectsEx[id][num].Clone() as BevelCloseShapeLeadPoint
                                ?? throw new LeadPointFailedException();
                            BevelCloseShapeLeadPoint otherBevelCloseShapeLeadPoint = firstLeadPoint as BevelCloseShapeLeadPoint
                                ?? throw new LeadPointFailedException();
                            bevelCloseShapeLeadPoint.BevelLeadPoints.AddRange(otherBevelCloseShapeLeadPoint.BevelLeadPoints);
                            _originalDrawingObjectsEx[id][num] = bevelCloseShapeLeadPoint;
                        }
                        else if (_originalDrawingObjectsEx[id][num] is CutEdgeNotCutEdgeCloseShapeLeadPoint)
                        {
                            CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint = _originalDrawingObjectsEx[id][num].Clone() as CutEdgeNotCutEdgeCloseShapeLeadPoint
                                ?? throw new LeadPointFailedException();
                            CutEdgeNotCutEdgeCloseShapeLeadPoint otherCutEdgeNotCutEdgeCloseShapeLeadPoint = firstLeadPoint as CutEdgeNotCutEdgeCloseShapeLeadPoint
                                ?? throw new LeadPointFailedException();
                            cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints.AddRange(otherCutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints);
                            _originalDrawingObjectsEx[id][num] = cutEdgeNotCutEdgeCloseShapeLeadPoint;
                        }
                        else
                        {
                            _originalDrawingObjectsEx[id][num] = firstLeadPoint;
                        }
                    }
                    else
                    {
                        _originalDrawingObjectsEx[id][num] = firstLeadPoint;
                    }
                }
                else
                {
                    _originalDrawingObjectsEx[id].Add(firstLeadPoint);
                }
            }
            else
            {
                _originalDrawingObjectsEx[id] = [firstLeadPoint];
            }
        }

        private void RemoveFromContourIndex(LeadPoint leadPoint)
        {
            string id = leadPoint.RequireOriginalDrawObject().Id;
            if (!_originalDrawingObjectsEx.TryGetValue(id, out List<LeadPoint>? value))
            {
                return;
            }
            int num = IndexOfLeadPoint(leadPoint);
            if (num > -1)
            {
                value.RemoveAt(num);
                if (_originalDrawingObjectsEx[id].Count == 0)
                {
                    _ = _originalDrawingObjectsEx.Remove(id);
                }
            }
        }

        internal void RegenerateToolPath(CommonEnums.CuttingPathStragtegyMode cuttingPathStragtegyMode)
        {
            CamCanvas camCanvas = ParentCamCanvas
                ?? throw new InvalidOperationException("The tool path is not attached to a CAM canvas.");
            if (!camCanvas.GetCamShapes().Any())
            {
                return;
            }
            IEnumerable<CAMShapeTool> camShapes = camCanvas.GetCamShapes();
            foreach (CAMShapeTool item in camShapes)
            {
                if (item.NeedToPreviewBevel)
                {
                    BevelOffset.CurrentCanvas ??= camCanvas;
                    _ = BevelOffset.ApplyBevelOffset(item, recordUndo: true, resolveLoops: true);
                }
            }
            List<LeadPoint>? list = LeadHelper.GenerateToolPathAsPerCuttingPathStrategy(camCanvas.GetCamShapes(), camCanvas, cuttingPathStragtegyMode);
            if (list != null)
            {
                LeadHelper.MergeIntoToolPath(this, list, camCanvas.ConfigurationSettings);
            }
            camCanvas.MarkToolPathCurrent();
        }

        private void MarkRemnantLayerDirty(LeadPoint leadPoint)
        {
            if (leadPoint is RemnantLeadPoint && ParentCamCanvas != null)
            {
                ParentCamCanvas.DataModel.ActiveLayer.IsDirty = true;
            }
        }

    }
}
