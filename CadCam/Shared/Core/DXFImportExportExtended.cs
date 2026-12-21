using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.Controls.RulerControl;
using netDxf;
using netDxf.Header;
using netDxf.Units;
using DXFLibrary;

using SteelsCAM.Data;
using SteelsCAM.Localization;

namespace SteelsCAM.CadCam
{
    public class DXFImportExportExtended : Interface0
    {
        private readonly CommonEnums.eMeasurementUnit? projectUnit;

        public DXFImportExportExtended()
        {
        }

        internal DXFImportExportExtended(CommonEnums.eMeasurementUnit projectUnit)
        {
            this.projectUnit = projectUnit;
        }

        internal DrawingUnits ProjectDrawingUnits =>
            (projectUnit ?? Configuration.GetConfiguration().MeasurementUnit) == CommonEnums.eMeasurementUnit.INCH
                ? DrawingUnits.Inches : DrawingUnits.Millimeters;

        [field: CompilerGenerated]
        public CancellationToken CancellationToken_0
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public static bool SaveOld(List<IDrawObject> list0, string string0)
        {
            try
            {
                if (list0.Any(ContainsSpline))
                {
                    return false;
                }

                string path = (!string0.ToUpper(CultureInfo.CurrentCulture).EndsWith(".DXF")) ? (string0 + ".DXF") : (string0[..^3] + "DXF");
                Document document = Writer.CreateR12Document();
                foreach (IDrawObject item in list0)
                {
                    if (item is OvalTool ovalTool)
                    {
                        ovalTool.GetAllDXFEntity().ForEach(document.add);
                        continue;
                    }
                    document.add(item.GetDXFEntity());
                    if (item is DimensionTool)
                    {
                        document.add(((DimensionTool)item).GetDXFBlock());
                    }
                    else if (item is InsertTool)
                    {
                        document.add(((InsertTool)item).GetDXFBlock());
                    }
                }
                try
                {
                    using Stream stream = new FileStream(path, FileMode.Create);
                    Writer.Write(document, stream);
                    stream.Close();
                }
                catch (DirectoryNotFoundException)
                {
                    string? directoryName = Path.GetDirectoryName(path);
                    if (!Directory.Exists(directoryName))
                    {
                        _ = Directory.CreateDirectory(directoryName);
                    }
                    using Stream stream2 = new FileStream(path, FileMode.Create);
                    Writer.Write(document, stream2);
                    stream2.Close();
                }
            }
            catch (Exception)
            {
                return false;
            }
            return true;
        }

        public bool Save(List<IDrawObject> lstObjects, string FileName)
        {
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
            shape.ObjectType is CommonEnums.eShape.Spline or CommonEnums.eShape.JoinTool or
                CommonEnums.eShape.Ellipse or CommonEnums.eShape.Dimension or CommonEnums.eShape.MText ||
            (shape is InsertTool insert && (shape.DxfEntityColor is { Index: not DxfColor.ByLayer } ||
                insert.InsertParam.InsertObjects.Any(child => child is InsertTool || RequiresModernDxf(child))));
        }

        public static bool SaveInOldFormat(List<IDrawObject> list0, string string0)
        {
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
                        ovalTool.GetAllDXFEntity().ForEach(document.add);
                        continue;
                    }
                    Entity entity = item.GetDXFEntity();
                    if (GetDxfExportColor(item, inBlock: false) is { } color)
                    {
                        entity?.AddReplace(62, color.Index);
                    }

