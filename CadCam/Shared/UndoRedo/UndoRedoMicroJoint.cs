using System;
using System.Collections.Generic;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.Canvases;
using ProtoBuf;

namespace SteelsCAM.CadCam.UndoRedo
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    public class UndoRedoMicroJoint(string string_0, string string_1, List<IDrawObject> list_0, List<IDrawObject> list_1) : IUndoRedoBase
    {
        [ProtoMember(1)]
        private readonly string _camShapeUniqeId = string_0;

        [ProtoMember(2)]
        private readonly string _closeShapeId = string_1;

        [ProtoMember(3, AsReference = true)]
        private readonly List<IDrawObject> mWorking = list_0;

        [ProtoMember(4, AsReference = true)]
        private readonly List<IDrawObject> mClone = list_1;

        [ProtoMember(5, AsReference = true)]
        private readonly List<IDrawObject> mUpdated = list_0.CloneWithSameId();

        public bool DoUndo(ICanvas canvas)
        {
            if (mWorking != null && mClone != null)
            {
                mWorking.Clear();
                mWorking.AddRange(mClone);
                method_0(canvas);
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
                method_0(canvas);
                return true;
            }
            return false;
        }

        private void method_0(ICanvas icanvas_0)
        {
            if (icanvas_0 is CamCanvas wpfcamCanvas_)
            {
                ShapeFinder.smethod_23(wpfcamCanvas_, _camShapeUniqeId)?.CAMShapeParam.SetDirty(isDirty: true);
            }
        }
    }
}
