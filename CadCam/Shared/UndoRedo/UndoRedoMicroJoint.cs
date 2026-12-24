using SteelsCAM.CadCam.CAM.Canvases;
using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using ProtoBuf;

namespace SteelsCAM.CadCam.Shared.UndoRedo
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    internal class UndoRedoMicroJoint(string string0, string string1, List<IDrawObject> list0, List<IDrawObject> list1) : IUndoRedoBase
    {
        [ProtoMember(1)]
        private readonly string _camShapeUniqeId = string0;

        [ProtoMember(2)]
        internal readonly string _closeShapeId = string1;

        [ProtoMember(3, AsReference = true)]
        private readonly List<IDrawObject> mWorking = list0;

        [ProtoMember(4, AsReference = true)]
        private readonly List<IDrawObject> mClone = list1;

        [ProtoMember(5, AsReference = true)]
        private readonly List<IDrawObject> mUpdated = list0.CloneWithSameId();

        public bool DoUndo(ICanvas canvas)
        {
            if (mWorking != null && mClone != null)
            {
                mWorking.Clear();
                mWorking.AddRange(mClone);
                Method0(canvas);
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
                Method0(canvas);
                return true;
            }
            return false;
        }

        private void Method0(ICanvas icanvas_0)
        {
            if (icanvas_0 is CamCanvas wpfcamCanvas_)
            {
                ShapeFinder.Smethod23(wpfcamCanvas_, _camShapeUniqeId)?.CAMShapeParam.SetDirty(isDirty: true);
            }
        }
    }
}
