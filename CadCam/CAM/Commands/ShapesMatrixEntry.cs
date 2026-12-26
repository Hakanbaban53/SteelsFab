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

        public ShapesMatrixEntry(UnitPoint allotedCenterPoint, List<string> reflectedLineIds, CloseShapeTool closeShapeTool1, CAMShapeTool camshapeTool1, CommonCutType commonCutType1, List<string>? intesectedEdgesIds)
        {
            ShapesMatrixEntry shapesMatrixEntry = this;
            AllotedCenterPoint = allotedCenterPoint;
            AssociatedCamShape = camshapeTool1;
            ArgumentNullException.ThrowIfNull(closeShapeTool1);
            CloseShapeTool closeShapeTool = (CloseShapeTool)closeShapeTool1.Clone();
            closeShapeTool.Id = closeShapeTool1.Id;
            for (int i = 0; i < closeShapeTool1.CloseShapeParam.DrawingObjects.Count; i++)
            {
                closeShapeTool.CloseShapeParam.DrawingObjects[i].Id = closeShapeTool1.CloseShapeParam.DrawingObjects[i].Id;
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
            list = [.. list.Where(drawObject2 => !ReflectedLineIds.Contains(drawObject2.Id))];
            AllEdges = [.. list.Select(drawObject3 => new Edge(drawObject3))];
            ArgumentNullException.ThrowIfNull(camshapeTool1);
            CommonDrawObjs.AddRange(camshapeTool1.CAMShapeParam.CommonCutObjects);
            CommonCutType = commonCutType1;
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
