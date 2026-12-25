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
        private UnitPoint unitPoint_0;

        public string Id { get; set; }

        public int Level { get; set; }

        public CommonCutType CommonCutType { get; set; }

        public CAMShapeTool AssociatedCamShape { get; set; }

        public UnitPoint AllotedCenterPoint
        {
            get => unitPoint_0;
            set => unitPoint_0 = value;
        }

        public CloseShapeTool AssociatedCloseShape { get; set; }

        public List<string> ReflectedLineIds { get; set; }

        public List<string>? IntesectedEdgesIds { get; set; }

        public IEnumerable<Edge> AvailableEdges => AllEdges.Where(edge_0 => !edge_0.IsAdded);

        public List<IDrawObject> CommonDrawObjs { get; set; }

        public ShapesMatrixEntry(UnitPoint unitPoint1, List<string> list3, CloseShapeTool closeShapeTool1, CAMShapeTool camshapeTool1, CommonCutType commonCutType1, List<string>? list4)
        {
            ShapesMatrixEntry shapesMatrixEntry_0 = this;
            AllotedCenterPoint = unitPoint1;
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
            ReflectedLineIds = list3;
            Id = Guid.NewGuid().ToString();
            AllEdges = [];
            List<IDrawObject> list = [.. closeShapeTool.CloseShapeParam.DrawingObjects];
            CommonDrawObjs = [];
            if (list4 != null)
            {
                list = [.. list.Where(idrawObject_0 => !list4.Contains(idrawObject_0.Id))];
                IntesectedEdgesIds = list4;
            }
            list = [.. list.Where(idrawObject_0 => !ReflectedLineIds.Contains(idrawObject_0.Id))];
            AllEdges = [.. list.Select(idrawObject_0 => new Edge(idrawObject_0))];
            ArgumentNullException.ThrowIfNull(camshapeTool1);
            CommonDrawObjs.AddRange(camshapeTool1.CAMShapeParam.CommonCutObjects);
            CommonCutType = commonCutType1;
        }

        public void AddCommonDrawObjId(string string1)
        {
            int num = AllEdges.FindIndex(edge_0 => edge_0.DrawObject.Id.Equals(string1, StringComparison.Ordinal));
            if (num > -1)
            {
                AllEdges.RemoveAt(num);
                IDrawObject item = AssociatedCloseShape.CloseShapeParam.DrawingObjects.Single(idrawObject_0 => idrawObject_0.Id.Equals(string1, StringComparison.Ordinal));
                CommonDrawObjs.Add(item);
            }
        }
    }
}
