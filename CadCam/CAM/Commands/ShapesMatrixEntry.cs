using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using System.Linq;
using SteelsFab.CadCam.CAM.Parts;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class ShapesMatrixEntry
    {
        public List<Edge> AllEdges;
        private UnitPoint unitPoint;

        public string Id { get; set; }

        public int Level { get; set; }

        public CommonCutType CommonCutType { get; set; }

        public CAMShapeTool AssociatedCamShape { get; set; }

        public UnitPoint AllotedCenterPoint
        {
            get => unitPoint;
            set => unitPoint = value;
        }

        public CloseShapeTool AssociatedCloseShape { get; set; }

        public List<string> ReflectedLineIds { get; set; }

        public List<string>? IntesectedEdgesIds { get; set; }

        public IEnumerable<Edge> AvailableEdges => AllEdges.Where(edge => !edge.IsAdded);

        public List<IDrawObject> CommonDrawObjs { get; set; }

        public ShapesMatrixEntry(UnitPoint allotedCenterPoint, List<string> reflectedLineIds, CloseShapeTool otherCloseShapeTool, CAMShapeTool camShapeTool, CommonCutType commonCutType, List<string>? intesectedEdgesIds)
        {
            ShapesMatrixEntry shapesMatrixEntry = this;
            AllotedCenterPoint = allotedCenterPoint;
            AssociatedCamShape = camShapeTool;
            ArgumentNullException.ThrowIfNull(otherCloseShapeTool);
            CloseShapeTool closeShapeTool = (CloseShapeTool)otherCloseShapeTool.Clone();
            closeShapeTool.Id = otherCloseShapeTool.Id;
            for (int i = 0; i < otherCloseShapeTool.CloseShapeParam.DrawingObjects.Count; i++)
            {
                closeShapeTool.CloseShapeParam.DrawingObjects[i].Id = otherCloseShapeTool.CloseShapeParam.DrawingObjects[i].Id;
            }
            closeShapeTool.CloseShapeParam.DrawingObjects = ShapeHelper.ConvertShapesToLinesAndCurves(closeShapeTool.CloseShapeParam.DrawingObjects);
            AssociatedCloseShape = closeShapeTool;
            ReflectedLineIds = reflectedLineIds;
            Id = Guid.NewGuid().ToString();
            AllEdges = [];
            List<IDrawObject> list = [.. closeShapeTool.CloseShapeParam.DrawingObjects];
            CommonDrawObjs = [];
            if (intesectedEdgesIds != null)
            {
                list = [.. list.Where(drawObject => !intesectedEdgesIds.Contains(drawObject.Id))];
                IntesectedEdgesIds = intesectedEdgesIds;
            }
            list = [.. list.Where(otherDrawObject => !ReflectedLineIds.Contains(otherDrawObject.Id))];
            AllEdges = [.. list.Select(secondDrawObject => new Edge(secondDrawObject))];
            ArgumentNullException.ThrowIfNull(camShapeTool);
            CommonDrawObjs.AddRange(camShapeTool.CAMShapeParam.CommonCutObjects);
            CommonCutType = commonCutType;
        }

        public void AddCommonDrawObjId(string drawObjectId)
        {
            int num = AllEdges.FindIndex(edge => edge.DrawObject.Id.Equals(drawObjectId, StringComparison.Ordinal));
            if (num > -1)
            {
                AllEdges.RemoveAt(num);
                IDrawObject item = AssociatedCloseShape.CloseShapeParam.DrawingObjects.Single(drawObject => drawObject.Id.Equals(drawObjectId, StringComparison.Ordinal));
                CommonDrawObjs.Add(item);
            }
        }
    }
}
