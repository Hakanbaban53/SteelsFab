using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using netDxf;
using netDxf.Entities;
using netDxf.Header;
using SteelsCAM.CadCam.ShapeHelpers;
using DXFLibrary = SteelsCAM.CadCam.Shared.DXFLibrary;

namespace SteelsCAM.CadCam
{
    public sealed class CadDrawing
    {
        private readonly DxfDocument document;
        private readonly bool legacy;
        private readonly Dictionary<EntityObject, IDrawObject> nativeShapes = [];
        private readonly Stack<(EntityObject[] Entities, bool Added, int Before, int After)> undo = new();
        private readonly Stack<(EntityObject[] Entities, bool Added, int Before, int After)> redo = new();
        private int revision;
        private int nextRevision;
        private int savedRevision;

        public CadDrawing() : this(new DxfDocument(DxfVersion.AutoCad2000), legacy: true) { }
        private CadDrawing(DxfDocument document, bool legacy = false)
        {
            this.document = document;
            this.legacy = legacy;
        }

        public IEnumerable<EntityObject> Entities => document.Entities.All;
        public bool IsDirty => revision != savedRevision;
        public bool CanUndo => undo.Count != 0;
        public bool CanRedo => redo.Count != 0;

        public static CadDrawing Read(Stream stream, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            ArgumentNullException.ThrowIfNull(stream);
            long start = stream.Position;
            DxfVersion version = DxfDocument.CheckDxfFileVersion(stream, out bool binary);
            stream.Position = start;
            if (!binary && version < DxfVersion.AutoCad2000)
            {
                return new CadDrawing(ReadLegacy(stream, cancellationToken), legacy: true);
            }

            DxfDocument document = DxfDocument.Load(stream) ?? throw new InvalidDataException("Could not read the DXF drawing.");
            cancellationToken.ThrowIfCancellationRequested();
            return new CadDrawing(document);
        }

        public static CadDrawing ReadFile(Stream stream, string name, CancellationToken cancellationToken = default)
        {
            if (!Path.GetExtension(name).Equals(".cca", StringComparison.OrdinalIgnoreCase))
            {
                return Read(stream, cancellationToken);
            }

            CadDrawing drawing = new(new DxfDocument(DxfVersion.AutoCad2000));
            foreach (IDrawObject source in NativeDrawingFile.Read(stream, cancellationToken))
            {
                cancellationToken.ThrowIfCancellationRequested();
                if (source == null)
                {
                    throw new InvalidDataException("The CCA drawing contains an empty shape.");
                }

                EntityObject geometry = source.ToDxf();
                drawing.document.AddEntity(geometry);
                drawing.nativeShapes.Add(geometry, source);
            }
            return drawing;
        }

        public bool Save(string path)
        {
            if (Path.GetExtension(path).Equals(".cca", StringComparison.OrdinalIgnoreCase))
            {
                HashSet<EntityObject> current = [.. document.Entities.All];
                List<IDrawObject> native = [.. nativeShapes.Where(pair => current.Contains(pair.Key)).Select(pair => pair.Value)];
                (EntityObject Entity, IDrawObject Shape)[] added = [.. document.Entities.All.Where(entity => !nativeShapes.ContainsKey(entity)).Select(entity => (Entity: entity, Shape: IDrawObject.FromDxf(entity)))];
                native.AddRange(added.Select(pair => pair.Shape));
                NativeDrawingFile.Save(path, native);
                foreach ((EntityObject Entity, IDrawObject Shape) pair in added)
                {
                    nativeShapes.Add(pair.Entity, pair.Shape);
                }
            }
            else if (legacy)
            {
                DXFLibrary.Document r12 = DXFLibrary.Writer.CreateR12Document();
                foreach (EntityObject entity in document.Entities.All)
                {
                    r12.Add(DxfGeometry.ToR12(entity));
                }

                DxfExportCompatibility.SaveR12(r12, path);
            }
            else if (!DxfExportCompatibility.Save(document, path))
            {
                return false;
            }

            savedRevision = revision;
            return true;
        }

