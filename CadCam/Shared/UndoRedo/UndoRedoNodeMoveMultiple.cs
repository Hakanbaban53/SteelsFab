using SteelsCAM.CadCam.Shared.ImportExport;
using SteelsCAM.CadCam.Shared.Core;
using ProtoBuf;

namespace SteelsCAM.CadCam.Shared.UndoRedo
{
    [ProtoContract(SkipConstructor = true)]
    internal class UndoRedoNodeMoveMultiple(IDrawObject drawingObject, IShapeParameter originalShapeParameter, IShapeParameter movedShapeParameter) : IUndoRedoBase
    {
        [ProtoMember(1, AsReference = true)]
        [LegacyName("_DrawingObject")]
        private IDrawObject DrawingObject { get; set; } = drawingObject;

        [ProtoMember(2, AsReference = true)]
        [LegacyName("_OriginalShapeParameter")]
        private IShapeParameter OriginalShapeParameter { get; set; } = originalShapeParameter.CloneParameter();

        [ProtoMember(3, AsReference = true)]
        [LegacyName("_MovedShapeParameter")]
        private IShapeParameter MovedShapeParameter { get; set; } = movedShapeParameter.CloneParameter();

        public bool DoUndo(ICanvas canvas)
        {
            return Method0();
        }

        public bool DoRedo(ICanvas canvas)
        {
            return Method_1();
        }

        private bool Method0()
        {
            if (OriginalShapeParameter != null)
            {
                DrawingObject.ShapeParam = OriginalShapeParameter.CloneParameter();
                DrawingObject.UpdateInRTreeDirect();
                return true;
            }
            return false;
        }

        private bool Method_1()
        {
            if (MovedShapeParameter != null)
            {
                DrawingObject.ShapeParam = MovedShapeParameter.CloneParameter();
                DrawingObject.UpdateInRTreeDirect();
                return true;
            }
            return false;
        }
    }
}
