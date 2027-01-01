using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.ImportExport;
using SteelsFab.Data;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using SteelsFab.Data.Storage;

namespace SteelsFab.CadCam.Shared.Core
{
    internal class CCAImportExport : IDrawingFileFormat
    {
        public CancellationToken CancellationToken { get; set; }

        public bool Save(List<IDrawObject> lstObjects, string FileName)
        {
            try
            {
                AtomicUserFile.Replace(FileName, output => DrawingJson.SerializeDetached(output, lstObjects));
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
            return File.Exists(FileName) ? OpenDrawing(FileName) : [];
        }

        internal List<IDrawObject> OpenDrawing(string path)
        {
            using FileStream input = File.OpenRead(path);
            List<IDrawObject> shapes = NativeDrawingFile.Read(input, CancellationToken);
            foreach (IDrawObject shape in shapes)
            {
                shape.IsSelected = false;
            }
            return shapes;
        }

        public List<IDrawObject> Open(string[] FileName)
        {
            throw new NotSupportedException("The method or operation is not supported.");
        }

        public static bool SaveCamShapes(List<CAMShapeTool> shapes, string path)
        {
            return SerializationHelper.JsonSerialize(shapes, path);
        }

        public static List<CAMShapeTool>? OpenCamShapes(string path)
        {
            List<CAMShapeTool>? list = SerializationHelper.JsonDeserialize<List<CAMShapeTool>>(path);
            list?.ForEach(shape =>
            {
                shape.IsSelected = false;
            });
            return list;
        }

    }
}
