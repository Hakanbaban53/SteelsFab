using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using ProtoBuf;

namespace SteelsCAM.CadCam.UndoRedo
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    public class UndoRedoMirror : IUndoRedoBase
    {
        [CompilerGenerated]
        private sealed class Class2211
        {
            public IModel imodel_0;
        }

        [CompilerGenerated]
        private sealed class Class2212
        {
            private sealed class Class2213
            {
                public Class2212 class2212_0;

                public Class2211 class2211_0;

                public string string_0;

                public bool method_0(IDrawObject idrawObject_0)
                {
                    if (!(idrawObject_0 is CAMShapeTool))
                    {
                        return idrawObject_0.Id.Equals(string_0, StringComparison.InvariantCultureIgnoreCase);
                    }
                    return (idrawObject_0 as CAMShapeTool).UniqueID.Equals(string_0, StringComparison.InvariantCultureIgnoreCase);
                }
            }

            public Class2211 class2211_0;

            public List<IDrawObject> list_0;

            public void method_0(string string_0)
            {
                Class2211 class2211_0 = this.class2211_0;
                IDrawObject drawObject = this.class2211_0.imodel_0.DrawingObjects.Find((IDrawObject idrawObject_0) => (!(idrawObject_0 is CAMShapeTool)) ? idrawObject_0.Id.Equals(string_0, StringComparison.InvariantCultureIgnoreCase) : (idrawObject_0 as CAMShapeTool).UniqueID.Equals(string_0, StringComparison.InvariantCultureIgnoreCase));
                if (drawObject != null)
                {
                    list_0.Add(drawObject);
                }
            }
        }

        [CompilerGenerated]
        private sealed class Class2214
        {
            public IModel imodel_0;
        }

        [CompilerGenerated]
        private sealed class Class2215
        {
            private sealed class Class2216
            {
                public Class2215 class2215_0;

                public Class2214 class2214_0;

                public string string_0;

                public bool method_0(IDrawObject idrawObject_0)
                {
                    if (!(idrawObject_0 is CAMShapeTool))
                    {
                        return idrawObject_0.Id.Equals(string_0, StringComparison.InvariantCultureIgnoreCase);
                    }
                    return (idrawObject_0 as CAMShapeTool).UniqueID.Equals(string_0, StringComparison.InvariantCultureIgnoreCase);
                }
            }

            public Class2214 class2214_0;

            public List<IDrawObject> list_0;

            public void method_0(string string_0)
            {
                Class2214 class2214_0 = this.class2214_0;
                IDrawObject drawObject = this.class2214_0.imodel_0.DrawingObjects.Find((IDrawObject idrawObject_0) => (!(idrawObject_0 is CAMShapeTool)) ? idrawObject_0.Id.Equals(string_0, StringComparison.InvariantCultureIgnoreCase) : (idrawObject_0 as CAMShapeTool).UniqueID.Equals(string_0, StringComparison.InvariantCultureIgnoreCase));
                if (drawObject != null)
                {
                    list_0.Add(drawObject);
                }
            }
        }

        [ProtoMember(1, AsReference = true)]
        private readonly List<string> _drawObjectsIds;

        [ProtoMember(2)]
        private readonly CommonEnums.eFlipType _flipType;

        public UndoRedoMirror(IEnumerable<string> ienumerable_0, CommonEnums.eFlipType eFlipType_0)
        {
            _drawObjectsIds = ienumerable_0.ToList();
            _flipType = eFlipType_0;
        }

        public bool DoUndo(ICanvas canvas)
        {
            return method_0(canvas.DataModel);
        }

        public bool DoRedo(ICanvas canvas)
        {
            return method_1(canvas.DataModel);
        }

        private bool method_0(IModel imodel_0)
        {
            if (_drawObjectsIds.Count > 0)
            {
                List<IDrawObject> list_0 = new();
                _drawObjectsIds.ForEach((string string_0) =>
                {
                    IDrawObject drawObject = imodel_0.DrawingObjects.Find((IDrawObject idrawObject_0) => (!(idrawObject_0 is CAMShapeTool)) ? idrawObject_0.Id.Equals(string_0, StringComparison.InvariantCultureIgnoreCase) : (idrawObject_0 as CAMShapeTool).UniqueID.Equals(string_0, StringComparison.InvariantCultureIgnoreCase));
                    if (drawObject != null)
                    {
                        list_0.Add(drawObject);
                    }
                });
                if (list_0.Count > 0)
                {
                    if (list_0[0] is CAMShapeTool)
                    {
                        CanvasCommandHelper.FlipSelectedCAMShapes(list_0, _flipType);
                        list_0.ForEach((IDrawObject idrawObject_0) =>
                        {
                            idrawObject_0.UpdateInRTree();
                        });
                        imodel_0.UpdateRTree();
                    }
                    else
                    {
                        CanvasCommandHelper.HandleFlipForCAD(list_0, _flipType);
                    }
                    return true;
                }
            }
            return false;
        }

        private bool method_1(IModel imodel_0)
        {
            if (_drawObjectsIds.Count > 0)
            {
                List<IDrawObject> list_0 = new();
                _drawObjectsIds.ForEach((string string_0) =>
                {
                    IDrawObject drawObject = imodel_0.DrawingObjects.Find((IDrawObject idrawObject_0) => (!(idrawObject_0 is CAMShapeTool)) ? idrawObject_0.Id.Equals(string_0, StringComparison.InvariantCultureIgnoreCase) : (idrawObject_0 as CAMShapeTool).UniqueID.Equals(string_0, StringComparison.InvariantCultureIgnoreCase));
                    if (drawObject != null)
                    {
                        list_0.Add(drawObject);
                    }
                });
                if (list_0.Count > 0)
                {
                    if (list_0[0] is CAMShapeTool)
                    {
                        CanvasCommandHelper.FlipSelectedCAMShapes(list_0, _flipType);
                        list_0.ForEach((IDrawObject idrawObject_0) =>
                        {
                            idrawObject_0.UpdateInRTree();
                        });
                        imodel_0.UpdateRTree();
                    }
                    else
                    {
                        CanvasCommandHelper.HandleFlipForCAD(list_0, _flipType);
                    }
                    return true;
                }
            }
            return false;
        }

    }
}
