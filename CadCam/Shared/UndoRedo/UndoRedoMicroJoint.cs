using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Collections.Generic;
using ProtoBuf;

namespace SteelsFab.CadCam.Shared.UndoRedo
{
    [ProtoContract(SkipConstructor = true)]
    internal class UndoRedoMicroJoint(string uniqueID, string closeShapeId, List<IDrawObject> drawObjects, List<IDrawObject> clonedShapes) : IUndoRedoBase
    {
        [ProtoMember(1)]
        private readonly string _camShapeUniqeId = uniqueID;

        [ProtoMember(2)]
        internal readonly string _closeShapeId = closeShapeId;

        [ProtoMember(3, AsReference = true)]
        private readonly List<IDrawObject> mWorking = drawObjects;

        [ProtoMember(4, AsReference = true)]
        private readonly List<IDrawObject> mClone = clonedShapes;

        [ProtoMember(5, AsReference = true)]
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
            if (canvas is CamCanvas camCanvas2)
            {
                ShapeFinder.FindShapeByUniqueId(camCanvas2, _camShapeUniqeId)?.CAMShapeParam.SetDirty(isDirty: true);
            }
        }
    }
}
