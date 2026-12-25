using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.ImportExport;
using SteelsFab.Data;
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using SteelsFab.Data.Storage;

namespace SteelsFab.CadCam.Shared.Core
{
    internal class CCAImportExport : IDrawingFileFormat
    {
        [field: CompilerGenerated]
        public CancellationToken CancellationToken_0
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public bool Save(List<IDrawObject> lstObjects, string FileName)
        {
            try
            {
                AtomicUserFile.Replace(FileName, output => ProtobufDrawingFile.Write(output, lstObjects));
                return true;
            }
            catch (Exception error) when (ErrorPolicy.IsRecoverable(error))
            {
                ExceptionHelper.LogError(error);
                return false;
            }
        }

        public List<IDrawObject> Open(string FileName)
        {
            List<IDrawObject> result = [];
            if (!File.Exists(FileName))
            {
                return result;
            }
            result = SerializationHelper.ProtoDeserialize<List<IDrawObject>>(FileName) ?? [];
            result.ForEach(idrawObject_0 =>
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
            throw new NotSupportedException("The method or operation is not supported.");
        }

        public static bool SaveCamShapes(List<CAMShapeTool> list0, string string0)
        {
            return SerializationHelper.ProtoSerialize(list0, string0);
        }

        public static List<CAMShapeTool>? OpenCamShapes(string string0)
        {
            List<CAMShapeTool>? list = SerializationHelper.ProtoDeserialize<List<CAMShapeTool>>(string0);
            list?.ForEach(camshapeTool_0 =>
            {
                camshapeTool_0.IsSelected = false;
            });
            return list;
        }

    }
}