        public bool Draw(CommonEnums.eShape tool, UnitPoint first, UnitPoint second)
        {
            if (!double.IsFinite(first.X) || !double.IsFinite(first.Y) || !double.IsFinite(second.X)
                || !double.IsFinite(second.Y) || first.IsEqual(second))
            {
                return false;
            }

            EntityObject? entity = tool switch
            {
                CommonEnums.eShape.Line => DxfGeometry.CreateLine(first, second),
                CommonEnums.eShape.Circle => DxfGeometry.CreateCircle(first, PointHelper.Distance(first, second)),
                CommonEnums.eShape.Rectangle when first.X != second.X && first.Y != second.Y =>
                    new Polyline2D([ DxfGeometry.ToVector(first), new(second.X, first.Y),
                        DxfGeometry.ToVector(second), new(first.X, second.Y) ], true),
                CommonEnums.eShape.Arc => throw new NotImplementedException(),
                CommonEnums.eShape.Ellipse => throw new NotImplementedException(),
                CommonEnums.eShape.PolyLine => throw new NotImplementedException(),
                CommonEnums.eShape.Polygon => throw new NotImplementedException(),
                CommonEnums.eShape.Text => throw new NotImplementedException(),
                CommonEnums.eShape.ClosedShape => throw new NotImplementedException(),
                CommonEnums.eShape.LeadInLeadOut => throw new NotImplementedException(),
                CommonEnums.eShape.CAMShape => throw new NotImplementedException(),
                CommonEnums.eShape.CuttingTool => throw new NotImplementedException(),
                CommonEnums.eShape.Arc2 => throw new NotImplementedException(),
                CommonEnums.eShape.Arc3 => throw new NotImplementedException(),
                CommonEnums.eShape.BezierCurve => throw new NotImplementedException(),
                CommonEnums.eShape.PolyBezierCurve => throw new NotImplementedException(),
                CommonEnums.eShape.Remnant => throw new NotImplementedException(),
                CommonEnums.eShape.Curve => throw new NotImplementedException(),
                CommonEnums.eShape.Dimension => throw new NotImplementedException(),
                CommonEnums.eShape.Insert => throw new NotImplementedException(),
                CommonEnums.eShape.Spline => throw new NotImplementedException(),
                CommonEnums.eShape.MText => throw new NotImplementedException(),
                CommonEnums.eShape.RectangleUsingHeightWidth => throw new NotImplementedException(),
                CommonEnums.eShape.RectangleUsingStartPointEndPoint => throw new NotImplementedException(),
                CommonEnums.eShape.LineUsingInputDialog => throw new NotImplementedException(),
                CommonEnums.eShape.CircleUsingInputDialog => throw new NotImplementedException(),
                CommonEnums.eShape.PolygonUsingInputDialog => throw new NotImplementedException(),
                CommonEnums.eShape.EllipseUsingInputDialog => throw new NotImplementedException(),
                CommonEnums.eShape.ErrorTool => throw new NotImplementedException(),
                CommonEnums.eShape.Point => throw new NotImplementedException(),
                CommonEnums.eShape.Oval => throw new NotImplementedException(),
                CommonEnums.eShape.RadiusSlot => throw new NotImplementedException(),
                CommonEnums.eShape.CommonCutGuide => throw new NotImplementedException(),
                CommonEnums.eShape.CommonCutLeadGuide => throw new NotImplementedException(),
                CommonEnums.eShape.CommonCutLeadDirectionGuide => throw new NotImplementedException(),
                CommonEnums.eShape.JoinTool => throw new NotImplementedException(),
                CommonEnums.eShape.Square => throw new NotImplementedException(),
                CommonEnums.eShape.EquilateralTriangle => throw new NotImplementedException(),
                CommonEnums.eShape.Triangle => throw new NotImplementedException(),
                CommonEnums.eShape.IrregularShape => throw new NotImplementedException(),
                CommonEnums.eShape.Image => throw new NotImplementedException(),
                CommonEnums.eShape.TextMark => throw new NotImplementedException(),
                _ => null
            };
            if (entity == null)
            {
                return false;
            }

            SetCuttingColor(entity);
            document.AddEntity(entity);
            Record([entity], added: true);
            return true;
        }