                    document.add(entity);
                    if (item is DimensionTool)
                    {
                        document.add(((DimensionTool)item).GetDXFBlock());
                        if (!flag)
                        {
                            Smethod11(document);
                            flag = true;
                        }
                    }
                    else if (item is InsertTool)
                    {
                        document.add(((InsertTool)item).GetDXFBlock());
                    }
                }
                _ = Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(string0)));
                DxfExportCompatibility.SaveR12(document, string0);
            }
            catch (Exception exception_2)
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
                _ = Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(string_0)));
                return DxfExportCompatibility.Save(dxfDocument, string_0);
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError(exception_);
                return false;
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

        internal static netDxf.Entities.EntityObject GetNetDxfEntityWithDisplay(IDrawObject shape, bool inBlock = false)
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
            Func<DrawingGeometry.RectangleF, DrawingUnits, DrawingUnits?>? resolveMissingUnits = null)
        {
            List<IDrawObject> list = [];
            bool bool_ = false;
            Reader reader = new();
            try
            {
                reader.Initialize(FileName, CancellationToken_0);
                if (!reader.ReadDxfContents())
                {
                    return reportInvalidFormat
                        ? throw new InvalidDataException(LocalizedText.Get("Messages.Input_String_Was_Not_In_Correct_Format"))
                        : [];
                }
                DrawingUnits sourceUnits = reader.D.header_0?.valueOf("$INSUNITS") is short unit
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
                double globalLinetypeScale = reader.D.header_0?.valueOf("$LTSCALE") is not string drawingScale ? 1 : Reader.TryReadDouble(drawingScale, out double factor) ? factor : double.NaN;
                LayerVisibility visibility = new(reader.D.getTables(), globalLinetypeScale);
                Dictionary<IDrawObject, Dimension> dimensions = [];
                BlockExpansion? blockExpansion = null;
                foreach (Entity entity_0 in reader.D.getEntities().method_12())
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
                        string value = entity_0.ToString().Replace("DXFLibrary.", string.Empty);
                        CommonEnums.eDXFSections type = entity_0 is global::SteelsCAM.CadCam.Shared.DXFLibrary.SolidHatch ? CommonEnums.eDXFSections.HATCH
                            : Enum.Parse<CommonEnums.eDXFSections>(value, ignoreCase: true);
                        switch (type)
                        {
                            case CommonEnums.eDXFSections.LINE:
                                drawObject = DrawLineDXF(entity_0);
                                break;
                            case CommonEnums.eDXFSections.ARC:
                                drawObject = DrawArcDXF(entity_0);
                                break;
                            case CommonEnums.eDXFSections.CIRCLE:
                                drawObject = DrawCircleDXF(entity_0);
                                break;
                            case CommonEnums.eDXFSections.ELLIPSE:
                                drawObject = DrawEllipseDxf(entity_0);
                                break;
                            case CommonEnums.eDXFSections.POLYLINE:
                                {
                                    List<IDrawObject> list2 = DrawPolyLineDxf(entity_0);
                                    foreach (IDrawObject item in list2)
                                    {
                                        item.IsSelected = false;
                                        visibility.Apply(entity_0, item);
                                        list.Add(item);
                                    }
                                    break;
                                }
                            case CommonEnums.eDXFSections.LWPOLYLINE:
                                {
                                    List<IDrawObject> list_ = DrawLWPolyLineDxfNew(entity_0);
                                    list_ = Smethod2(list_);
                                    list_.ForEach(idrawObject_0 =>
                                    {
                                        Smethod3(entity_0.Comment, idrawObject_0);
                                    });
                                    JointToolParameter jointToolParameter = new();
                                    jointToolParameter.DrawingObjects.AddRange(list_);
                                    drawObject = ShapeFactory.CreateShape(CommonEnums.eShape.JoinTool, jointToolParameter);
                                    if (drawObject != null && !string.IsNullOrEmpty(entity_0.Comment))
                                    {
                                        Smethod3(entity_0.Comment, drawObject);
                                    }
                                    break;
                                }
                            case CommonEnums.eDXFSections.TEXT:
                                drawObject = DrawTextDxf(entity_0, bool_);
                                break;
                            case CommonEnums.eDXFSections.SPLINE:
                                drawObject = DrawSPLineDXF(entity_0);
                                break;
                            case CommonEnums.eDXFSections.INSERT:
                                blockExpansion ??= new BlockExpansion(reader.D.getBlocks(), visibility, bool_, CancellationToken_0);
                                drawObject = blockExpansion.Expand((Insert)entity_0);
                                break;
                            case CommonEnums.eDXFSections.DIMENSION:
                                drawObject = DrawDimensionDXF(entity_0, reader.D.getBlocks(), reader.D.getTables(), bool_);
                                if (drawObject != null)
                                {
                                    dimensions.Add(drawObject, (Dimension)entity_0);
                                }

                                break;
                            case CommonEnums.eDXFSections.MTEXT:
                                drawObject = DrawMTextDxf(entity_0, bool_);
                                break;
                            case CommonEnums.eDXFSections.POINT:
                                drawObject = DrawPointDXF(entity_0);
                                break;
                            case CommonEnums.eDXFSections.HATCH:
                                drawObject = ImportHatch((global::SteelsCAM.CadCam.Shared.DXFLibrary.SolidHatch)entity_0);
                                break;
                        }
                        if (drawObject != null)
                        {
                            if (entity_0 is not Insert)
                            {
                                visibility.Apply(entity_0, drawObject);
                            }

                            drawObject.IsSelected = false;
                            if (drawObject.OperationMode.Mode is not CommonEnums.eOperationMode.Marking and not CommonEnums.eOperationMode.OpenShape and not CommonEnums.eOperationMode.Cutting)
                            {
                                drawObject.OperationMode.Mode = CommonEnums.eOperationMode.Cutting;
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
            finally
            {
                reader.CloseFile();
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

            List<IDrawObject> picture = ScaleCommand.ScaleShapes(original.DimensionParameter.DimensionObjects, new UnitPoint(0, 0), scale, scale);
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
                    CommonEnums.DimensionType.Diagonal => throw new NotImplementedException(),
                    CommonEnums.DimensionType.Align => throw new NotImplementedException(),
                    CommonEnums.DimensionType.Angular => throw new NotImplementedException(),
                    CommonEnums.DimensionType.Diameter => throw new NotImplementedException(),
                    CommonEnums.DimensionType.Radius => throw new NotImplementedException(),
                    _ => PointHelper.Distance(source.FirstReferencePoint, source.SecondReferencePoint)
                };
                TextParameter parameter = label.TextParam;
                string originalValue = parameter.Text;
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

            IDrawObject? scaled = CreateImportedDimension(source.DimensionType, first, second, Scale(source.DefinitionPoint), picture,
                Scale(new UnitPoint(source.Step1Point.X, source.Step1Point.Y)), Scale(new UnitPoint(source.Step2Point.X, source.Step2Point.Y)),
                source.Step3Point.IsEmpty ? UnitPoint.Empty : Scale(new UnitPoint(source.Step3Point.X, source.Step3Point.Y)));
            scaled.SetProperties(original);
            return scaled;

            UnitPoint Scale(UnitPoint point)
            {
                return new(point.XWhole * scale, point.YWhole * scale);
            }
        }

        public List<IDrawObject> Open(string[] FileName)
        {
            throw new Exception("The method or operation is not implemented.");
        }

        private static List<IDrawObject> Smethod2(List<IDrawObject> list_0)
        {
            PolyLineParameter? polyLineParameter = null;
            List<IDrawObject> list = [];
            int count = list_0.Count;
            for (int i = 0; i < count; i++)
            {
                IDrawObject drawObject = list_0[i];
                short num = drawObject.OperationMode.ToColorCode();
                switch (drawObject.ObjectType)
                {
                    case CommonEnums.eShape.Line:
                        {
                            LineParameter lineParameter = (LineParameter)drawObject.ShapeParam;
                            if (i != count - 1)
                            {
                                IDrawObject drawObject2 = list_0[i + 1];
                                if (drawObject2.ObjectType == CommonEnums.eShape.Line)
                                {
                                    if (polyLineParameter == null)
                                    {
                                        polyLineParameter = new PolyLineParameter([lineParameter.StartPoint]);
                                        polyLineParameter.PolylinePoints.Add(lineParameter.EndPoint);
                                    }
                                    else
                                    {
                                        polyLineParameter.PolylinePoints.Add(lineParameter.EndPoint);
                                    }
                                }
                                else if (polyLineParameter == null)
                                {
                                    list.Add(drawObject);
                                }
                                else
                                {
                                    polyLineParameter.PolylinePoints.Add(lineParameter.EndPoint);
                                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.PolyLine, polyLineParameter, num));
                                    polyLineParameter = null;
                                }
                                break;
                            }
                            if (polyLineParameter == null)
                            {
                                list.Add(drawObject);
                            }
                            else
                            {
                                polyLineParameter.PolylinePoints.Add(lineParameter.EndPoint);
                                list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.PolyLine, polyLineParameter, num));
                            }
                            return list;
                        }
                    case CommonEnums.eShape.Arc:
                        list.Add(drawObject);
                        break;
                }
            }
            return list;
        }

        public static IDrawObject DrawPointDXF(Entity entity0)
        {
            Point point = (Point)entity0;
            // POINT uses world coordinates even when its extrusion direction differs.
            return ShapeFactory.CreateShape(CommonEnums.eShape.Point, new PointParameter(point.X, point.Y, point.Thickness), point.Color);
        }

        public static IDrawObject DrawLineDXF(Entity entity0)
        {
            Line? line = entity0 as Line;
            IDrawObject drawObject = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(line.StartX, line.StartY), new UnitPoint(line.EndX, line.EndY)), line.Color);
            if (drawObject != null && !string.IsNullOrEmpty(line.Comment))
            {
                Smethod3(line.Comment, drawObject);
            }
            return drawObject;
        }

        private static void Smethod3(string string_0, IDrawObject idrawObject_0)
        {
            if (string.IsNullOrEmpty(string_0) || !string_0.Contains("MarkGroupId", StringComparison.Ordinal))
            {
                return;
            }
            char[] separator = ['|'];
            try
            {
                string[] array = string_0.Split(separator, StringSplitOptions.RemoveEmptyEntries);
                if (array.Length > 0)
                {
                    string markingGroupId = array[1];
                    idrawObject_0.MarkingGroupId = markingGroupId;
                }
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError(exception_);
            }
        }

        public static IDrawObject DrawArcDXF(Entity entity0)
        {
            Arc? arc = entity0 as Arc;
            (UnitPoint center, double startAngle, double endAngle) = DxfGeometry.ReadArc(arc);
            ArcParameter arcParameter = new(center, arc.Radius, startAngle, endAngle);
            IDrawObject drawObject = ShapeFactory.CreateShape(CommonEnums.eShape.Arc, arcParameter, arc.Color);
            if (drawObject != null && !string.IsNullOrEmpty(arc.Comment))
            {
                Smethod3(arc.Comment, drawObject);
            }
            return drawObject;
        }

        public static IDrawObject DrawCircleDXF(Entity entity0)
        {
            Circle? circle = entity0 as Circle;
            UnitPoint p = DxfGeometry.ReadCenter(circle.X, circle.Y, circle.ExtrusionX, circle.ExtrusionY, circle.ExtrusionZ);
            return ShapeFactory.CreateShape(CommonEnums.eShape.Circle, new CircleParameter(p, circle.Radius), circle.Color);
        }

        public static List<IDrawObject> DrawPolyLineDxf(Entity entity)
        {
            PolyLine polyline = (PolyLine)entity;
            return Smethod2(ReadPolylineSegments(polyline.Vertices, polyline.PolyLineFlag, polyline.ExtrusionZ,
                polyline.Color, "POLYLINE", polyline.SourceLine));
        }

        public static List<IDrawObject> DrawLWPolyLineDxfNew(Entity entity0)
        {
            LWPolyLine polyline = (LWPolyLine)entity0;
            return ReadPolylineSegments(polyline.Vertices, polyline.PolyLineFlag, polyline.ExtrusionZ, polyline.Color,
                "LWPOLYLINE", polyline.SourceLine);
        }

        private static List<IDrawObject> ReadPolylineSegments(List<Vertex> vertices, int flags, double normalZ, short color,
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

                    segments.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(start, end), color));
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
                    CommonEnums.eArc3PDirection.kCCW);
                segments.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, arc, color));
            }
            return segments;
        }

        private static JoinTool ImportHatch(global::SteelsCAM.CadCam.Shared.DXFLibrary.SolidHatch source)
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

        public static IDrawObject DrawEllipseDxf(Entity entity0)
        {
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
            return ShapeFactory.CreateShape(CommonEnums.eShape.Ellipse, parameter, ellipse.Color);

            double ToPolarAngle(double angle)
            {
                double polarAngle = Math.Atan2(ellipse.Ratio * Math.Sin(angle), Math.Cos(angle));
                return polarAngle < 0 ? polarAngle + Math.Tau : polarAngle;
            }
        }

        public static IDrawObject DrawTextDxf(Entity entity0, bool bool0)
        {
            Text? text = entity0 as Text;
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
            return ShapeFactory.CreateShape(CommonEnums.eShape.Text, textParameter2, text.Color);
        }

        public static IDrawObject DrawMTextDxf(Entity entity, bool legacyTextPlacement)
        {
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
            return ShapeFactory.CreateShape(CommonEnums.eShape.MText, parameter, text.Color);
        }

        public static IDrawObject DrawDimensionDXF(Entity entity0, Blocks blocks0, Tables tables0, bool bool0)
        {
            Dimension? dimension = entity0 as Dimension;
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
                foreach (Block item in blocks0.method_12())
                {
                    if (!(item.BlockName == dimension.BlockName))
                    {
                        continue;
                    }
                    foreach (object item2 in item.method_12())
                    {
                        if (item2 is global::SteelsCAM.CadCam.Shared.DXFLibrary.SolidHatch hatch)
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

                        string value = item2.ToString().Replace("DXFLibrary.", string.Empty);
                        switch (Enum.Parse<CommonEnums.eDXFSections>(value, ignoreCase: true))
                        {
                            case CommonEnums.eDXFSections.POLYLINE:
                                list.AddRange(DrawPolyLineDxf((PolyLine)item2));
                                break;
                            case CommonEnums.eDXFSections.LINE:
                                list.Add(DrawLineDXF((Line)item2));
                                break;
                            case CommonEnums.eDXFSections.ARC:
                                list.Add(DrawArcDXF((Arc)item2));
                                break;
                            case CommonEnums.eDXFSections.MTEXT:
                                {
                                    MText text = (MText)item2;
                                    IDrawObject drawObject = ConvertDimensionMTextToText(text);
                                    if (drawObject != null)
                                    {
                                        dimension.LabelHorizontalAlignment = (text.AttachmentPoint - 1) % 3 / 2.0;
                                        list.Add(drawObject);
                                    }
                                    break;
                                }
                            case CommonEnums.eDXFSections.INSERT:
                                {
                                    IDrawObject drawObject2 = DrawInsertDXF((Insert)item2, blocks0, bool0);
                                    if (drawObject2 != null)
                                    {
                                        list.Add(drawObject2);
                                    }
                                    break;
                                }
                            case CommonEnums.eDXFSections.TEXT:
                                {
                                    IDrawObject drawObject = DrawDimensionTextDxf((Text)item2, tables0, bool0);
                                    if (drawObject != null)
                                    {
                                        list.Add(drawObject);
                                    }
                                    break;
                                }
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

        private static IDrawObject? CreateImportedDimension(CommonEnums.DimensionType dimensionType_0, UnitPoint unitPoint_0, UnitPoint unitPoint_1, UnitPoint unitPoint_2, List<IDrawObject> list_0, UnitPoint unitPoint_3, UnitPoint unitPoint_4, UnitPoint unitPoint_5)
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

        public static IDrawObject DrawInsertDXF(Entity entity0, Blocks blocks0, bool bool0)
        {
            return new BlockExpansion(blocks0, new LayerVisibility(null), bool0, CancellationToken.None).Expand((Insert)entity0);
        }

        private sealed class LayerVisibility(Tables tables, double globalLinetypeScale = 1)
        {
            private readonly Dictionary<string, Layer> layers = (tables?.method_12().OfType<Table>() ?? [])
                .Where(table => table.Name == "LAYER")
                .SelectMany(table => table.method_12().OfType<Layer>())
                .GroupBy(layer => layer.Name, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(group => group.Key, group => group.First(), StringComparer.OrdinalIgnoreCase);

            private readonly Dictionary<string, global::SteelsCAM.CadCam.Shared.DXFLibrary.LineType> linetypes = (tables?.method_12().OfType<Table>() ?? [])
                .Where(table => table.Name == "LTYPE")
                .SelectMany(table => table.method_12().OfType<global::SteelsCAM.CadCam.Shared.DXFLibrary.LineType>())
                .GroupBy(type => type.PatternName, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(group => group.Key, group => group.First(), StringComparer.OrdinalIgnoreCase);

            internal static string ResolveLayer(Entity entity, string inheritedLayer)
            {
                return entity.DisplayAttributes?.Layer is { Length: > 0 } and not Layer.DefaultLayer and var layer
                    ? layer : inheritedLayer ?? Layer.DefaultLayer;
            }

            internal DxfColor ResolveColor(Entity entity, string layer, DxfColor? insertColor)
            {
                EntityDisplayAttributes attributes = entity.DisplayAttributes;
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
                return string.IsNullOrEmpty(entity.DisplayAttributes?.Linetype) ? DxfLinePattern.ByLayer
                    : entity.DisplayAttributes.Linetype.ToUpperInvariant();
            }

            internal DxfLinePattern? ResolveLinetype(Entity entity, string layer, DxfLinePattern insertPattern)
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
                    : linetypes.TryGetValue(name, out global::SteelsCAM.CadCam.Shared.DXFLibrary.LineType? linetype) && linetype.Pattern is { } pattern
                    ? pattern
                    : throw new InvalidDataException(string.Format(CultureInfo.CurrentCulture,
                    LocalizedText.Get("DxfImport.UnsupportedLinetype"), name, entity.SourceLine));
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
                EntityDisplayAttributes attributes = entity.DisplayAttributes;
                if (attributes == null)
                {
                    return;
                }

                shape.DxfLayerColor = definition?.Color;
                shape.DxfUsesInsertLayer = inheritedLayer != null && (string.IsNullOrEmpty(attributes.Layer) || attributes.Layer == Layer.DefaultLayer);
                shape.DxfEntityColor = new DxfColor(attributes.ColorIndex, attributes.TrueColor);
                DxfColor effective = ResolveColor(entity, layer, insertColor);
                shape.DxfEntityLinetype = EntityLinetype(entity);
                if (!string.IsNullOrEmpty(definition?.Linetype) && linetypes.TryGetValue(definition.Linetype, out global::SteelsCAM.CadCam.Shared.DXFLibrary.LineType? lineType))
                {
                    shape.DxfLayerPattern = lineType.Pattern;
                }

                DxfLinePattern? displayPattern = ResolveLinetype(entity, layer, insertPattern);
                double? patternScale = displayPattern is { Segments.Length: > 0 } ? attributes.LinetypeScale * globalLinetypeScale : null;
                if (patternScale is double lengthScale && (!double.IsFinite(lengthScale) || lengthScale <= 0 ||
                    !double.IsFinite(lengthScale * displayPattern.Segments.Sum(double.Abs))))
                {
                    throw new InvalidDataException(string.Format(CultureInfo.CurrentCulture,
                        LocalizedText.Get("DxfImport.UnsupportedLinetype"), displayPattern.Name, entity.SourceLine));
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
                    if (item.ObjectType == CommonEnums.eShape.Dimension || shape.IsDxfHatch)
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

            private readonly ILookup<string, Block> definitions = blocks.method_12().OfType<Block>()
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
                    foreach (object entity in definition.method_12())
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
                            case global::SteelsCAM.CadCam.Shared.DXFLibrary.SolidHatch hatch:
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
                                AddPolylines(polyline, DrawLWPolyLineDxfNew(polyline) ?? []);
                                continue;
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
                            global::SteelsCAM.CadCam.Shared.DXFLibrary.SolidHatch hatch => ImportHatch(hatch),
                            _ => null
                        };
                        if (shape is TextTool textShape && string.Equals(textShape.TextParam.Text.Trim(), "NIL", StringComparison.OrdinalIgnoreCase))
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
                    IDrawObject expanded = ShapeFactory.CreateShape(CommonEnums.eShape.Insert,
                        new InsertParameter(insert.X, insert.Y, geometry, moveObjects: false));
                    visibility.Apply(insert, expanded, inheritedLayer, inheritedColor, inheritedPattern);
                    return expanded;

                    void AddPolylines(Entity entity, List<IDrawObject> shapes)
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
                return new(string.Format(CultureInfo.CurrentCulture, LocalizedText.Get(key), name));
            }
        }

        public static IDrawObject DrawSPLineDXF(Entity entity0)
        {
            SpLine spline = (SpLine)entity0;
            List<UnitPoint> controls = spline.PreciseControls ?? spline.ControlPoints.ConvertAll(point => new UnitPoint(point.X, point.Y));
            List<double> knots = spline.PreciseKnots ?? spline.KnotPoints.ConvertAll(value => (double)value);
            List<double> weights = spline.PreciseWeights ?? spline.Weights.ConvertAll(value => (double)value);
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
            return ShapeFactory.CreateShape(CommonEnums.eShape.Spline, parameter, spline.Color);
        }

        public List<CAMShapeTool> OpenCamShapes(string string0)
        {
            List<IDrawObject> list_ = Open(string0);
            Configuration configuration = Configuration.GetConfiguration();
            List<CloseShapeTool> connectedShapes = GetConnectedShapes(list_, configuration.ToleranceValue);
            List<CAMShapeTool> list = [];
            List<CloseShapeTool> list2 = [];
            List<CloseShapeTool> list3 = [];
            List<CloseShapeTool> list4 = [];
            foreach (CloseShapeTool item3 in connectedShapes)
            {
                if (item3.OperationMode.Mode == CommonEnums.eOperationMode.Marking)
                {
                    item3.CloseShapeParam.DrawingObjects.ForEach(idrawObject_0 =>
                    {
                        idrawObject_0.OperationMode.Mode = CommonEnums.eOperationMode.Marking;
                    });
                    list3.Add(item3);
                    continue;
                }
                if (item3.OperationMode.Mode == CommonEnums.eOperationMode.OpenShape)
                {
                    item3.CloseShapeParam.DrawingObjects.ForEach(idrawObject_0 =>
                    {
                        idrawObject_0.OperationMode.Mode = CommonEnums.eOperationMode.OpenShape;
                    });
                    list4.Add(item3);
                    continue;
                }
                bool flag = false;
                IDrawObject drawObject = item3.CloseShapeParam.DrawingObjects.First().Clone();
                IDrawObject drawObject2 = item3.CloseShapeParam.DrawingObjects.Last().Clone();
                if (item3.CloseShapeParam.DrawingObjects.Count < 3)
                {
                    continue;
                }
                item3.CloseShapeParam.DrawingObjects.RemoveAt(0);
                item3.CloseShapeParam.DrawingObjects.RemoveAt(item3.CloseShapeParam.DrawingObjects.Count - 1);
                CloseShapeTool? closeShapeTool = CloseShapeTool.GetClosedShapes(item3.CloseShapeParam.DrawingObjects).FirstOrDefault();
                if (closeShapeTool != null)
                {
                    if ((item3.IsPointInside(drawObject.ShapeParam.Points.First()) && item3.IsPointInside(drawObject.ShapeParam.Points.Last())) || (item3.IsPointInside(drawObject2.ShapeParam.Points.First()) && item3.IsPointInside(drawObject2.ShapeParam.Points.Last())))
                    {
                        flag = true;
                    }
                    if (flag)
                    {
                        list2.Add(closeShapeTool);
                        continue;
                    }
                    CloseShapeTool item = closeShapeTool;
                    list2.Add(item);
                    CAMShapeTool item2 = CAMShapeTool.CreateCAMShape(list2, list3, list4);
                    list2.Clear();
                    list3.Clear();
                    list4.Clear();
                    list.Add(item2);
                }
            }
            foreach (CAMShapeTool item4 in list)
            {
                if (item4.CAMShapeParam.ClosedShapeOuterLayer != null)
                {
                    item4.UpdateMeasurementsAndLocation();
                }
                item4.UniqueID = IDrawObject.GenerateNewID("CAM");
            }
            return list;
        }

        public static List<CloseShapeTool> GetConnectedShapes(List<IDrawObject> list0, double double0)
        {
            List<CloseShapeTool> list = [];
            list0 = list0.FilterIdrawObjectsForInsertTool();
            List<IDrawObject> list2 = [.. list0.Where(idrawObject_0 => idrawObject_0.ObjectType is not CommonEnums.eShape.MText and not CommonEnums.eShape.Text and not CommonEnums.eShape.Insert and not CommonEnums.eShape.Dimension and not CommonEnums.eShape.ErrorTool)];
            List<IDrawObject> list3 = [];
            for (int num = 0; num < list2.Count; num++)
            {
                IDrawObject drawObject = list2[num];
                switch (drawObject.ObjectType)
                {
                    case CommonEnums.eShape.Arc:
                        {
                            ArcTool arcTool = (ArcTool)drawObject;
                            OperationInfo operationMode = drawObject.OperationMode;
                            string id = drawObject.Id;
                            drawObject = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, new CurveParameter(arcTool.ArcParam.CenterPoint, arcTool.ArcParam.Radius, arcTool.ArcParam.StartPoint, arcTool.ArcParam.EndPoint, arcTool.ArcParam.Direction));
                            drawObject.Id = id;
                            drawObject.OperationMode = operationMode;
                            goto default;
                        }
                    default:
                        list3.Add(drawObject);
                        break;
                    case CommonEnums.eShape.Rectangle:
                    case CommonEnums.eShape.PolyLine:
                        {
                            UnitPoint[] polylinePoints = drawObject.GetPolylinePoints(isAllPoints: true);
                            if (polylinePoints[0] == polylinePoints[^1])
                            {
                                List<UnitPoint> list4 = [.. polylinePoints.Take(polylinePoints.Length - 1).Distinct()];
                                list4.Add(polylinePoints[0]);
                                polylinePoints = [.. list4];
                            }
                            else
                            {
                                polylinePoints = [.. polylinePoints.Distinct()];
                            }
                            list3.AddRange(PolyLineTool.GetLines(polylinePoints));
                            break;
                        }
                }
            }
            List<IDrawObject> list5 = [.. list3];
            if (list3.Count == 0)
            {
                return list;
            }
            List<IDrawObject> list6 = [];
            for (int num2 = 0; num2 < list5.Count; num2++)
            {
                IDrawObject drawObject2 = list5[num2];
                UnitPoint[] polylinePoints2 = drawObject2.GetPolylinePoints(isAllPoints: false);
                UnitPoint unitPoint = polylinePoints2[0];
                UnitPoint unitPoint2 = polylinePoints2[^1];
                _ = list3.Remove(drawObject2);
                list6.Add(drawObject2);
                for (int num3 = 0; num3 < list3.Count; num3++)
                {
                    IDrawObject drawObject3 = list3[num3];
                    UnitPoint[] polylinePoints3 = drawObject3.GetPolylinePoints(isAllPoints: false);
                    UnitPoint unitPoint3 = polylinePoints3[0];
                    UnitPoint unitPoint4 = polylinePoints3[^1];
                    if (unitPoint2.IsConnected(unitPoint3, double0))
                    {
                        list6.Add(drawObject3);
                        _ = list5.Remove(drawObject3);
                        unitPoint2 = unitPoint4;
                        _ = list3.Remove(drawObject3);
                        num3 = -1;
                    }
                    else if (unitPoint2.IsConnected(unitPoint4, double0))
                    {
                        drawObject3.ShapeParam.ChangeParameterOrder();
                        list6.Add(drawObject3);
                        _ = list5.Remove(drawObject3);
                        unitPoint2 = unitPoint3;
                        _ = list3.Remove(drawObject3);
                        num3 = -1;
                    }
                    else if (unitPoint.IsConnected(unitPoint4, double0))
                    {
                        list6.Insert(0, drawObject3);
                        _ = list5.Remove(drawObject3);
                        unitPoint = unitPoint3;
                        _ = list3.Remove(drawObject3);
                        num3 = -1;
                    }
                    else if (unitPoint.IsConnected(unitPoint3, double0))
                    {
                        drawObject3.ShapeParam.ChangeParameterOrder();
                        list6.Insert(0, drawObject3);
                        _ = list5.Remove(drawObject3);
                        unitPoint = unitPoint4;
                        _ = list3.Remove(drawObject3);
                        num3 = -1;
                    }
                }
                for (int num4 = 0; num4 < list6.Count; num4++)
                {
                    IDrawObject drawObject4 = list6[num4];
                    if (drawObject4.ObjectType == CommonEnums.eShape.Curve)
                    {
                        CurveParameter curveParameter = (CurveParameter)drawObject4.ShapeParam;
                        if (curveParameter.Direction == CommonEnums.eArc3PDirection.kCW)
                        {
                            curveParameter.ChangeParameterOrder();
                        }
                        string id2 = list6[num4].Id;
                        OperationInfo operationMode2 = list6[num4].OperationMode;
                        list6[num4] = ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(curveParameter.CenterPoint, curveParameter.Radius, curveParameter.StartAngle, curveParameter.EndAngle));
                        list6[num4].Id = id2;
                        list6[num4].OperationMode = operationMode2;
                    }
                }
                list.Add(CloseShapeTool.CreateCloseShapeFromShapes(list6));
                list6.Clear();
            }
            return list;
        }

        private static void Smethod11(Document document_0)
        {
            Table table = new("STYLE");
            table.AddTableEntry(new Style("SerifStyle", bool0: false, 0.0, 1.0, 0.0, bool1: false, bool2: false, "Microsoft Sans Serif"));
            Tables tables = new();
            tables.addTable(table);
            document_0.SetTables(tables);
        }

        private static string Smethod12(Tables tables_0, string string_0)
        {
            foreach (Table item in tables_0.method_12())
            {
                foreach (TableEntry item2 in item.method_12())
                {
                    if (!(item2.Name == string_0))
                    {
                        continue;
                    }
                    for (int i = 0; i < item2.method_11(); i++)
                    {
                        string text = item2.method_8(i).code.ToString();
                        if (text == "3")
                        {
                            return Convert.ToString(item2.method_8(i).data).Trim();
                        }
                    }
                }
            }
            return string.Empty;
        }

        public static IDrawObject ConvertDimensionMTextToText(Entity entity)
        {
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
            return ShapeFactory.CreateShape(CommonEnums.eShape.Text, parameter, text.Color);
        }

        public static IDrawObject DrawDimensionTextDxf(Entity entity0, Tables tables0, bool bool0)
        {
            Text? text = entity0 as Text;
            string textString = text.TextString;
            if (string.IsNullOrEmpty(textString))
            {
                return null;
            }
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
            if (!string.IsNullOrEmpty(text.StyleName))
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
            return ShapeFactory.CreateShape(CommonEnums.eShape.Text, textParameter2, text.Color);
        }

    }
}
