using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using SteelsCAM.Data.Storage;

namespace SteelsCAM.CadCam
{
    public class CCAImportExport : Interface0
    {
        [CompilerGenerated]
        private CancellationToken cancellationToken_0;

        public CancellationToken CancellationToken_0
        {
            [CompilerGenerated]
            get
            {
                return cancellationToken_0;
            }
            [CompilerGenerated]
            set
            {
                cancellationToken_0 = value;
            }
        }

        public bool Save(List<IDrawObject> lstObjects, string FileName)
        {
            try
            {
                AtomicUserFile.Replace(FileName, output => ProtobufDrawingFile.Write(output, lstObjects));
                return true;
            }
            catch (Exception error)
            {
                ExceptionHelper.LogError(error);
                return false;
            }
        }

        public List<IDrawObject> Open(string FileName)
        {
            List<IDrawObject> result = null;
            if (!File.Exists(FileName))
            {
                return result;
            }
            result = SerializationHelper.ProtoDeserialize<List<IDrawObject>>(FileName);
            result?.ForEach((IDrawObject idrawObject_0) =>
            {
                idrawObject_0.IsSelected = false;
            });
            return result;
        }

        internal List<IDrawObject> OpenDrawing(string path)
        {
            try
            {
                using FileStream input = File.OpenRead(path);
                List<IDrawObject> shapes = NativeDrawingFile.Read(input, CancellationToken_0);
                foreach (IDrawObject shape in shapes)
                {
                    shape.IsSelected = false;
                }

                return shapes;
            }
            catch (InvalidDataException)
            {
                return Open(path);
            }
        }

        public List<IDrawObject> Open(string[] FileName)
        {
            throw new Exception("The method or operation is not implemented.");
        }

        public bool SaveCamShapes(List<CAMShapeTool> list_0, string string_0)
        {
            return SerializationHelper.ProtoSerialize(list_0, string_0);
        }

        public List<CAMShapeTool> OpenCamShapes(string string_0)
        {
            List<CAMShapeTool> list = SerializationHelper.ProtoDeserialize<List<CAMShapeTool>>(string_0);
            list?.ForEach((CAMShapeTool camshapeTool_0) =>
            {
                camshapeTool_0.IsSelected = false;
            });
            return list;
        }

    }
}
