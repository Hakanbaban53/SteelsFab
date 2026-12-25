using SteelsFab.CadCam.Shared.UndoRedo;
using System.Collections.Generic;

namespace SteelsFab.CadCam.Shared.Core
{
    internal interface ICanvasLayer
    {
        bool IsDirty { get; set; }

        string Id { get; }

        string Name { get; }

        CommonEnums.CanvasLayers Type { get; }

        IEnumerable<IDrawObject> Objects { get; }

        bool Enabled { get; set; }

        bool Visible { get; }

        bool IsSelectionDirty { get; set; }

        LayerGeometryBase? LayerGeometry { get; set; }

        List<IDrawObject> GuideObjects { get; }

        HashSet<IDrawObject> SelectedObjects { get; }

        RTree RTree { get; }

        void AddGuideObject(IDrawObject guideObject);

        void DeleteGuideObject(IDrawObject guideObject);

        void Insert(int index, IDrawObject drawObject);

        void RemoveAt(int index);

        void AddObject(IDrawObject drawobject);

        void AddObject(IReadOnlyList<IDrawObject>? lstDrawObject);

        void DeleteObject(IDrawObject? drawobject);

        void DeleteObjects(IEnumerable<IDrawObject>? drawobjects);

        void DeleteSelectedObjects(UndoRedoBuffer undoRedoBuffer);

        void DeleteAll();

        void ClearRTree();

        void ClearSelectedObjects();

        void SuspendRTreeUpdate();

        void ResumeRTreeUpdate();
    }
}
