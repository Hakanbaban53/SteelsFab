using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Controls.RulerControl;
using SteelsFab.CadCam.Shared.ImportExport;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using netDxf;
using netDxf.Header;
using netDxf.Units;
using SteelsFab.CadCam.Shared.DXFLibrary;

using SteelsFab.Data;
using SteelsFab.Localization;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.Shared.Core
{
    internal class DXFImportExportExtended : IDrawingFileFormat
    {
        private readonly CommonEnums.EMeasurementUnit? projectUnit;

        public DXFImportExportExtended()
        {
        }

        internal DXFImportExportExtended(CommonEnums.EMeasurementUnit projectUnit)
        {
            this.projectUnit = projectUnit;
        }

        internal DrawingUnits ProjectDrawingUnits =>
            (projectUnit ?? Configuration.GetConfiguration().MeasurementUnit) == CommonEnums.EMeasurementUnit.INCH
                ? DrawingUnits.Inches : DrawingUnits.Millimeters;

        [field: CompilerGenerated]
        public CancellationToken CancellationToken_0
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public static bool SaveOld(IReadOnlyList<IDrawObject>? list0, string? string0)
        {
            if (list0 == null || string0 == null)
            {
                return false;
            }

            try
            {
                if (list0.Any(ContainsSpline))
                {
                    return false;
                }

                string path = string0.EndsWith(".dxf", StringComparison.OrdinalIgnoreCase) ? string0[..^3] + "DXF" : string0 + ".DXF";
                Document document = Writer.CreateR12Document();
                foreach (IDrawObject item in list0)
                {
                    if (item is OvalTool ovalTool)
                    {
                        ovalTool.GetAllDXFEntity().ForEach(document.Add);
                        continue;
                    }
                    document.Add(item.GetDXFEntity());
                    if (item is DimensionTool)
                    {
                        document.Add(((DimensionTool)item).GetDXFBlock());
                    }
                    else if (item is InsertTool)
                    {
                        document.Add(((InsertTool)item).GetDXFBlock());
                    }
                }
                EnsureOutputDirectory(path);
                DxfExportCompatibility.SaveR12(document, path);
            }
            catch (Exception caught) when (ErrorPolicy.IsRecoverable(caught))
            {
                return false;
            }
            return true;
        }

        public bool Save(List<IDrawObject> lstObjects, string FileName)
        {
            ArgumentNullException.ThrowIfNull(lstObjects);
            ArgumentNullException.ThrowIfNull(FileName);
            if (lstObjects.Any(shape => shape is ContourErrorTool))
            {
                lstObjects = [.. lstObjects.Where(shape => shape is not ContourErrorTool)];
            }

            string path = FileName.EndsWith(".dxf", StringComparison.OrdinalIgnoreCase) ? FileName : FileName + ".DXF";
            bool unicodeText = lstObjects.Any(HasUnicodeText);
            return !unicodeText && ProjectDrawingUnits == DrawingUnits.Millimeters && !lstObjects.Any(RequiresModernDxf)
                ? SaveInOldFormat(lstObjects, path)
                : SaveModernDxf(lstObjects, path, unicodeText);
        }

        private static bool HasUnicodeText(IDrawObject shape)
        {
            return shape switch
            {
                TextTool text => !string.IsNullOrEmpty(text.TextParam.Text) && !System.Text.Ascii.IsValid(text.TextParam.Text),
                MTextTool text => !string.IsNullOrEmpty(text.MTextParam.Text) && !System.Text.Ascii.IsValid(text.MTextParam.Text),
                CompositeDimensionTool dimension => (dimension.DxfDimensionTextOverride is { } value && !System.Text.Ascii.IsValid(value)) ||
                    dimension.DimensionParameter.DimensionObjects?.Any(HasUnicodeText) == true,
                InsertTool insert => insert.InsertParam.InsertObjects.Any(HasUnicodeText),
                _ => false
            };
        }

        internal static string? GetSplineSaveNotice(string path, IEnumerable<IDrawObject> shapes)
        {
            return string.Equals(Path.GetExtension(path), ".dxf", StringComparison.OrdinalIgnoreCase) && shapes.Any(ContainsSpline)
                ? LocalizedText.Get("DxfExport.SplineVersionNotice")
                : null;
        }

        private static bool ContainsSpline(IDrawObject shape)
        {
            return shape is SplineTool || (shape is InsertTool insert && insert.InsertParam.InsertObjects.Any(ContainsSpline));
        }

        private static bool RequiresModernDxf(IDrawObject shape)
        {
            return shape.DxfEntityColor?.Rgb != null || shape.DxfLayerPattern != null || shape.DxfDisplayPattern != null ||
            (shape.DxfLayerColor is { } layerColor && layerColor != new DxfColor(DxfColor.DefaultIndex)) ||
            shape.EffectiveProductionRole != ProductionRole.Unspecified || shape.DxfLayerLocked || shape.IsDxfHidden ||
            shape.DxfLayerName is { Length: > 0 } and not Layer.DefaultLayer ||
            shape.ObjectType is CommonEnums.EShape.Spline or CommonEnums.EShape.JoinTool or
                CommonEnums.EShape.Ellipse or CommonEnums.EShape.Dimension or CommonEnums.EShape.MText ||
            (shape is InsertTool insert && (shape.DxfEntityColor is { Index: not DxfColor.ByLayer } ||
                insert.InsertParam.InsertObjects.Any(child => child is InsertTool || RequiresModernDxf(child))));
        }

        public static bool SaveInOldFormat(IReadOnlyList<IDrawObject>? list0, string? string0)
        {
            if (list0 == null || string0 == null)
            {
                return false;
            }

            try
            {
                if (list0.Any(ContainsSpline))
                {
                    return false;
                }

                Document document = Writer.CreateR12Document();
                bool flag = false;
                foreach (IDrawObject item in list0)
                {
                    if (item is OvalTool ovalTool)
                    {
                        ovalTool.GetAllDXFEntity().ForEach(document.Add);
                        continue;
                    }
                    Entity? entity = item.GetDXFEntity();
                    if (GetDxfExportColor(item, inBlock: false) is { } color)
                    {
                        entity?.AddReplace(62, color.Index);
                    }

                    document.Add(entity);
                    if (item is DimensionTool)
                    {
                        document.Add(((DimensionTool)item).GetDXFBlock());
                        if (!flag)
                        {
                            Smethod11(document);
                            flag = true;
                        }
                    }
                    else if (item is InsertTool)
                    {
                        document.Add(((InsertTool)item).GetDXFBlock());
                    }
                }
                EnsureOutputDirectory(string0);
                DxfExportCompatibility.SaveR12(document, string0);
            }
            catch (Exception exception_2) when (ErrorPolicy.IsRecoverable(exception_2))
            {
                ExceptionHelper.LogError(exception_2);
                return false;
            }
            return true;
        }

        private bool SaveModernDxf(List<IDrawObject> list_0, string string_0, bool unicodeText)
        {
            try
            {
                List<IDrawObject> layerObjects = [.. EnumerateLayerObjects(list_0)];
                bool needs2007 = unicodeText || layerObjects.Any(shape => shape.DxfEntityColor?.Rgb != null || shape.DxfLayerColor?.Rgb != null);
                DxfDocument dxfDocument = needs2007 ? new DxfDocument(DxfVersion.AutoCad2007) : new DxfDocument();
                dxfDocument.BuildDimensionBlocks = false;
                dxfDocument.DrawingVariables.InsUnits = ProjectDrawingUnits;
                dxfDocument.DrawingVariables.LtScale = 1;
                dxfDocument.Comments.Clear();
                dxfDocument.Comments.Add($"Created By {ProductIdentity.Name} Version {ProductIdentity.Version}");
                netDxf.Tables.Layer defaultLayer = dxfDocument.Layers[Layer.DefaultLayer];
                foreach (IDrawObject shape in layerObjects.Where(shape => shape.DxfLayerName == Layer.DefaultLayer && !shape.DxfUsesInsertLayer))
                {
                    defaultLayer.IsLocked |= shape.DxfLayerLocked;
                    defaultLayer.IsFrozen |= shape.DxfLayerFrozen;
                    defaultLayer.IsVisible &= !shape.DxfLayerOff;
                    if (shape.DxfLayerColor is { } color)
                    {
                        defaultLayer.Color = CreateAciColor(color);
                    }

                    if (shape.DxfLayerPattern is { } pattern)
                    {
                        defaultLayer.Linetype = CreateLinetype(pattern);
                    }
                }
                int num = 1;
                foreach (IDrawObject item in list_0)
                {
                    if (item is DimensionTool dimensionTool)
                    {
                        dxfDocument.AddEntity(ApplyDxfDisplay(dimensionTool, dimensionTool.GetNetDxfDimension("*D" + num)));
                        num++;
                    }
                    else if (item is CompositeDimensionTool dimensionToolV)
                    {
                        dxfDocument.AddEntity(ApplyDxfDisplay(dimensionToolV, dimensionToolV.GetNetDxfDimension("*D" + num)));
                        num++;
                    }
                    else
                    {
                        dxfDocument.AddEntity(GetNetDxfEntityWithDisplay(item));
                    }
                }
                EnsureOutputDirectory(string_0);
                return DxfExportCompatibility.Save(dxfDocument, string_0);
            }
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                ExceptionHelper.LogError(exception_);
                return false;
            }
        }

        private static void EnsureOutputDirectory(string path)
        {
            if (Path.GetDirectoryName(Path.GetFullPath(path)) is { } directory)
            {
                _ = Directory.CreateDirectory(directory);
            }
        }

        private static IEnumerable<IDrawObject> EnumerateLayerObjects(IEnumerable<IDrawObject> drawing)
        {
            foreach (IDrawObject shape in drawing)
            {
                yield return shape;
                if (shape is InsertTool insert)
                {
                    foreach (IDrawObject child in EnumerateLayerObjects(insert.InsertParam.InsertObjects))
                    {
                        yield return child;
                    }
                }
            }
        }

        internal static netDxf.Entities.EntityObject? GetNetDxfEntityWithDisplay(IDrawObject shape, bool inBlock = false)
        {
            return ApplyDxfDisplay(shape, shape.GetNetDXFEntity(), inBlock);
        }

        private static netDxf.Entities.EntityObject? ApplyDxfDisplay(IDrawObject shape, netDxf.Entities.EntityObject? entity, bool inBlock = false)
        {
            if (entity == null)
            {
                return null;
            }

            if (inBlock && shape.DxfUsesInsertLayer)
            {
                entity.Layer = netDxf.Tables.Layer.Default;
            }
            else if (!string.IsNullOrEmpty(shape.DxfLayerName))
            {
                entity.Layer = new netDxf.Tables.Layer(shape.DxfLayerName)
                {
                    IsLocked = shape.DxfLayerLocked,
                    IsFrozen = shape.DxfLayerFrozen,
                    IsVisible = !shape.DxfLayerOff
                };
                if (shape.DxfLayerColor is { } layerColor)
                {
                    entity.Layer.Color = CreateAciColor(layerColor);
                }

                if (shape.DxfLayerPattern is { } layerPattern)
                {
                    entity.Layer.Linetype = CreateLinetype(layerPattern);
                }
            }
            if (shape.DxfEntityLinetype is { } linetype)
            {
                entity.Linetype = linetype switch
                {
                    DxfLinePattern.ByLayer => netDxf.Tables.Linetype.ByLayer,
                    DxfLinePattern.ByBlock when inBlock => netDxf.Tables.Linetype.ByBlock,
                    _ => shape.DxfDisplayPattern is { } pattern ? CreateLinetype(pattern) : netDxf.Tables.Linetype.Continuous
                };
            }

            if (shape.DxfLinetypeScale is { } scale)
            {
                entity.LinetypeScale = scale;
            }

            if (GetDxfExportColor(shape, inBlock) is { } color)
            {
                entity.Color = CreateAciColor(color);
            }

            if (shape.DxfEntityHidden)
            {
                entity.IsVisible = false;
            }

            if (entity is netDxf.Entities.Dimension dimension && shape.DxfDimensionTextOverride is { } overrideText)
            {
                dimension.UserText = overrideText;
            }

            ProductionRole role = shape.EffectiveProductionRole;
            if (role != ProductionRole.Unspecified)
            {
                XData attributes = new(new netDxf.Tables.ApplicationRegistry(EntityDisplayAttributes.ProductionRoleApplication));
                attributes.XDataRecord.Add(new XDataRecord(XDataCode.Int16, (short)role));
                entity.XData.Add(attributes);
            }
            return entity;
        }

        private static netDxf.Tables.Linetype CreateLinetype(DxfLinePattern pattern)
        {
            return new(pattern.Name, pattern.Segments.Select(length => new netDxf.Tables.LinetypeSimpleSegment(length)));
        }

        private static AciColor CreateAciColor(DxfColor color)
        {
            return color.Rgb is { } rgb ? AciColor.FromTrueColor(rgb) : AciColor.FromCadIndex(color.Index);
        }

        private static DxfColor? GetDxfExportColor(IDrawObject shape, bool inBlock)
        {
            if (shape.DxfEntityColor is not { } source || shape.DxfDisplayColor is not { } effective)
            {
                return null;
            }

            // Operation edits made with the legacy commands still use the application's DXF color convention.
            return shape is not InsertTool && shape.ProductionRole == ProductionRole.Unspecified &&
                shape.OperationMode.Mode != OperationInfo.ToOperationMode(effective.Index)
                ? null
                : !inBlock && source.Index == DxfColor.ByBlock && source.Rgb == null && effective != new DxfColor(DxfColor.DefaultIndex)
                ? effective : source;
        }

        public List<IDrawObject> Open(string FileName)
        {
            return Open(FileName, reportInvalidFormat: true);
        }

        internal List<IDrawObject> Open(string FileName, bool reportInvalidFormat,
            Func<SteelsFab.CadCam.Shared.Graphics.Geometry.RectangleF, DrawingUnits, DrawingUnits?>? resolveMissingUnits = null)
        {
            List<IDrawObject> list = [];
            bool bool_ = false;
            using Reader reader = new();
            try
            {
                reader.Initialize(FileName, CancellationToken_0);
                if (!reader.ReadDxfContents())
                {
                    return reportInvalidFormat
                        ? throw new InvalidDataException(LocalizedText.Get("Messages.Input_String_Was_Not_In_Correct_Format"))
                        : [];
                }
                DrawingUnits sourceUnits = reader.D.header_0?.GetVariableValue("$INSUNITS") is short unit
                    ? (DrawingUnits)unit : DrawingUnits.Unitless;
                if (!Enum.IsDefined(sourceUnits))
                {
                    throw new InvalidDataException(LocalizedText.Get("DxfImport.InvalidUnits"));
                }

                if (!string.IsNullOrEmpty(reader.D.CreatedBy))
                {
                    if (reader.D.CreatedBy.StartsWith(Common.DXFCREATEDBY, StringComparison.OrdinalIgnoreCase)
                        && Version.TryParse(reader.D.CreatedBy[Common.DXFCREATEDBY.Length..], out Version? result)
                        && result < Common.DXFExportFirstpointVersion)
                    {
                        bool_ = true;
                    }
                }
                double globalLinetypeScale = reader.D.header_0?.GetVariableValue("$LTSCALE") is not string drawingScale ? 1 : Reader.TryReadDouble(drawingScale, out double factor) ? factor : double.NaN;
                LayerVisibility visibility = new(reader.D.Tables, globalLinetypeScale);
                Dictionary<IDrawObject, Dimension> dimensions = [];
                BlockExpansion? blockExpansion = null;
                foreach (Entity entity_0 in reader.D.Entities.GetChildren())
                {
                    if (entity_0 == null)
                    {
                        continue;
                    }
                    if (!CancellationToken_0.IsCancelled())
                    {
                        if (entity_0 is UnsupportedEntity unsupported)
                        {
                            throw unsupported.ImportError();
                        }

                        IDrawObject? drawObject = null;
                        switch (entity_0)
                        {
                            case Line line:
                                drawObject = DrawLineDXF(line);
                                break;
                            case Arc arc:
                                drawObject = DrawArcDXF(arc);
                                break;
                            case Circle circle:
                                drawObject = DrawCircleDXF(circle);
                                break;
                            case Ellipse ellipse:
                                drawObject = DrawEllipseDxf(ellipse);
                                break;
                            case PolyLine polyline:
                                foreach (IDrawObject item in DrawPolyLineDxf(polyline))
                                {
                                    item.IsSelected = false;
                                    visibility.Apply(polyline, item);
                                    list.Add(item);
                                }
                                break;
                            case LWPolyLine polyline:
                                List<IDrawObject> segments = Smethod2(DrawLWPolyLineDxfNew(polyline));
                                foreach (IDrawObject segment in segments)
                                {
                                    ApplyMarkingGroup(polyline.Comment, segment);
                                }
                                JointToolParameter joint = new();
                                joint.DrawingObjects.AddRange(segments);
                                drawObject = ShapeFactory.CreateShape(CommonEnums.EShape.JoinTool, joint);
                                ApplyMarkingGroup(polyline.Comment, drawObject);
                                break;
                            case Text text:
                                drawObject = DrawTextDxf(text, bool_);
                                break;
                            case SpLine spline:
                                drawObject = DrawSPLineDXF(spline);
                                break;
                            case Insert insert:
                                blockExpansion ??= new BlockExpansion(reader.D.Blocks, visibility, bool_, CancellationToken_0);
                                drawObject = blockExpansion.Expand(insert);
                                break;
                            case Dimension dimension:
                                drawObject = DrawDimensionDXF(dimension, reader.D.Blocks, reader.D.Tables, bool_);
                                if (drawObject != null)
                                {
                                    dimensions.Add(drawObject, dimension);
                                }
                                break;
                            case MText text:
                                drawObject = DrawMTextDxf(text, bool_);
                                break;
                            case Point point:
                                drawObject = DrawPointDXF(point);
                                break;
                            case SolidHatch hatch:
                                drawObject = ImportHatch(hatch);
                                break;
                            default:
                                break;
                        }
                        if (drawObject != null)
                        {
                            if (entity_0 is not Insert)
                            {
                                visibility.Apply(entity_0, drawObject);
                            }

                            drawObject.IsSelected = false;
                            if (drawObject.OperationMode.Mode is not CommonEnums.EOperationMode.Marking and not CommonEnums.EOperationMode.OpenShape and not CommonEnums.EOperationMode.Cutting)
                            {
                                drawObject.OperationMode.Mode = CommonEnums.EOperationMode.Cutting;
                            }
                            list.Add(drawObject);
                        }
                        continue;
                    }
                    return [];
                }
                DrawingUnits targetUnits = ProjectDrawingUnits;
                if (sourceUnits == DrawingUnits.Unitless && list.Count > 0 && resolveMissingUnits != null)
                {
                    DrawingUnits? resolved = resolveMissingUnits(RectangleHelper.GetBoundingRectangle(list), targetUnits);
                    if (resolved == null)
                    {
                        return [];
                    }

                    sourceUnits = resolved.Value;
                }
                CancellationToken_0.ThrowIfCancellationRequested();
                double scale = UnitHelper.ConversionFactor(sourceUnits, targetUnits);
                if (scale == 1)
                {
                    return list;
                }

                UnitPoint origin = new(0, 0);
                List<IDrawObject> scaled = ScaleCommand.ScaleShapes(list, origin, scale, scale);
                for (int index = 0; index < list.Count; index++)
                {
                    if (dimensions.TryGetValue(list[index], out Dimension? source))
                    {
                        scaled[index] = ScaleImportedDimension((CompositeDimensionTool)list[index], source, scale);
                    }
                }

                ScaleLinetypes(scaled, scale);
                CancellationToken_0.ThrowIfCancellationRequested();
                return scaled;
            }
            catch (OperationCanceledException) when (CancellationToken_0.IsCancellationRequested)
            {
                return [];
            }
        }

        private static void ScaleLinetypes(IEnumerable<IDrawObject> shapes, double scale)
        {
            foreach (IDrawObject shape in shapes)
            {
                if (shape.DxfLinetypeScale is { } current)
                {
                    shape.DxfLinetypeScale = current * scale;
                }

                if (shape is InsertTool insert)
                {
                    ScaleLinetypes(insert.InsertParam.InsertObjects, scale);
                }
                else if (shape is JoinTool join)
                {
                    ScaleLinetypes(join.JointToolParameter.DrawingObjects, scale);
                }
            }
        }

        private static IDrawObject ScaleImportedDimension(CompositeDimensionTool original, Dimension source, double scale)
        {
            if (!source.CanScaleLinearDimension)
            {
                throw new InvalidDataException(LocalizedText.Get("DxfImport.DimensionUnitChange"));
            }

            List<IDrawObject> picture = ScaleCommand.ScaleShapes(original.DimensionParameter.DimensionObjects ?? throw new UnreachableException("DimensionObjects has no value."), new UnitPoint(0, 0), scale, scale);
            UnitPoint first = Scale(source.FirstReferencePoint);
            UnitPoint second = Scale(source.SecondReferencePoint);
            TextTool[] labels = [.. picture.OfType<TextTool>()];
            if (source.UsesAutomaticText && labels.Length != 0)
            {
                if (labels.Length != 1)
                {
                    throw new InvalidDataException(LocalizedText.Get("DxfImport.DimensionUnitChange"));
                }

                TextTool label = labels[0];
                double length = source.DimensionType switch
                {
                    CommonEnums.DimensionType.Horizontal => Math.Abs(source.SecondReferencePoint.XWhole - source.FirstReferencePoint.XWhole),
                    CommonEnums.DimensionType.Vertical => Math.Abs(source.SecondReferencePoint.YWhole - source.FirstReferencePoint.YWhole),
                    CommonEnums.DimensionType.Diagonal
                        or CommonEnums.DimensionType.Align
                        or CommonEnums.DimensionType.Angular
                        or CommonEnums.DimensionType.Diameter
                        or CommonEnums.DimensionType.Radius => PointHelper.Distance(source.FirstReferencePoint, source.SecondReferencePoint),
                    _ => PointHelper.Distance(source.FirstReferencePoint, source.SecondReferencePoint)
                };
                TextParameter parameter = label.TextParam;
                string originalValue = parameter.Text ?? throw new UnreachableException("Text has no value.");
                int decimalPoint = originalValue.IndexOf('.', StringComparison.Ordinal);
                int decimals = decimalPoint == -1 ? 0 : originalValue.Length - decimalPoint - 1;
                if (decimals > 15 || !double.TryParse(originalValue, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out double displayed)
                    || Math.Abs(displayed - length) > (0.5 * Math.Pow(10, -decimals)) + 1e-10)
                {
                    throw new InvalidDataException(LocalizedText.Get("DxfImport.DimensionUnitChange"));
                }

                UnitPoint previousWidth = parameter.SecondPoint - parameter.FirstPoint;
                parameter.Text = (length * scale).ToString("0.####", CultureInfo.InvariantCulture);
                UnitPoint newWidth = parameter.SecondPoint - parameter.FirstPoint;
                label.Move((previousWidth - newWidth) * source.LabelHorizontalAlignment);
            }

            IDrawObject scaled = CreateImportedDimension(source.DimensionType, first, second, Scale(source.DefinitionPoint), picture,
                Scale(new UnitPoint(source.Step1Point.X, source.Step1Point.Y)), Scale(new UnitPoint(source.Step2Point.X, source.Step2Point.Y)),
                source.Step3Point.IsEmpty ? UnitPoint.Empty : Scale(new UnitPoint(source.Step3Point.X, source.Step3Point.Y)))
                ?? throw new InvalidDataException(LocalizedText.GetRequired("DxfImport.DimensionUnitChange"));
            scaled.SetProperties(original);
            return scaled;

            UnitPoint Scale(UnitPoint point)
            {
                return new(point.XWhole * scale, point.YWhole * scale);
            }
        }

        public List<IDrawObject> Open(string[] FileName)
        {
            throw new NotImplementedException();
        }

        private static List<IDrawObject> Smethod2(IReadOnlyList<IDrawObject> segments)
        {
            List<IDrawObject> result = [];
            PolyLineParameter? pending = null;
            for (int index = 0; index < segments.Count; index++)
            {
                IDrawObject segment = segments[index];
                if (segment is { ObjectType: CommonEnums.EShape.Line, ShapeParam: LineParameter line })
                {
                    bool nextIsLine = index + 1 < segments.Count && segments[index + 1].ObjectType == CommonEnums.EShape.Line;
                    if (nextIsLine)
                    {
                        pending ??= new PolyLineParameter([line.StartPoint]);
                        pending.PolylinePoints.Add(line.EndPoint);
                    }
                    else if (pending == null)
                    {
                        result.Add(segment);
                    }
                    else
                    {
                        pending.PolylinePoints.Add(line.EndPoint);
                        result.Add(ShapeFactory.CreateShape(CommonEnums.EShape.PolyLine, pending, segment.OperationMode.ToColorCode()));
                        pending = null;
                    }
                }
                else if (segment.ObjectType == CommonEnums.EShape.Arc)
                {
                    result.Add(segment);
                }
            }
            return result;
        }

        internal static IDrawObject DrawPointDXF(Entity entity0)
        {
            ArgumentNullException.ThrowIfNull(entity0);
            Point point = (Point)entity0;
            // POINT uses world coordinates even when its extrusion direction differs.
            return ShapeFactory.CreateShape(CommonEnums.EShape.Point, new PointParameter(point.X, point.Y, point.Thickness), point.Color);
        }

        internal static IDrawObject DrawLineDXF(Entity entity0)
        {
            ArgumentNullException.ThrowIfNull(entity0);
            Line line = (Line)entity0;
            IDrawObject shape = ShapeFactory.CreateShape(CommonEnums.EShape.Line,
                new LineParameter(new UnitPoint(line.StartX, line.StartY), new UnitPoint(line.EndX, line.EndY)), line.Color);
            ApplyMarkingGroup(line.Comment, shape);
            return shape;
        }

        private static void ApplyMarkingGroup(string? comment, IDrawObject shape)
        {
            if (string.IsNullOrEmpty(comment) || !comment.Contains("MarkGroupId", StringComparison.Ordinal))
            {
                return;
            }

            string[] fields = comment.Split('|', StringSplitOptions.RemoveEmptyEntries);
            if (fields.Length > 1)
            {
                shape.MarkingGroupId = fields[1];
            }
        }

        internal static IDrawObject DrawArcDXF(Entity entity0)
        {
            ArgumentNullException.ThrowIfNull(entity0);
            Arc arc = (Arc)entity0;
            (UnitPoint center, double startAngle, double endAngle) = DxfGeometry.ReadArc(arc);
            ArcParameter parameters = new(center, arc.Radius, startAngle, endAngle);
            IDrawObject shape = ShapeFactory.CreateShape(CommonEnums.EShape.Arc, parameters, arc.Color);
            ApplyMarkingGroup(arc.Comment, shape);
            return shape;
        }

        internal static IDrawObject DrawCircleDXF(Entity entity0)
        {
            ArgumentNullException.ThrowIfNull(entity0);
            Circle circle = (Circle)entity0;
            UnitPoint center = DxfGeometry.ReadCenter(circle.X, circle.Y, circle.ExtrusionX, circle.ExtrusionY, circle.ExtrusionZ);
            return ShapeFactory.CreateShape(CommonEnums.EShape.Circle, new CircleParameter(center, circle.Radius), circle.Color);
        }

        internal static IReadOnlyList<IDrawObject> DrawPolyLineDxf(Entity entity)
        {
            ArgumentNullException.ThrowIfNull(entity);
            PolyLine polyline = (PolyLine)entity;
            return Smethod2(ReadPolylineSegments(polyline.Vertices, polyline.PolyLineFlag, polyline.ExtrusionZ,
                polyline.Color, "POLYLINE", polyline.SourceLine));
        }

        internal static IReadOnlyList<IDrawObject> DrawLWPolyLineDxfNew(Entity entity0)
        {
            ArgumentNullException.ThrowIfNull(entity0);
            LWPolyLine polyline = (LWPolyLine)entity0;
            return ReadPolylineSegments(polyline.Vertices, polyline.PolyLineFlag, polyline.ExtrusionZ, polyline.Color,
                "LWPOLYLINE", polyline.SourceLine);
        }

        private static List<IDrawObject> ReadPolylineSegments(Collection<Vertex> vertices, int flags, double normalZ, short color,
            string entity, int sourceLine)
        {
            bool closed = (flags & 1) != 0;
            int count = closed ? vertices.Count : vertices.Count - 1;
            bool mirrored = normalZ < 0;
            double xDirection = mirrored ? -1 : 1;
            List<IDrawObject> segments = new(count);
            for (int i = 0; i < count; i++)
            {
                Vertex current = vertices[i];
                Vertex next = vertices[(i + 1) % vertices.Count];
                UnitPoint start = new(current.X * xDirection, current.Y);
                UnitPoint end = new(next.X * xDirection, next.Y);
                double bulge = (double.IsNaN(current.Bulge) ? 0 : current.Bulge) * xDirection;
                if (bulge == 0)
                {
                    // A repeated terminal vertex and the closed flag describe the same closing point.
                    if (closed && i == count - 1 && start.IsConnected(end))
                    {
                        continue;
                    }

                    segments.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(start, end), color));
                    continue;
                }

                double dx = end.XWhole - start.XWhole;
                double dy = end.YWhole - start.YWhole;
                double offset = ((1 / bulge) - bulge) / 4;
                UnitPoint center = new(start.XWhole + (dx / 2) - (dy * offset), start.YWhole + (dy / 2) + (dx * offset));
                double radius = double.Hypot(start.XWhole - center.XWhole, start.YWhole - center.YWhole);
                if (!double.IsFinite(radius) || radius == 0 || start.IsConnected(end))
                {
                    throw Reader.InvalidPolyline(entity, sourceLine);
                }

                ArcParameter arc = new(center, radius, bulge > 0 ? start : end, bulge > 0 ? end : start,
                    CommonEnums.EArc3PDirection.kCCW);
                segments.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Arc, arc, color));
            }
            return segments;
        }

        private static JoinTool ImportHatch(SteelsFab.CadCam.Shared.DXFLibrary.SolidHatch source)
        {
            const double connectionTolerance = 1e-9;
            JointToolParameter boundaries = new();
            foreach (List<netDxf.Entities.HatchBoundaryPath.Edge> path in source.Paths)
            {
                List<IDrawObject> edges = path is [netDxf.Entities.HatchBoundaryPath.Polyline polyline]
                    ? ReadPolylineSegments([.. polyline.Vertexes.Select(vertex => new Vertex(vertex.X, vertex.Y, vertex.Z))],
                        1, source.NormalZ, DxfColor.DefaultIndex, "HATCH", source.SourceLine)
                    : [.. path.Select(ConvertEdge)];
                if (edges.Count == 0 || !IsClosed(edges))
                {
                    throw new UnsupportedEntity("HATCH", source.SourceLine).ImportError();
                }

                if (path is not [netDxf.Entities.HatchBoundaryPath.Polyline] && source.NormalZ < 0)
                {
                    edges = ScaleCommand.ScaleShapes(edges, new UnitPoint(0, 0), -1, 1);
                }

                JoinTool loop = JoinTool.GetJoinTool(new JointToolParameter { DrawingObjects = edges });
                loop.AssignProductionRole(ProductionRole.Auxiliary);
                foreach (IDrawObject edge in edges)
                {
                    edge.AssignProductionRole(ProductionRole.Auxiliary);
                }

                boundaries.DrawingObjects.Add(loop);
            }
            JoinTool hatch = JoinTool.GetJoinTool(boundaries);
            hatch.IsDxfHatch = true;
            hatch.AssignProductionRole(ProductionRole.Auxiliary);
            return hatch;

            IDrawObject ConvertEdge(netDxf.Entities.HatchBoundaryPath.Edge edge)
            {
                return edge is netDxf.Entities.HatchBoundaryPath.Ellipse axis &&
                    !(double.Hypot(axis.EndMajorAxis.X, axis.EndMajorAxis.Y) is > 0 and < double.PositiveInfinity)
                    ? throw new UnsupportedEntity("HATCH", source.SourceLine).ImportError()
                    : edge.ConvertTo() switch
                    {
                        netDxf.Entities.Line line => LineTool.GetLine(new LineParameter(ToPoint(line.StartPoint), ToPoint(line.EndPoint))),
                        netDxf.Entities.Circle circle => CircleTool.GetCircle(new CircleParameter(ToPoint(circle.Center), circle.Radius)),
                        netDxf.Entities.Arc arc => ArcTool.GetArc(new ArcParameter(ToPoint(arc.Center), arc.Radius, arc.StartAngle, arc.EndAngle)),
                        netDxf.Entities.Ellipse ellipse => EllipseTool.GetEllipse(new EllipseParameter(ToPoint(ellipse.Center),
                            ellipse.MajorAxis / 2, ellipse.MinorAxis / 2, ellipse.Rotation,
                            ConversionHelper.DegressToRadians(ellipse.StartAngle),
                            ellipse.IsFullEllipse ? Math.Tau : ConversionHelper.DegressToRadians(ellipse.EndAngle))),
                        _ => throw new UnsupportedEntity("HATCH", source.SourceLine).ImportError()
                    };
            }

            static bool IsClosed(List<IDrawObject> edges)
            {
                if (edges is [CircleTool or EllipseTool { EllipseParam.IsFullEllipse: true }])
                {
                    return true;
                }

                if (edges.Count < 2 || edges.Any(edge => edge is CircleTool or EllipseTool { EllipseParam.IsFullEllipse: true }))
                {
                    return false;
                }

                UnitPoint first = ShapeHelper.GetStartPoint(edges[0]);
                UnitPoint second = ShapeHelper.GetEndPoint(edges[0]);
                return Connects(first, second) || Connects(second, first);

                bool Connects(UnitPoint start, UnitPoint end)
                {
                    for (int index = 1; index < edges.Count; index++)
                    {
                        UnitPoint nextStart = ShapeHelper.GetStartPoint(edges[index]);
                        UnitPoint nextEnd = ShapeHelper.GetEndPoint(edges[index]);
                        if (end.IsConnected(nextStart, connectionTolerance))
                        {
                            end = nextEnd;
                        }
                        else if (end.IsConnected(nextEnd, connectionTolerance))
                        {
                            end = nextStart;
                        }
                        else
                        {
                            return false;
                        }
                    }
                    return start.IsConnected(end, connectionTolerance);
                }
            }

            static UnitPoint ToPoint(Vector3 point)
            {
                return new(point.X, point.Y);
            }
        }

        internal static IDrawObject DrawEllipseDxf(Entity entity0)
        {
            ArgumentNullException.ThrowIfNull(entity0);
            Ellipse ellipse = (Ellipse)entity0;
            UnitPoint center = new(ellipse.StartX, ellipse.StartY);
            double majorRadius = double.Hypot(ellipse.EndX, ellipse.EndY);
            double rotation = MathHelper.NormalizeAngle(Math.Atan2(ellipse.EndY, ellipse.EndX) * (180 / Math.PI));
            EllipseParameter parameter = new(center, majorRadius, majorRadius * ellipse.Ratio, rotation);
            double sweep = ellipse.EndParameter - ellipse.StartParameter;
            bool legacyFullEllipse = ellipse.StartParameter == 0 && ellipse.EndParameter == (float)Math.Tau;
            if (Math.Abs(sweep) != Math.Tau && sweep != 0 && !legacyFullEllipse)
            {
                // CAD stores counter-clockwise angles relative to the major axis.
                bool reversed = ellipse.NormalZ < 0;
                parameter.StartAngleR = ToPolarAngle(reversed ? -ellipse.EndParameter : ellipse.StartParameter);
                parameter.EndAngleR = ToPolarAngle(reversed ? -ellipse.StartParameter : ellipse.EndParameter);
            }
            return ShapeFactory.CreateShape(CommonEnums.EShape.Ellipse, parameter, ellipse.Color);

            double ToPolarAngle(double angle)
            {
                double polarAngle = Math.Atan2(ellipse.Ratio * Math.Sin(angle), Math.Cos(angle));
                return polarAngle < 0 ? polarAngle + Math.Tau : polarAngle;
            }
        }

        internal static IDrawObject? DrawTextDxf(Entity entity0, bool bool0)
        {
            ArgumentNullException.ThrowIfNull(entity0);
            Text text = (Text)entity0;
            string textString = text.TextString;
            UnitPoint unitPoint_ = new(text.X, text.Y);
            UnitPoint unitPoint = new(text.SecondAlignmentX, text.SecondAlignmentY);
            if (string.IsNullOrEmpty(textString))
            {
                return null;
            }
            if (text.HorizontalAlignment != 0 || text.VerticalAlignment != 0)
            {
                unitPoint_ = unitPoint;
            }
            unitPoint_ = OCSToWCSUtil.ConvertOCSToWCS(unitPoint_, text.ExtrusionX, text.ExtrusionY, text.ExtrusionZ);
            double x = OCSToWCSUtil.ConvertOCSToWCS(new UnitPoint(text.Angle, 0.0), text.ExtrusionX, text.ExtrusionY, text.ExtrusionZ).X;
            TextParameter textParameter = new(unitPoint_)
            {
                Angle = x,
                ObliqueAngle = text.ObliqueAngle,
                XScaleFactor = text.XScaleFactor,
                FontSize = text.Height
            };
            TextParameter textParameter2 = textParameter;
            textParameter2.Text = Common.DecodeEncodedNonAsciiCharacters(textString);
            if (!bool0)
            {
                textParameter2.ShiftFirstPointToFourthPoint();
            }
            return ShapeFactory.CreateShape(CommonEnums.EShape.Text, textParameter2, text.Color);
        }

        internal static IDrawObject? DrawMTextDxf(Entity entity, bool legacyTextPlacement)
        {
            ArgumentNullException.ThrowIfNull(entity);
            MText text = (MText)entity;
            if (string.IsNullOrEmpty(text.TextString))
            {
                return null;
            }

            UnitPoint insertionPoint = new(text.X, text.Y);
            bool plain = MText.TryDecodePlainText(text.TextString, out string value);
            MTextParameter parameter = new(insertionPoint, value)
            {
                ContainsDxfFormatting = !plain,
                Angle = text.Angle,
                FontSize = legacyTextPlacement || text.Height <= 0 ? 1 : text.Height,
            };
            if (!legacyTextPlacement)
            {
                int attachment = Math.Clamp(text.AttachmentPoint, (short)1, (short)9) - 1;
                UnitPoint width = parameter.SecondPoint - parameter.FirstPoint;
                UnitPoint height = parameter.FourthPoint - parameter.FirstPoint;
                parameter.AddOffset((width * (-(attachment % 3) / 2.0)) + (height * (-(attachment / 3) / 2.0)));
            }
            return ShapeFactory.CreateShape(CommonEnums.EShape.MText, parameter, text.Color);
        }

        internal static IDrawObject? DrawDimensionDXF(Entity entity0, Blocks blocks0, Tables? tables0, bool bool0)
        {
            if (entity0 is not Dimension dimension)
            {
                return null;
            }
            List<IDrawObject> list = [];
            UnitPoint unitPoint_ = dimension.DefinitionPoint;
            UnitPoint unitPoint_2 = dimension.FirstReferencePoint;
            UnitPoint unitPoint_3 = dimension.SecondReferencePoint;
            CommonEnums.DimensionType dimensionType = dimension.DimensionType;
            UnitPoint unitPoint_4 = new(dimension.Step1Point.X, dimension.Step1Point.Y);
            UnitPoint unitPoint_5 = new(dimension.Step2Point.X, dimension.Step2Point.Y);
            UnitPoint unitPoint_6 = UnitPoint.Empty;
            if (!dimension.Step3Point.IsEmpty)
            {
                unitPoint_6 = new UnitPoint(dimension.Step3Point.X, dimension.Step3Point.Y);
            }
            if (!string.IsNullOrEmpty(dimension.BlockName))
            {
                ArgumentNullException.ThrowIfNull(blocks0);
                foreach (Block item in blocks0.GetChildren())
                {
                    if (!(item.BlockName == dimension.BlockName))
                    {
                        continue;
                    }
                    foreach (object item2 in item.GetChildren())
                    {
                        if (item2 is SteelsFab.CadCam.Shared.DXFLibrary.SolidHatch hatch)
                        {
                            list.Add(ImportHatch(hatch));
                            continue;
                        }
                        if (item2 is UnsupportedEntity { EntityType: "SOLID" })
                        {
                            continue;
                        }

                        if (item2 is UnsupportedEntity unsupported)
                        {
                            throw unsupported.ImportError();
                        }

                        switch (item2)
                        {
                            case PolyLine polyline:
                                list.AddRange(DrawPolyLineDxf(polyline));
                                break;
                            case Line line:
                                list.Add(DrawLineDXF(line));
                                break;
                            case Arc arc:
                                list.Add(DrawArcDXF(arc));
                                break;
                            case MText text:
                                if (ConvertDimensionMTextToText(text) is { } label)
                                {
                                    dimension.LabelHorizontalAlignment = (text.AttachmentPoint - 1) % 3 / 2.0;
                                    list.Add(label);
                                }
                                break;
                            case Insert insert:
                                if (DrawInsertDXF(insert, blocks0, bool0) is { } shape)
                                {
                                    list.Add(shape);
                                }
                                break;
                            case Text text:
                                if (DrawDimensionTextDxf(text, tables0, bool0) is { } drawingText)
                                {
                                    list.Add(drawingText);
                                }
                                break;
                            default:
                                break;
                        }
                    }
                }
            }
            if (list.Count == 0)
            {
                return null;
            }
            if (dimensionType is CommonEnums.DimensionType.Diameter or CommonEnums.DimensionType.Radius or CommonEnums.DimensionType.Angular)
            {
                unitPoint_ = new UnitPoint(0.0, 0.0);
            }
            IDrawObject? drawing = CreateImportedDimension(dimensionType, unitPoint_2, unitPoint_3, unitPoint_, list, unitPoint_4, unitPoint_5, unitPoint_6);
            if (drawing != null && !dimension.UsesAutomaticText)
            {
                drawing.DxfDimensionTextOverride = Common.DecodeEncodedNonAsciiCharacters(dimension.UserText);
            }

            return drawing;
        }

        private static CompositeDimensionTool? CreateImportedDimension(CommonEnums.DimensionType dimensionType_0, UnitPoint unitPoint_0, UnitPoint unitPoint_1, UnitPoint unitPoint_2, List<IDrawObject> list_0, UnitPoint unitPoint_3, UnitPoint unitPoint_4, UnitPoint unitPoint_5)
        {
            switch (dimensionType_0)
            {
                case CommonEnums.DimensionType.Horizontal:
                    {
                        HorizontalDimensionParameter horizontalDimensionParameter = new(unitPoint_2, unitPoint_0, unitPoint_1, list_0)
                        {
                            Step1point = unitPoint_3,
                            Step2point = unitPoint_4,
                            Step3point = unitPoint_5
                        };
                        return HorizontalDimensionTool.GetDimesion(horizontalDimensionParameter);
                    }
                case CommonEnums.DimensionType.Vertical:
                    {
                        VerticalDimensionParameter verticalDimensionParameter = new(unitPoint_2, unitPoint_0, unitPoint_1, list_0)
                        {
                            Step1point = unitPoint_3,
                            Step2point = unitPoint_4,
                            Step3point = unitPoint_5
                        };
                        return VerticalDimensionTool.GetDimesion(verticalDimensionParameter);
                    }
                case CommonEnums.DimensionType.Diagonal:
                default:
                    return null;
                case CommonEnums.DimensionType.Align:
                    {
                        AlignDimensionParameter alignDimensionParameter = new(unitPoint_2, unitPoint_0, unitPoint_1, list_0)
                        {
                            Step1point = unitPoint_3,
                            Step2point = unitPoint_4,
                            Step3point = unitPoint_5
                        };
                        return AlignDimensionTool.GetDimesion(alignDimensionParameter);
                    }
                case CommonEnums.DimensionType.Angular:
                    {
                        AngularDimensionParameter angularDimensionParameter = new(unitPoint_2, unitPoint_0, unitPoint_1, list_0)
                        {
                            Step1point = unitPoint_3,
                            Step2point = unitPoint_4,
                            Step3point = unitPoint_5
                        };
                        return AngularDimensionTool.GetDimesion(angularDimensionParameter);
                    }
                case CommonEnums.DimensionType.Diameter:
                    {
                        DiameterDimensionParameter diameterDimensionParameter = new(unitPoint_2, unitPoint_0, unitPoint_1, list_0);
                        diameterDimensionParameter.SetPointOntarget(unitPoint_3);
                        diameterDimensionParameter.Step3point = unitPoint_5;
                        return DiameterDimensionTool.GetDimesion(diameterDimensionParameter);
                    }
                case CommonEnums.DimensionType.Radius:
                    {
                        RadiusDimensionParameter radiusDimensionParameter = new(unitPoint_2, unitPoint_0, unitPoint_1, list_0);
                        radiusDimensionParameter.SetPointOntarget(unitPoint_3);
                        radiusDimensionParameter.Step1point = unitPoint_3;
                        radiusDimensionParameter.Step3point = unitPoint_5;
                        return RadiusDimensionTool.GetDimesion(radiusDimensionParameter);
                    }
            }
        }

        internal static IDrawObject? DrawInsertDXF(Entity entity0, Blocks blocks0, bool bool0)
        {
            ArgumentNullException.ThrowIfNull(entity0);
            ArgumentNullException.ThrowIfNull(blocks0);
            return new BlockExpansion(blocks0, new LayerVisibility(null), bool0, CancellationToken.None).Expand((Insert)entity0);
        }

        private sealed class LayerVisibility(Tables? tables, double globalLinetypeScale = 1)
        {
            private readonly Dictionary<string, Layer> layers = (tables?.GetChildren().OfType<Table>() ?? [])
                .Where(table => table.Name == "LAYER")
                .SelectMany(table => table.GetChildren().OfType<Layer>())
                .GroupBy(layer => layer.Name, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(group => group.Key, group => group.First(), StringComparer.OrdinalIgnoreCase);

            private readonly Dictionary<string, SteelsFab.CadCam.Shared.DXFLibrary.LineType> linetypes = (tables?.GetChildren().OfType<Table>() ?? [])
                .Where(table => table.Name == "LTYPE")
                .SelectMany(table => table.GetChildren().OfType<SteelsFab.CadCam.Shared.DXFLibrary.LineType>())
                .GroupBy(type => type.PatternName, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(group => group.Key, group => group.First(), StringComparer.OrdinalIgnoreCase);

            internal static string ResolveLayer(Entity entity, string? inheritedLayer)
            {
                return entity.DisplayAttributes?.Layer is { Length: > 0 } and not Layer.DefaultLayer and var layer
                    ? layer : inheritedLayer ?? Layer.DefaultLayer;
            }

            internal DxfColor ResolveColor(Entity entity, string layer, DxfColor? insertColor)
            {
                EntityDisplayAttributes? attributes = entity.DisplayAttributes;
                DxfColor color = (attributes?.ColorIndex ?? DxfColor.ByLayer) switch
                {
                    DxfColor.ByLayer => layers.TryGetValue(layer, out Layer? definition) ? definition.Color : new DxfColor(DxfColor.DefaultIndex),
                    DxfColor.ByBlock => insertColor ?? new DxfColor(DxfColor.DefaultIndex),
                    short index => new DxfColor(index)
                };
                // True color is used for display and does not encode a machining operation.
                return (attributes?.TrueColor ?? color.Rgb) is { } rgb ? new DxfColor(DxfColor.DefaultIndex, rgb) : color;
            }

            private static string EntityLinetype(Entity entity)
            {
                return entity.DisplayAttributes?.Linetype is { Length: > 0 } linetype ? linetype.ToUpperInvariant() : DxfLinePattern.ByLayer;
            }

            internal DxfLinePattern? ResolveLinetype(Entity entity, string layer, DxfLinePattern? insertPattern)
            {
                string? name = EntityLinetype(entity);
                if (name == DxfLinePattern.ByBlock)
                {
                    return insertPattern;
                }

                if (name == DxfLinePattern.ByLayer)
                {
                    name = layers.TryGetValue(layer, out Layer? definition) ? definition.Linetype : null;
                }

                return string.IsNullOrEmpty(name) || name.Equals(DxfLinePattern.Continuous, StringComparison.OrdinalIgnoreCase)
                    ? null
                    : linetypes.TryGetValue(name, out SteelsFab.CadCam.Shared.DXFLibrary.LineType? linetype) && linetype.Pattern is { } pattern
                    ? pattern
                    : throw new InvalidDataException(string.Format(CultureInfo.CurrentCulture,
                    LocalizedText.GetRequired("DxfImport.UnsupportedLinetype"), name, entity.SourceLine));
            }

            internal void Apply(Entity entity, IDrawObject shape, string? inheritedLayer = null,
                DxfColor? insertColor = null, DxfLinePattern? insertPattern = null)
            {
                string layer = ResolveLayer(entity, inheritedLayer);
                _ = layers.TryGetValue(layer, out Layer? definition);
                shape.DxfLayerName = definition?.Name ?? layer;
                shape.DxfLayerLocked = definition?.IsLocked == true;
                shape.DxfLayerOff = definition?.IsOff == true;
                shape.DxfLayerFrozen = definition?.IsFrozen == true;
                shape.DxfEntityHidden = entity.DisplayAttributes is
                { Invisible: true } or { LayerOff: true } or { PaperSpace: true };
                EntityDisplayAttributes? attributes = entity.DisplayAttributes;
                if (attributes == null)
                {
                    return;
                }

                shape.DxfLayerColor = definition?.Color;
                shape.DxfUsesInsertLayer = inheritedLayer != null && (string.IsNullOrEmpty(attributes.Layer) || attributes.Layer == Layer.DefaultLayer);
                shape.DxfEntityColor = new DxfColor(attributes.ColorIndex, attributes.TrueColor);
                DxfColor effective = ResolveColor(entity, layer, insertColor);
                shape.DxfEntityLinetype = EntityLinetype(entity);
                if (!string.IsNullOrEmpty(definition?.Linetype) && linetypes.TryGetValue(definition.Linetype, out SteelsFab.CadCam.Shared.DXFLibrary.LineType? lineType))
                {
                    shape.DxfLayerPattern = lineType.Pattern;
                }

                DxfLinePattern? displayPattern = ResolveLinetype(entity, layer, insertPattern);
                double? patternScale = null;
                if (displayPattern is { Segments.Length: > 0 } pattern)
                {
                    double lengthScale = attributes.LinetypeScale * globalLinetypeScale;
                    if (!double.IsFinite(lengthScale) || lengthScale <= 0 || !double.IsFinite(lengthScale * pattern.Segments.Sum(double.Abs)))
                    {
                        throw new InvalidDataException(string.Format(CultureInfo.CurrentCulture,
                            LocalizedText.GetRequired("DxfImport.UnsupportedLinetype"), pattern.Name, entity.SourceLine));
                    }
                    patternScale = lengthScale;
                }

                ApplyAppearance(shape);
                if (shape is JoinTool join)
                {
                    join.JointToolParameter.DrawingObjects.ForEach(ApplyAppearance);
                }

                void ApplyAppearance(IDrawObject item)
                {
                    item.DxfDisplayPattern = displayPattern;
                    item.DxfLinetypeScale = patternScale;
                    item.DxfDisplayColor = effective;
                    item.OperationMode.Mode = OperationInfo.ToOperationMode(effective.Index);
                    if (item.ObjectType == CommonEnums.EShape.Dimension || shape.IsDxfHatch)
                    {
                        item.AssignProductionRole(ProductionRole.Auxiliary);
                    }
                    else if (attributes.ProductionRole != ProductionRole.Unspecified)
                    {
                        item.AssignProductionRole(attributes.ProductionRole);
                    }
                }
            }
        }

        private sealed class BlockExpansion(Blocks blocks, LayerVisibility visibility, bool legacyTextPlacement, CancellationToken cancellationToken)
        {
            private const int MaximumDepth = 32;
            private const int MaximumExpandedEntities = 100_000;

            private readonly ILookup<string, Block> definitions = blocks.GetChildren().OfType<Block>()
                .ToLookup(block => block.BlockName, StringComparer.OrdinalIgnoreCase);
            private readonly HashSet<string> activeBlocks = new(StringComparer.OrdinalIgnoreCase);
            private int remainingEntities = MaximumExpandedEntities;

            internal IDrawObject? Expand(Insert insert, string? inheritedLayer = null,
                DxfColor? inheritedColor = null, DxfLinePattern? inheritedPattern = null)
            {
                cancellationToken.ThrowIfCancellationRequested();
                string name = insert.Block;
                if (definitions[name].Take(2).ToArray() is not [var definition])
                {
                    throw BlockError("DxfImport.BlockDefinition", name);
                }

                if (insert.IsArray || insert.Elevation != 0 || definition.Elevation != 0
                    || insert.ExtrusionX != 0 || insert.ExtrusionY != 0 || insert.ExtrusionZ < 0
                    || insert.XScale == 0 || insert.YScale == 0)
                {
                    throw BlockError("DxfImport.BlockTransform", name);
                }

                if (activeBlocks.Count >= MaximumDepth || !activeBlocks.Add(name))
                {
                    throw BlockError("DxfImport.BlockExpansion", name);
                }

                try
                {
                    string layer = LayerVisibility.ResolveLayer(insert, inheritedLayer);
                    DxfColor color = visibility.ResolveColor(insert, layer, inheritedColor);
                    DxfLinePattern? pattern = visibility.ResolveLinetype(insert, layer, inheritedPattern);
                    List<IDrawObject> geometry = [];
                    foreach (object entity in definition.GetChildren())
                    {
                        cancellationToken.ThrowIfCancellationRequested();
                        if (remainingEntities-- <= 0)
                        {
                            throw BlockError("DxfImport.BlockExpansion", name);
                        }

                        switch (entity)
                        {
                            case UnsupportedEntity unsupported:
                                throw unsupported.ImportError();
                            case SteelsFab.CadCam.Shared.DXFLibrary.SolidHatch hatch:
                                remainingEntities -= hatch.EdgeCount;
                                if (remainingEntities < 0)
                                {
                                    throw BlockError("DxfImport.BlockExpansion", name);
                                }

                                break;
                            case PolyLine polyline:
                                AddPolylines(polyline, DrawPolyLineDxf(polyline));
                                continue;
                            case LWPolyLine polyline:
                                AddPolylines(polyline, DrawLWPolyLineDxfNew(polyline));
                                continue;
                            default:
                                break;
                        }

                        IDrawObject? shape = entity switch
                        {
                            Line line => DrawLineDXF(line),
                            Arc arc => DrawArcDXF(arc),
                            Circle circle => DrawCircleDXF(circle),
                            Ellipse ellipse => DrawEllipseDxf(ellipse),
                            Text text => DrawTextDxf(text, legacyTextPlacement),
                            SpLine spline => DrawSPLineDXF(spline),
                            Insert nested => Expand(nested, layer, color, pattern),
                            MText text => DrawMTextDxf(text, legacyTextPlacement),
                            Point point => DrawPointDXF(point),
                            SteelsFab.CadCam.Shared.DXFLibrary.SolidHatch hatch => ImportHatch(hatch),
                            _ => null
                        };
                        if (shape is TextTool textShape && string.Equals((textShape.TextParam.Text ?? throw new UnreachableException("Text has no value.")).Trim(), "NIL", StringComparison.OrdinalIgnoreCase))
                        {
                            continue;
                        }

                        if (shape != null)
                        {
                            if (entity is not Insert)
                            {
                                visibility.Apply((Entity)entity, shape, layer, color, pattern);
                            }

                            geometry.Add(shape);
                        }
                    }
                    if (geometry.Count == 0)
                    {
                        return null;
                    }

                    UnitPoint origin = new(0, 0);
                    UnitPoint basePoint = definition.BasePoint;
                    if (basePoint != origin)
                    {
                        geometry.ForEach(shape => shape.Move(origin - basePoint));
                    }

                    if (insert.XScale != 1 || insert.YScale != 1)
                    {
                        geometry = ScaleCommand.ScaleShapes(geometry, origin, insert.XScale, insert.YScale);
                        if (Math.Abs(insert.XScale) == Math.Abs(insert.YScale))
                        {
                            ScaleLinetypes(geometry, Math.Abs(insert.XScale));
                        }
                    }

                    UnitPoint translation = new(insert.X, insert.Y);
                    foreach (IDrawObject shape in geometry)
                    {
                        if (insert.RotationAngle != 0)
                        {
                            shape.RotateShape(insert.RotationAngle, origin);
                        }

                        shape.Move(translation);
                    }
                    IDrawObject expanded = ShapeFactory.CreateShape(CommonEnums.EShape.Insert,
                        new InsertParameter(insert.X, insert.Y, geometry, moveObjects: false));
                    visibility.Apply(insert, expanded, inheritedLayer, inheritedColor, inheritedPattern);
                    return expanded;

                    void AddPolylines(Entity entity, IReadOnlyList<IDrawObject> shapes)
                    {
                        foreach (IDrawObject shape in shapes)
                        {
                            visibility.Apply(entity, shape, layer, color, pattern);
                        }

                        geometry.AddRange(shapes);
                    }
                }
                finally
                {
                    _ = activeBlocks.Remove(name);
                }
            }

            private static InvalidDataException BlockError(string key, string name)
            {
                return new(string.Format(CultureInfo.CurrentCulture, LocalizedText.GetRequired(key), name));
            }
        }

        internal static IDrawObject DrawSPLineDXF(Entity entity0)
        {
            ArgumentNullException.ThrowIfNull(entity0);
            SpLine spline = (SpLine)entity0;
            List<UnitPoint> controls = spline.PreciseControls ?? [.. spline.ControlPoints.Select(point => new UnitPoint(point.X, point.Y))];
            List<double> knots = spline.PreciseKnots ?? [.. spline.KnotPoints.Select(value => (double)value)];
            List<double> weights = spline.PreciseWeights ?? [.. spline.Weights.Select(value => (double)value)];
            if (weights.Count == 0)
            {
                weights = [.. Enumerable.Repeat(1.0, controls.Count)];
            }

            if (weights.Count != controls.Count)
            {
                throw SpLine.InvalidDefinition(spline.SourceLine);
            }
            SplineParameter parameter = new([.. controls], knots, spline.Degree, spline.ControlTolerance,
                spline.KnotTolerance, weights, spline.IsPeriodic);
            return ShapeFactory.CreateShape(CommonEnums.EShape.Spline, parameter, spline.Color);
        }

        public IReadOnlyList<CAMShapeTool> OpenCamShapes(string string0)
        {
            IReadOnlyList<CloseShapeTool> contours = GetConnectedShapes(Open(string0),
                Configuration.GetConfiguration().ToleranceValue);
            List<CAMShapeTool> parts = [];
            List<CloseShapeTool> cuts = [];
            List<CloseShapeTool> markings = [];
            List<CloseShapeTool> openShapes = [];
            foreach (CloseShapeTool contour in contours)
            {
                List<IDrawObject> edges = contour.CloseShapeParam.DrawingObjects;
                CommonEnums.EOperationMode mode = contour.OperationMode.Mode;
                if (mode is CommonEnums.EOperationMode.Marking or CommonEnums.EOperationMode.OpenShape)
                {
                    foreach (IDrawObject edge in edges)
                    {
                        edge.OperationMode.Mode = mode;
                    }
                    (mode == CommonEnums.EOperationMode.Marking ? markings : openShapes).Add(contour);
                    continue;
                }

                if (edges.Count < 3)
                {
                    continue;
                }
                IDrawObject leadIn = edges[0];
                IDrawObject leadOut = edges[^1];
                edges.RemoveAt(edges.Count - 1);
                edges.RemoveAt(0);
                CloseShapeTool? cut = CloseShapeTool.GetClosedShapes(edges).FirstOrDefault();
                if (cut == null)
                {
                    continue;
                }

                cuts.Add(cut);
                if (LeadIsInside(leadIn, contour) || LeadIsInside(leadOut, contour))
                {
                    continue;
                }

                CAMShapeTool? part = CAMShapeTool.CreateCAMShape(cuts, markings, openShapes);
                cuts.Clear();
                markings.Clear();
                openShapes.Clear();
                if (part != null)
                {
                    part.UpdateMeasurementsAndLocation();
                    part.UniqueID = IDrawObject.GenerateNewID("CAM");
                    parts.Add(part);
                }
            }
            return parts;
        }

        private static bool LeadIsInside(IDrawObject lead, CloseShapeTool contour)
        {
            UnitPoint[] points = lead.ShapeParam.Points;
            return points.Length != 0 && contour.IsPointInside(points[0]) && contour.IsPointInside(points[^1]);
        }

        public static IReadOnlyList<CloseShapeTool> GetConnectedShapes(IReadOnlyList<IDrawObject> list0, double double0)
        {
            ArgumentNullException.ThrowIfNull(list0);
            List<(IDrawObject Edge, UnitPoint Start, UnitPoint End)> remaining = [];
            foreach (IDrawObject shape in list0.FilterIdrawObjectsForInsertTool())
            {
                foreach (IDrawObject edge in GetConnectionEdges(shape))
                {
                    if (edge.GetPolylinePoints(isAllPoints: false) is { Length: > 0 } points)
                    {
                        remaining.Add((edge, points[0], points[^1]));
                    }
                }
            }

            List<CloseShapeTool> contours = [];
            while (remaining.Count != 0)
            {
                (IDrawObject first, UnitPoint start, UnitPoint end) = remaining[0];
                remaining.RemoveAt(0);
                List<IDrawObject> chain = [first];
                for (int index = 0; index < remaining.Count; index++)
                {
                    (IDrawObject edge, UnitPoint edgeStart, UnitPoint edgeEnd) = remaining[index];
                    if (end.IsConnected(edgeStart, double0))
                    {
                        chain.Add(edge);
                        end = edgeEnd;
                    }
                    else if (end.IsConnected(edgeEnd, double0))
                    {
                        edge.ShapeParam.ChangeParameterOrder();
                        chain.Add(edge);
                        end = edgeStart;
                    }
                    else if (start.IsConnected(edgeEnd, double0))
                    {
                        chain.Insert(0, edge);
                        start = edgeStart;
                    }
                    else if (start.IsConnected(edgeStart, double0))
                    {
                        edge.ShapeParam.ChangeParameterOrder();
                        chain.Insert(0, edge);
                        start = edgeEnd;
                    }
                    else
                    {
                        continue;
                    }

                    remaining.RemoveAt(index);
                    index = -1;
                }

                List<IDrawObject> contourEdges = [.. chain.Select(edge => edge is CurveTool curve
                    ? ArcHelper.ConvertCurveToArc(curve, bool0: true)
                    : edge)];
                contours.Add(CloseShapeTool.CreateCloseShapeFromShapes(contourEdges)
                    ?? throw new InvalidOperationException("A contour chain must contain edges."));
            }
            return contours;
        }

        private static List<IDrawObject> GetConnectionEdges(IDrawObject shape)
        {
            if (shape.ObjectType is CommonEnums.EShape.MText or CommonEnums.EShape.Text or CommonEnums.EShape.Insert
                or CommonEnums.EShape.Dimension or CommonEnums.EShape.ErrorTool)
            {
                return [];
            }

            if (shape is ArcTool arc)
            {
                return [ArcHelper.ConvertArcToCurve(arc, bool0: true)];
            }

            if (shape.ObjectType is CommonEnums.EShape.Rectangle or CommonEnums.EShape.PolyLine)
            {
                UnitPoint[] points = shape.GetPolylinePoints(isAllPoints: true);
                return points switch
                {
                    { Length: < 2 } => [],
                    _ when points[0] == points[^1] => PolyLineTool.GetLines([.. points.SkipLast(1).Distinct(), points[0]]),
                    _ => PolyLineTool.GetLines(points.Distinct())
                };
            }

            return [shape];
        }

        private static void Smethod11(Document document_0)
        {
            Table table = new("STYLE");
            table.AddTableEntry(new Style("SerifStyle", bool0: false, 0.0, 1.0, 0.0, bool1: false, bool2: false, "Microsoft Sans Serif"));
            Tables tables = new();
            tables.AddTable(table);
            document_0.SetTables(tables);
        }

        private static string Smethod12(Tables tables_0, string string_0)
        {
            foreach (Table item in tables_0.GetChildren())
            {
                foreach (TableEntry item2 in item.GetChildren())
                {
                    if (!(item2.Name == string_0))
                    {
                        continue;
                    }
                    for (int i = 0; i < item2.GetGroupCount(); i++)
                    {
                        if (item2.GetGroupAt(i).Code == 3)
                        {
                            return Convert.ToString(item2.GetGroupAt(i).Value, CultureInfo.CurrentCulture)?.Trim() ?? string.Empty;
                        }
                    }
                }
            }
            return string.Empty;
        }

        internal static IDrawObject? ConvertDimensionMTextToText(Entity entity)
        {
            ArgumentNullException.ThrowIfNull(entity);
            MText text = (MText)entity;
            if (string.IsNullOrEmpty(text.TextString) || text.AttachmentPoint is < 1 or > 9)
            {
                return null;
            }

            if (!MText.TryDecodePlainText(text.TextString, out string value))
            {
                value = Common.DecodeEncodedNonAsciiCharacters(text.TextString);
            }

            TextParameter parameter = new(new UnitPoint(text.X, text.Y), value)
            {
                Angle = text.Angle,
                FontSize = DipHelper.PtToDip(text.Height * CommonConstants.MMScan)
            };
            int attachment = text.AttachmentPoint - 1;
            UnitPoint width = parameter.SecondPoint - parameter.FirstPoint;
            UnitPoint height = parameter.FourthPoint - parameter.FirstPoint;
            parameter.AddOffset((width * (-(attachment % 3) / 2.0)) + (height * (-(attachment / 3) / 2.0)));
            return ShapeFactory.CreateShape(CommonEnums.EShape.Text, parameter, text.Color);
        }

        internal static IDrawObject? DrawDimensionTextDxf(Entity entity0, Tables? tables0, bool bool0)
        {
            if (entity0 is not Text text || string.IsNullOrEmpty(text.TextString))
            {
                return null;
            }
            string textString = text.TextString;
            double num = text.Height;
            if (bool0)
            {
                num *= 0.75;
            }
            UnitPoint unitPoint_ = new(text.X, text.Y);
            UnitPoint unitPoint = new(text.SecondAlignmentX, text.SecondAlignmentY);
            if (text.HorizontalAlignment != 0 || text.VerticalAlignment != 0)
            {
                unitPoint_ = unitPoint;
            }
            unitPoint_ = OCSToWCSUtil.ConvertOCSToWCS(unitPoint_, text.ExtrusionX, text.ExtrusionY, text.ExtrusionZ);
            double x = OCSToWCSUtil.ConvertOCSToWCS(new UnitPoint(text.Angle, 0.0), text.ExtrusionX, text.ExtrusionY, text.ExtrusionZ).X;
            TextParameter textParameter = new(unitPoint_, Common.DecodeEncodedNonAsciiCharacters(textString))
            {
                Angle = x,
                FontSize = num
            };
            TextParameter textParameter2 = textParameter;
            if (tables0 != null && !string.IsNullOrEmpty(text.StyleName))
            {
                string text2 = Smethod12(tables0, text.StyleName);
                if (!string.IsNullOrEmpty(text2))
                {
                    textParameter2.TextFont = new CadFont(text2.Replace(".ttf", string.Empty, StringComparison.Ordinal), (float)num);
                }
            }
            if (!bool0)
            {
                textParameter2.ShiftFirstPointToFourthPoint();
            }
            return ShapeFactory.CreateShape(CommonEnums.EShape.Text, textParameter2, text.Color);
        }

    }
}
