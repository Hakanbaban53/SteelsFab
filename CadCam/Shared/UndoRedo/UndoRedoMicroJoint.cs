using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Collections.Generic;

namespace SteelsFab.CadCam.Shared.UndoRedo
{
    internal class UndoRedoMicroJoint(string uniqueID, string closeShapeId, List<IDrawObject> drawObjects, List<IDrawObject> clonedShapes) : IUndoRedoBase
    {
        private readonly string _camShapeUniqeId = uniqueID;

        internal readonly string _closeShapeId = closeShapeId;

        private readonly List<IDrawObject> mWorking = drawObjects;

        private readonly List<IDrawObject> mClone = clonedShapes;

        private readonly List<IDrawObject> mUpdated = drawObjects.CloneWithSameId();

        public bool DoUndo(ICanvas canvas)
        {
            if (mWorking != null && mClone != null)
            {
                mWorking.Clear();
                mWorking.AddRange(mClone);
                MarkShapeDirty(canvas);
                return true;
            }
            return false;
        }

        public bool DoRedo(ICanvas canvas)
        {
            if (mWorking != null && mClone != null)
            {
                mWorking.Clear();
                mWorking.AddRange(mUpdated);
                MarkShapeDirty(canvas);
                return true;
            }
            return false;
        }

        private void MarkShapeDirty(ICanvas canvas)
        {
            if (canvas is CamCanvas camCanvas)
            {
                ShapeFinder.FindShapeByUniqueId(camCanvas, _camShapeUniqeId)?.CAMShapeParam.SetDirty(isDirty: true);
            }
        }
    }
}
