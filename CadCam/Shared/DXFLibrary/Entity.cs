using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ImportExport;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using SteelsFab.Localization;

namespace SteelsFab.CadCam.Shared.DXFLibrary
{
    internal abstract class Entity : Element
    {
        private static readonly int[] SupportedGroupCodes =
        [
            0, 5, 102, 330, 360, 100, 67, 410, 8, 6,
            62, 370, 48, 60, 92, 310, 999
        ];

        internal EntityDisplayAttributes? DisplayAttributes { get; private set; }
        internal int SourceLine { get; private set; }

        [field: CompilerGenerated]
        public string? Comment
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public string DrawingLayerName
        {
            get => FindGroup(8).Value as string ?? Layer.DefaultLayer;
            set => AddReplace(8, value);
        }

        protected Entity(string string3, string string4)
        {
            AcceptedGroupCodes.UnionWith(SupportedGroupCodes);
            data_0 = new DxfGroup(0, string3);
            _ = AddGroup(new DxfGroup(8, string4));
        }

        protected Entity()
        {
        }

        public static Entity? ReadEntity(Reader reader)
        {
            System.ArgumentNullException.ThrowIfNull(reader);
            EntityDisplayAttributes? display = reader.CurrentEntityAttributes;
            reader.IncreaseCurrentLineNumberBy1();
            string type = reader.ReadCurrentLine();
            int line = reader.FileLineNumber + 1;
            if (reader.IsEndSection())
            {
                return null;
            }

            reader.ThrowExceptionIfEOFBeforeExpected();
            reader.IncreaseCurrentLineNumberBy1();
            Entity? entity = type switch
            {
                "LINE" => Line.DxfLineRead(reader),
                "ARC" => Arc.DxfArcRead(reader),
                "CIRCLE" => Circle.DxfCircleRead(reader),
                "TEXT" => Text.DxfTextRead(reader),
                "SPLINE" => SpLine.DxfSpLineRead(reader, line),
                "POLYLINE" => PolyLine.DxfPolyLineRead(reader),
                "LWPOLYLINE" => LWPolyLine.DxfLWPolyLineRead(reader),
                "ELLIPSE" => Ellipse.DxfEllipseRead(reader),
                "INSERT" => Insert.DxfInsertRead(reader),
                "DIMENSION" => Dimension.DxfDimensionRead(reader),
                "MTEXT" => MText.DxfTextRead(reader),
                "POINT" => Point.DxfPointRead(reader),
                "HATCH" => SolidHatch.Read(reader) is { } hatch ? hatch : new UnsupportedEntity(type, line),
                _ => ReadUnconvertedRecord(reader, type, line)
            };
            if (entity != null)
            {
                entity.DisplayAttributes = display;
                entity.SourceLine = line;
            }
            return entity;
        }

        private static UnsupportedEntity? ReadUnconvertedRecord(Reader reader, string type, int line)
        {
            while (!reader.IsStartElement())
            {
                reader.ThrowExceptionIfEOFBeforeExpected();
                reader.IncreaseCurrentLineNumberBy2();
            }
            return type is "SEQEND" or "VIEWPORT" ? null : new UnsupportedEntity(type, line);
        }
    }

    internal sealed class EntityDisplayAttributes
    {
        internal const string ProductionRoleApplication = "STEELSFAB_ROLE";
        // Drawings exported while the product was called SteelsCAM name the role this way.
        internal const string OriginalProductionRoleApplication = "STEELSCAM_ROLE";

        internal string? Layer { get; set; }
        internal bool Invisible { get; set; }
        internal bool LayerOff { get; set; }
        internal short ColorIndex { get; set; } = DxfColor.ByLayer;
        internal int? TrueColor { get; set; }
        internal string? Linetype { get; set; }
        internal double LinetypeScale { get; set; } = 1;
        internal bool PaperSpace { get; set; }
        internal ProductionRole ProductionRole { get; set; }
    }

    internal sealed class UnsupportedEntity(string entityType, int line) : Entity
    {
        internal string EntityType => entityType;

        internal InvalidDataException ImportError()
        {
            return new(string.Format(CultureInfo.CurrentCulture, LocalizedText.GetRequired("DxfImport.UnsupportedEntity"), entityType, line));
        }
    }
}
