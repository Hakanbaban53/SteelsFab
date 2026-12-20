using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.Localization;

namespace SteelsCAM.CadCam
{
    internal sealed class GCodeImport : Interface0
    {
        public CancellationToken CancellationToken_0 { get; set; }

        public List<IDrawObject> Open(string path)
        {
            EssiSimulationJob program = GCodeProgram.ReadFile(path, File.ReadAllText(path));
            if (!program.IsGCode)
            {
                return new ESSIImportExport { CancellationToken_0 = CancellationToken_0 }.Open(path);
            }

            List<IDrawObject> shapes = [];
            double scale = CommonConstants.CurrentMeasurementUnit == CommonEnums.eMeasurementUnit.MM ? 1 : 1 / 25.4;
            foreach (EssiSimulationContour contour in program.Contours)
            {
                CancellationToken_0.ThrowIfCancellationRequested();
                if (contour.ProgramMotion == ProgramMotionKind.Rapid || (program.IsAjan && contour.ProgramMotion == ProgramMotionKind.Feed))
                {
                    continue;
                }

                foreach (EssiSimulationMove move in contour.Moves)
                {
                    UnitPoint start = move.Start * scale;
                    UnitPoint end = move.End * scale;
                    IDrawObject shape;
                    if (move.Center is not { } center)
                    {
                        shape = LineTool.GetLine(new LineParameter(start, end));
                    }
                    else
                    {
                        shape = move.IsCircle
                            ? ShapeFactory.CreateShape(CommonEnums.eShape.Circle, new CircleParameter(center * scale, move.Radius * scale))
                            : CurveTool.GetCurve(new CurveParameter(center * scale, move.Radius * scale, start, end,
                            move.CounterClockwise ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW));
                    }

                    if (contour.IsMarking)
                    {
                        shape.OperationMode.Mode = CommonEnums.eOperationMode.Marking;
                    }

                    shapes.Add(shape);
                }
            }
            return shapes.Count == 0 ? throw new InvalidDataException(LocalizedText.Get("Program.UnknownFormat")) : shapes;
        }

        public List<IDrawObject> Open(string[] files)
        {
            throw new NotSupportedException();
        }

        public bool Save(List<IDrawObject> objects, string path)
        {
            throw new NotSupportedException(LocalizedText.Get("Program.ExportFromCam"));
        }
    }
}
