using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.ShapeHelpers;

namespace SteelsCAM.CadCam.Command
{
    public class ShapesMatrixEntry
    {
        public List<Edge> AllEdges;
        [CompilerGenerated]
        private UnitPoint unitPoint_0;

        [field: CompilerGenerated]
        public string Id
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public int Level
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public CommonCutType CommonCutType
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public CAMShapeTool AssociatedCamShape
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public UnitPoint AllotedCenterPoint
        {
            [CompilerGenerated]
            get => unitPoint_0; [CompilerGenerated]
            set => unitPoint_0 = value;
        }

        [field: CompilerGenerated]
        public CloseShapeTool AssociatedCloseShape
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public List<string> ReflectedLineIds
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public List<string> IntesectedEdgesIds
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public IEnumerable<Edge> AvailableEdges => AllEdges.Where(edge_0 => !edge_0.IsAdded);

        [field: CompilerGenerated]
        public List<IDrawObject> CommonDrawObjs
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public ShapesMatrixEntry(UnitPoint unitPoint_1, List<string> list_3, CloseShapeTool closeShapeTool_1, CAMShapeTool camshapeTool_1, CommonCutType commonCutType_1, List<string> list_4)
        {
            ShapesMatrixEntry shapesMatrixEntry_0 = this;
            AllotedCenterPoint = unitPoint_1;
            AssociatedCamShape = camshapeTool_1;
            CloseShapeTool closeShapeTool = closeShapeTool_1.Clone() as CloseShapeTool;
            closeShapeTool.Id = closeShapeTool_1.Id;
            for (int i = 0; i < closeShapeTool_1.CloseShapeParam.DrawingObjects.Count; i++)
            {
                closeShapeTool.CloseShapeParam.DrawingObjects[i].Id = closeShapeTool_1.CloseShapeParam.DrawingObjects[i].Id;
            }
            closeShapeTool.CloseShapeParam.DrawingObjects = ShapeHelper.ConvertShapesToLinesAndCurves(closeShapeTool.CloseShapeParam.DrawingObjects);
            AssociatedCloseShape = closeShapeTool;
            ReflectedLineIds = list_3;
            Id = Guid.NewGuid().ToString();
            AllEdges = [];
            List<IDrawObject> list = [.. closeShapeTool.CloseShapeParam.DrawingObjects];
            CommonDrawObjs = [];
            if (list_4 != null)
            {
                list = [.. list.Where(idrawObject_0 => !list_4.Contains(idrawObject_0.Id))];
                IntesectedEdgesIds = list_4;
            }
            list = [.. list.Where(idrawObject_0 => !ReflectedLineIds.Contains(idrawObject_0.Id))];
            AllEdges = [.. list.Select(idrawObject_0 => new Edge(idrawObject_0))];
            CommonDrawObjs.AddRange(camshapeTool_1.CAMShapeParam.CommonCutObjects);
            CommonCutType = commonCutType_1;
        }

        public void AddCommonDrawObjId(string string_1)
        {
            int num = AllEdges.FindIndex(edge_0 => edge_0.DrawObject.Id.Equals(string_1));
            if (num > -1)
            {
                AllEdges.RemoveAt(num);
                IDrawObject item = AssociatedCloseShape.CloseShapeParam.DrawingObjects.Single(idrawObject_0 => idrawObject_0.Id.Equals(string_1));
                CommonDrawObjs.Add(item);
            }
        }
    }
}