        public static CadDrawing CreateStandardPart(StandardPartLibHelper.PartLibShape template, CommonEnums.eMeasurementUnit unit)
        {
            ArgumentNullException.ThrowIfNull(template);
            CadDrawing drawing = new();
            foreach (StandardPartLibHelper.PartContour contour in StandardPartLibHelper.Evaluate(template))
            {
                UnitPoint[] points = contour.Points;
                EntityObject entity = contour.Kind switch
                {
                    CommonEnums.eShape.Line => DxfGeometry.CreateLine(points[0], points[1]),
                    CommonEnums.eShape.Circle => DxfGeometry.CreateCircle(points[0], contour.Radius),
                    CommonEnums.eShape.Arc => DxfGeometry.CreateArc(points[0], contour.Radius, contour.StartAngle, contour.EndAngle),
                    CommonEnums.eShape.Arc3 => CreateArc(points, unit),
                    CommonEnums.eShape.Rectangle => new Polyline2D(points.Select(DxfGeometry.ToVector), true),
                    CommonEnums.eShape.PolyLine => new Polyline2D(points.Take(points.Length - 1).Select(DxfGeometry.ToVector), true),
                    CommonEnums.eShape.Ellipse => throw new NotImplementedException(),
                    CommonEnums.eShape.Polygon => throw new NotImplementedException(),
                    CommonEnums.eShape.Text => throw new NotImplementedException(),
                    CommonEnums.eShape.ClosedShape => throw new NotImplementedException(),
                    CommonEnums.eShape.LeadInLeadOut => throw new NotImplementedException(),
                    CommonEnums.eShape.CAMShape => throw new NotImplementedException(),
                    CommonEnums.eShape.CuttingTool => throw new NotImplementedException(),
                    CommonEnums.eShape.Arc2 => throw new NotImplementedException(),
                    CommonEnums.eShape.BezierCurve => throw new NotImplementedException(),
                    CommonEnums.eShape.PolyBezierCurve => throw new NotImplementedException(),
                    CommonEnums.eShape.Remnant => throw new NotImplementedException(),
                    CommonEnums.eShape.Curve => throw new NotImplementedException(),
                    CommonEnums.eShape.Dimension => throw new NotImplementedException(),
                    CommonEnums.eShape.Insert => throw new NotImplementedException(),
                    CommonEnums.eShape.Spline => throw new NotImplementedException(),
                    CommonEnums.eShape.MText => throw new NotImplementedException(),
                    CommonEnums.eShape.RectangleUsingHeightWidth => throw new NotImplementedException(),
                    CommonEnums.eShape.RectangleUsingStartPointEndPoint => throw new NotImplementedException(),
                    CommonEnums.eShape.LineUsingInputDialog => throw new NotImplementedException(),
                    CommonEnums.eShape.CircleUsingInputDialog => throw new NotImplementedException(),
                    CommonEnums.eShape.PolygonUsingInputDialog => throw new NotImplementedException(),
                    CommonEnums.eShape.EllipseUsingInputDialog => throw new NotImplementedException(),
                    CommonEnums.eShape.ErrorTool => throw new NotImplementedException(),
                    CommonEnums.eShape.Point => throw new NotImplementedException(),
                    CommonEnums.eShape.Oval => throw new NotImplementedException(),
                    CommonEnums.eShape.RadiusSlot => throw new NotImplementedException(),
                    CommonEnums.eShape.CommonCutGuide => throw new NotImplementedException(),
                    CommonEnums.eShape.CommonCutLeadGuide => throw new NotImplementedException(),
                    CommonEnums.eShape.CommonCutLeadDirectionGuide => throw new NotImplementedException(),
                    CommonEnums.eShape.JoinTool => throw new NotImplementedException(),
                    CommonEnums.eShape.Square => throw new NotImplementedException(),
                    CommonEnums.eShape.EquilateralTriangle => throw new NotImplementedException(),
                    CommonEnums.eShape.Triangle => throw new NotImplementedException(),
                    CommonEnums.eShape.IrregularShape => throw new NotImplementedException(),
                    CommonEnums.eShape.Image => throw new NotImplementedException(),
                    CommonEnums.eShape.TextMark => throw new NotImplementedException(),
                    _ => throw new InvalidDataException("Unexpected standard part geometry.")
                };
                SetCuttingColor(entity);
                drawing.document.AddEntity(entity);
            }
            return drawing;

            static Arc CreateArc(UnitPoint[] points, CommonEnums.eMeasurementUnit unit)
            {
                UnitPoint center = ArcHelper.GetCenterPointFrom3Points(points[0], points[1], points[2],
                    unit == CommonEnums.eMeasurementUnit.INCH ? ConversionHelper.GetFactorForMeasurementUnitConversion(CommonEnums.eMeasurementUnit.MM) : 1);
                if (center.IsEmpty || center.IsNaN || center.IsNull)
                {
                    throw new InvalidDataException("The standard part arc points are collinear.");
                }

                double start = ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(center, points[0], 0));
                double end = ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(center, points[2], 0));
                if (HitUtil.GetDirection(points) == CommonEnums.eRotationDirection.CW)
                {
                    (start, end) = (end, start);
                }

                return DxfGeometry.CreateArc(center, PointHelper.Distance(center, points[0]), start, end);
            }
        }

        internal void InsertStandardPart(CadDrawing part, UnitPoint offset)
        {
            EntityObject[] entities = [.. part.Entities.Select(entity => (EntityObject)entity.Clone())];
            foreach (EntityObject entity in entities)
            {
                entity.TransformBy(Matrix3.Identity, new Vector3(offset.XWhole, offset.YWhole, 0));
            }

            Apply(entities, add: true);
            Record(entities, added: true);
        }

        private static void SetCuttingColor(EntityObject entity)
        {
            entity.Color = new AciColor(new OperationInfo(CommonEnums.eOperationMode.Cutting).ToColorCode());
        }

        public bool Delete(EntityObject entity)
        {
            if (entity == null || !document.Entities.Remove(entity))
            {
                return false;
            }

            Record([entity], added: false);
            return true;
        }

        public void Undo()
        {
            if (!undo.TryPop(out (EntityObject[] Entities, bool Added, int Before, int After) edit))
            {
                return;
            }

            Apply(edit.Entities, !edit.Added);
            revision = edit.Before;
            redo.Push(edit);
        }

        public void Redo()
        {
            if (!redo.TryPop(out (EntityObject[] Entities, bool Added, int Before, int After) edit))
            {
                return;
            }

            Apply(edit.Entities, edit.Added);
            revision = edit.After;
            undo.Push(edit);
        }

        private void Record(EntityObject[] entities, bool added)
        {
            int revisionAfter = ++nextRevision;
            undo.Push((entities, added, revision, revisionAfter));
            revision = revisionAfter;
            redo.Clear();
        }

        private void Apply(EntityObject[] entities, bool add)
        {
            foreach (EntityObject entity in entities)
            {
                if (add)
                {
                    document.AddEntity(entity);
                }
                else
                {
                    _ = document.Entities.Remove(entity);
                }
            }
        }

        private static DxfDocument ReadLegacy(Stream stream, CancellationToken token)
        {
            DXFLibrary.Document imported = DXFLibrary.Reader.Read(stream, token);
            DxfDocument document = new(DxfVersion.AutoCad2000);
            foreach (DXFLibrary.Entity source in imported.Entities.GetChildren())
            {
                token.ThrowIfCancellationRequested();
                (EntityObject Entity, short Color) converted = source switch
                {
                    DXFLibrary.Line line => (DxfGeometry.CreateLine(new UnitPoint(line.StartX, line.StartY),
                        new UnitPoint(line.EndX, line.EndY)), line.Color),
                    DXFLibrary.Circle circle => (DxfGeometry.CreateCircle(DxfGeometry.ReadCenter(circle.X, circle.Y,
                        circle.ExtrusionX, circle.ExtrusionY, circle.ExtrusionZ), circle.Radius), circle.Color),
                    DXFLibrary.Arc arc => (ReadArc(arc), arc.Color),
                    DXFLibrary.Point point => (new Point(new Vector2(point.X, point.Y))
                    {
                        Normal = new Vector3(point.ExtrusionX, point.ExtrusionY, point.ExtrusionZ)
                    }, point.Color),
                    DXFLibrary.PolyLine polyline => (ReadPolyline(polyline.Vertices, polyline.PolyLineFlag,
                        polyline.ExtrusionX, polyline.ExtrusionY, polyline.ExtrusionZ), polyline.Color),
                    DXFLibrary.LWPolyLine polyline => (ReadPolyline(polyline.Vertices, polyline.PolyLineFlag,
                        polyline.ExtrusionX, polyline.ExtrusionY, polyline.ExtrusionZ), polyline.Color),
                    DXFLibrary.UnsupportedEntity unsupported => throw unsupported.ImportError(),
                    _ => throw new InvalidDataException($"DXF entity {source.GetType().Name} is unavailable in the legacy importer.")
                };
                converted.Entity.Color = AciColor.FromCadIndex(Math.Clamp(converted.Color, (short)0, (short)256));
                converted.Entity.SetDxfComment(source.Comment);
                document.AddEntity(converted.Entity);
            }
            return document;

            static Arc ReadArc(DXFLibrary.Arc arc)
            {
                (UnitPoint center, double first, double last) = DxfGeometry.ReadArc(arc);
                return DxfGeometry.CreateArc(center, arc.Radius, first, last);
            }

            static Polyline2D ReadPolyline(IEnumerable<DXFLibrary.Vertex> vertices, int flags, double nx, double ny, double nz)
            {
                Polyline2D polyline = new(vertices.Select(v => new Polyline2DVertex(v.X, v.Y,
                    double.IsNaN(v.Bulge) ? 0 : v.Bulge)), (flags & 1) != 0);
                if (nx != 0 || ny != 0 || nz != 0)
                {
                    polyline.Normal = new Vector3(nx, ny, nz);
                }

                return polyline;
            }
        }
    }
}
