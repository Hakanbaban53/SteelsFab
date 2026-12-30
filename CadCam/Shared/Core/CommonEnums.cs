using System;
using System.ComponentModel;

namespace SteelsFab.CadCam.Shared.Core
{
    internal static class CommonEnums
    {
        public enum SelectionRectangleType
        {
            LeftToRight,
            RightToLeft
        }

        public enum LineOverLapType
        {
            Line2FullyInsideLine1,
            Line1FullyInsideLine2,
            FullOverlap,
            PartialOverlap,
            NoOverlap
        }

        public enum GuideType
        {
            CommonCutGuide = 1,
            CommonCutLeadGuide,
            CommonCutLeadDirectionGuide
        }

        public enum CheckLeadPointValidation
        {
            None,
            LeadInOnly,
            LeadOutOnly,
            Both
        }

        public enum OptionDialogTabs
        {
            Display,
            PDFSettings,
            ExcelExportSetting,
            ObjectSnap,
            SheetSize,
            SheetMargins,
            LeadInLeadOut,
            BevelCut,
            CuttingPathStrategy,
            SheetPosition,
            Tolerances,
            FileManagement,
            CuttingPathStrategyWithCommonCut,
            All
        }

        public enum PipeOptionDialogTabs
        {
            PipeSheetSize,
            PipeSheetMargins,
            PipeCuttingPathStrategy,
            PipeSimulation
        }

        public enum CanvasLayers
        {
            ActiveLayer,
            BackgroundLayer,
            InformerLayer,
            InActiveLayer,
            SnapPointLayer,
            CrossHairLinesLayer,
            DimensionLayer,
            ImageLayer,
            TemporaryLayer
        }

        public enum EUITheme
        {
            BLUE,
            SILVER,
            BLACK
        }

        public enum EMeasurementUnit
        {
            MM,
            INCH
        }

        public enum NestingAlgorithm
        {
            Cancel,
            ManualNesting,
            BestFitAutoNesting,
            QuickFitAutoNesting,
            IsEditShape,
            OpenNestFile
        }

        public enum EOperationStatus
        {
            None = 0,
            Select = 1,
            Pan = 2,
            Move = 3,
            Draw = 4,
            Edit = 5,
            EditNode = 6,
            Copy = 7,
            Rotate = 8,
            Scale = 9,
            TrimExtendStarted = 21,
            TrimExtendSelectObjects = 22,
            TrimExtendSelectTrimToLine = 23,
            TrimCompleted = 24,
            OffsetStarted = 25,
            OffsetSelectObjects = 31,
            OffsetSelectOffsetValue = 32,
            OffsetSelectOffsetSide = 33,
            OffsetSelectionDone = 34,
            MeetLinesStarted = 35,
            MeetLinesSelectLine1 = 36,
            MeetLinesSelectLine2 = 37,
            LineToArcStarted = 38,
            LineToArcSelectObjects = 39,
            LineToArcSelectionDone = 40,
            ZoomStarted = 41,
            OffsetShapeStarted = 42,
            OffsetShapeSelectObjects = 43,
            OffsetShapeSelectOffsetSide = 44,
            OffsetShapeSelectOffsetValue = 45,
            OffsetShapeSelectionDone = 46,
            CorrectContoursStarted = 51,
            CorrectContoursSelectObjects = 52,
            CorrectContoursSelectionDone = 53,
            DeleteLeadsAndAutoGenerate = 54,
            RotateCAMShape = 55,
            ManualCuttingOrder = 56,
            MoveLeadInLeadOut = 57,
            DrawRemnant = 58,
            DimensionPoint1 = 59,
            DimensionPoint2 = 60,
            DimensionCalculate = 61,
            SelectObject1 = 62,
            SelectObject2 = 63
        }

        public enum EShape
        {
            Line,
            Circle,
            Arc,
            Rectangle,
            Ellipse,
            PolyLine,
            Polygon,
            Text,
            ClosedShape,
            LeadInLeadOut,
            CAMShape,
            CuttingTool,
            Arc2,
            Arc3,
            BezierCurve,
            PolyBezierCurve,
            Remnant,
            Curve,
            Dimension,
            Insert,
            Spline,
            MText,
            RectangleUsingHeightWidth,
            RectangleUsingStartPointEndPoint,
            LineUsingInputDialog,
            CircleUsingInputDialog,
            PolygonUsingInputDialog,
            EllipseUsingInputDialog,
            ErrorTool,
            Point,
            Oval,
            RadiusSlot,
            CommonCutGuide,
            CommonCutLeadGuide,
            CommonCutLeadDirectionGuide,
            JoinTool,
            Square,
            EquilateralTriangle,
            Triangle,
            IrregularShape,
            Image,
            TextMark
        }

        public enum EOperationMode
        {
            Cutting,
            Marking,
            OpenShape,
            Loop,
            MicroJoint,
            CommonCutConsider,
            CommoncutIgnore
        }

        public enum EShapePoints
        {
            Start,
            End
        }

        [Flags]
        public enum ECommandType
        {
            None = 0,
            Select = 1,
            Pan = 2,
            Move = 4,
            Draw = 8,
            Edit = 16,
            EditNode = 32,
            Copy = 64,
            Rotate = 128,
            Scale = 256,
            Trim = 10,
            Offset = 11,
            MeetLines = 12,
            LineToArc = 13,
            ZoomWindow = 14,
            OffsetShape = 15,
            MoveLeadInLeadOut = Edit,
            CorrectContours = 17,
            DrawRemnant = 18,
            DeleteLeadAndAutoGenerate = 19,
            ManualCuttingOrder = 20,
            RotateWithMouse = 21,
            ManualNesting = 22,
            CopyAsArray = 23,
            GroupObjects = 24,
            HorizontalDimension = 25,
            VerticalDimension = 26,
            DiagonalDimension = 27,
            ManualCuttingRepeatOnIdenticalParts = 28,
            Undo = 29,
            Redo = 30,
            ConnectObjects = 31,
            PolarDimension = EditNode,
            AngularDimension = 33,
            DiameterDimension = 34,
            Delete = 35,
            Mirror = 36,
            Bevel = 37,
            DeleteBevel = 38
        }

        public enum EZoomType
        {
            ZoomIn,
            ZoomOut,
            ZoomNormal,
            ZoomCustom
        }

        public enum EPanType
        {
            PanRight,
            PanLeft,
            PanTop,
            PanBottom,
            PanCustom
        }

        public enum EDrawObjectMouseDown
        {
            Done,
            DoneRepeat,
            Continue,
            DoneRepeatNew
        }

        public enum EArc3PDirection
        {
            kCW,
            kCCW
        }

        public enum EApplicationMode
        {
            CAD,
            CAM,
            PipeCad,

            /// <summary>
            /// Pipe cutting, planned for a later version. Nothing in the app switches to it yet, so its dialogs and the
            /// branches that check for it cannot be reached. They are kept on purpose.
            /// </summary>
            PipeCam
        }

        public enum EMyGalleryMode
        {
            OPEN,
            SAVE,
            OpenFromCAM
        }

        public enum EIntersectionResult
        {
            IsInSide = 2,
            IsIntersect = 1,
            NotIntersect = 0
        }

        public enum EFlipType
        {
            XFlip,
            YFlip
        }

        public enum EDXFSections
        {
            SECTION = 2,
            HEADER = 3,
            VARIABLE = 9,
            BLOCKS = 10,
            BLOCK = 11,
            CLASSES = 12,
            CLASS = 13,
            LAYER = 14,
            ENTITIES = 15,
            ENTITY = 16,
            TABLES = 17,
            TABLE = 18,
            LTYPE = 19,
            OBJECTS = 20,
            OBJECT = 21,
            EOF = 22,
            ENDSEC = 23,
            ENDBLK = 24,
            LINES = 25,
            LINE = 26,
            ARCS = 27,
            ARC = 28,
            CIRCLE = 29,
            ELLIPSE = 30,
            POLYLINE = 31,
            LWPOLYLINE = 32,
            POLYGON = 33,
            RECTANGLE = 34,
            VERTEX = 35,
            TEXT = 36,
            SOLID = 37,
            SPLINE = 38,
            INSERT = 39,
            SEQEND = 40,
            STYLE = 41,
            ENDTAB = 42,
            DIMENSION = 43,
            MTEXT = 44,
            THUMBNAILIMAGE = 45,
            POINT = 46,
            ACDSDATA = 47,
            HATCH = 48
        }

        public enum EDXFCodes
        {
            STARTELEMENT0 = 0,
            NAME2 = 2,
            STYLEFONTFILE = 3,
            HANDLE5 = 5,
            STYLE6 = 6,
            COLOR62 = 62,
            LAYER8 = 8,
            X10 = 10,
            Y20 = 20,
            Z30 = 30,
            X11 = 11,
            Y21 = 21,
            Z31 = 31,
            RADIUS40 = 40,
            STARTPARAM = 41,
            ENDPARAM = 42,
            STARTANGLE50 = 50,
            ENDANGLE51 = 51,
            DEFAULTSTARTWIDTH = RADIUS40,
            RATIO = RADIUS40,
            DEFAULTENDWIDTH = STARTPARAM,
            POLYLINEFLAG70 = 70,
            NOOFVERTEXES90 = 90,
            TEXTHEIGHT40 = RADIUS40,
            TEXTROTATION50 = STARTANGLE50,
            HZTEXTJUST72 = 72,
            VTTEXTJUST73 = 73,
            DEFAULTTEXT1 = 1,
            LINETYPESCALE48 = 48,
            ABSENTORZERO67 = 67,
            SUBCLASSMARKER100 = 100,
            EXTRUSIONDIRECTIONX210 = 210,
            EXTRUSIONDIRECTIONY220 = 220,
            EXTRUSIONDIRECTIONZ230 = 230,
            OPTIONAL330 = 330,
            OPTIONAL360 = 360,
            OPTIONAL370 = 370,
            OPTIONAL390 = 390,
            OPTIONAL410 = 410,
            OPTIONAL420 = 420,
            OPTIONAL430 = 430,
            OPTIONAL440 = 440,
            OPTIONAL66 = 66,
            ELEVATION38 = 38,
            TEXTSTYLENAME7 = 7,
            THICKNESS39 = 39,
            TEXTXWIDTH41 = STARTPARAM,
            TEXTOBLIQUEANGLE51 = ENDANGLE51,
            TEXTFLAG71 = 71,
            CONSTANTWIDTH = 43,
            X13 = 13,
            Y23 = 23,
            Z33 = 33,
            X14 = 14,
            Y24 = 24,
            Z34 = Z33,
            NUMBEROFFITPOINTS74 = 74,
            ADDITIONALTEXT3 = STYLEFONTFILE,
            OBJECTVISIBILITY60 = 60,
            HOOKLINE = 75,
            DICTIONARYCODE = 280,
            XSCALEFACTOR = STARTPARAM,
            YSCALEFACTOR = ENDPARAM,
            ZSCALEFACTOR = CONSTANTWIDTH,
            ERROR999 = 999
        }

        public enum ENearestPointType
        {
            NearestMidPoint
        }

        public enum ELeadInLeadOutType
        {
            Line,
            Arc,
            None
        }

        public enum ERotationDirection
        {
            CCW,
            CW,
            Unknown
        }

        public enum PointDirection
        {
            CCW,
            CW,
            Collinear
        }

        public enum PointUpdateStrategy
        {
            UpdateEndPointAndStartPoint,
            UpdateStartPointAndEndPoint
        }

        public enum EArc3Type
        {
            kArc3P132,
            kArc3P123
        }

        public enum ELanguare
        {
            English,
            Turkey,
            Russian,
            Hungarian,
            Polish,
            Arabic,
            Portugese,
            Spanish,
            German
        }

        public enum DimensionType
        {
            Horizontal = 1,
            Vertical,
            Diagonal,
            Align,
            Angular,
            Diameter,
            Radius
        }

        public enum EDrawingColorType
        {
            BackgroundColor = 1,
            DrawingColor,
            SelectedObjectColor,
            MarkingColor,
            OpenShapeColor,
            ToolPathColor,
            RemnantColor,
            LeadInColor,
            LeadOutColor,
            ShadowShape,
            DimensionColor,
            CommonCutColor,
            OverlappingColor,
            ErrorColor,
            UsedSheetPortion,
            MicroJointShape,
            PiercingHoleColor,
            TopBevelColor,
            BottomBevelColor,
            LastCutEdge,
            BevelPiercingHoleColor,
            BevelSelectedObjectColor,
            InvalidRemnantColor,
            SnapPointColor,
            TrackLineColor,
            AcquiredSnapPointColor,
            GuideLineColor,
            ZeroPiercingHoleColor,
            CrossHairLinesColor,
            CutEdgeColor,
            NotCutEdgeColor,
            OriginPointColor
        }

        public enum CommonCutType
        {
            None,
            Type1,
            Type2,
            PartByPartCut,
            SliceCut
        }

        public enum ManualCommonCutType
        {
            MirrorFirst,
            RotationFirst,
            MovementFirst
        }

        public enum ManualCommonCutLevel
        {
            MultipleLines,
            SingleLine
        }

        [Flags]
        public enum AutocadDimensionTypeFlag
        {
            Linear = 0,
            Aligned = 1,
            Angular = 2,
            Diameter = Aligned | Angular,
            Radius = 4,
            Angular3Point = Aligned | Radius,
            Ordinate = Angular | Radius,
            BlockReference = 0x20,
            OrdinteType = 0x40,
            UserTextPosition = 0x80
        }

        public enum BevelOperationMode
        {
            Normal,
            NormalExtended,
            Bevel
        }

        public enum ApplyOperationMode
        {
            Cancel,
            OnlyCurrentPart,
            SamePositionParts,
            AllIdenticalParts
        }

        public enum LeadPointType
        {
            OriginLeadPoint,
            OuterCloseShapeLeadPoint,
            InnerCloseShapeLeadPoint,
            MarkingShapeLeadPoint,
            OpenShapeLeadPoint,
            MicroJointCloseShapeLeadPoint,
            MicroJointLeadPoint,
            AutoCommonCutLeadPoint,
            AutoOrderedCommonCutCloseShapeLeadPoint,
            AutoOrderedCommonCutLeadPoint,
            CommonCutLeadPoint,
            GroupedCommonCutLeadPoint,
            ManualCommonCutLeadPoint,
            BevelCloseShapeLeadPoint,
            BevelLeadPoint,
            LastCutCloseShapeLeadPoint,
            LastCutEdgeLeadPoint,
            RemnantLeadPoint,
            CutEdgeNotCutEdgeCloseShapeLeadPoint,
            CutEdgeNotCutEdgeLeadPoint,
            TransitBevelLeadpoint
        }

        public enum MarginType
        {
            Left,
            Top,
            Right,
            Bottom
        }

        public enum PropertyGridUserControlType
        {
            TextSettings,
            SheetMargins,
            SheetSize,
            OffsetCAD,
            SaveNesting,
            RotateWithAngle,
            ConnectPartManually,
            ReduceNodes,
            ConvertToArcs,
            LeadLength,
            MoveOrigin,
            Chamfer,
            StepLine,
            RoundCorner,
            PipeSheetMargins,
            PipeSheetSize
        }

        public enum RectangleSide
        {
            Left,
            Top,
            Right,
            Bottom
        }

        public enum SheetPosition
        {
            Type1 = 1,
            Type2
        }

        public enum FileExtension
        {
            DXF,
            ESSI,
            ESSIPDF,
            PDF,
            GCODE,
            EXCEL,
            CCA,
            CAM,
            IMAGE,
            PIPE,
            NC,
            LXD,
            LegacyCca,
            Zip,
            LogoImage,
            XPS,
            PRN,
            XyGCode
        }

        public enum CursorType
        {
            None,
            ArrowWithSquare,
            Crosshair,
            Move,
            Rotate,
            HourGlass,
            DefaultArrow,
            Blank,
            Hand
        }

        public enum SnapPointType
        {
            GridSnapPoint,
            OriginSnapPoint,
            CenterSnapPoint,
            DivisionSnapPoint,
            FromSnapPoint,
            IntersectSnapPoint,
            InsertionSnapPoint,
            MidPointSnapPoint,
            NearestSnapPoint,
            NodeSnapPoint,
            PerpendicularSnapPoint,
            QuadrantSnapPoint,
            TangentSnapPoint,
            VertexSnapPoint,
            TemporaryTrackSnapPoint,
            ExtensionSnapPoint,
            AcquiredSnapPoint
        }

        public enum SnapPointMode
        {
            None,
            NonCalculative,
            Calculative
        }

        public enum TrackingTypes
        {
            TemporaryTracking = 1,
            CrossHairTracking,
            ExtentionTracking
        }

        public enum CompareObjectsBy
        {
            Id,
            FamilyId,
            UniqueId
        }

        public enum CutEdgeNotCutEdgeMode
        {
            None,
            CutEdge,
            NotCutEdge
        }

        public enum LeadFormulaType
        {
            LineLine,
            LineArc,
            ArcLine,
            ArcArc,
            Circle,
            Ellipse,
            OnlyLine,
            OnlyArc
        }

        public enum TryLeadAt
        {
            PointAt315Angle,
            StartPoint,
            MidPoint,
            EndPoint,
            IntersectionPoint
        }

        public enum LeadLocationStrategy
        {
            BottomRight,
            RightBottom,
            BottomLeft,
            LeftBottom,
            TopLeft,
            LeftTop,
            TopRight,
            RightTop
        }

        public enum CuttingStrategy
        {
            Strategy1,
            Strategy2,
            Strategy3,
            Strategy4,
            Strategy5
        }

        public enum AxisDirection
        {
            Positive,
            Negetive
        }

        public enum RulerStyle
        {
            Thin,
            Thick
        }

        public enum MessageBoxButtons
        {
            OkCancel,
            YesNo,
            ContinueCancel,
            DoNotShowAgainOk,
            Ok,
            YesNoCancel
        }

        public enum MessageBoxResult
        {
            None,
            Ok,
            Yes,
            No,
            Cancel
        }

        public enum MessageBoxIcon
        {
            None,
            Information,
            Question,
            Warning,
            Error
        }

        public enum DrawingObjectCollectionType
        {
            None,
            OnlyLines,
            OnlyArcs,
            LinesAndArcs
        }

        public enum DrawingObjectPointType
        {
            StartPoint,
            MidPoint,
            EndPoint,
            CenterPoint
        }

        public enum DimensionOwnerType
        {
            NoOwner,
            SingleOwner,
            MultipleOwner
        }

        public enum SearchElementBy
        {
            Name,
            Tag
        }

        public enum Quadrant
        {
            First,
            Second,
            Third,
            Fourth
        }

        public enum MatrixType
        {
            First,
            Second,
            Third,
            Fourth
        }

        public enum QuadrantWiseOperationType
        {
            DetectError,
            DetectErrorAndCreateCloseShape,
            CreateCloseShape,
            CreateCamShape,
            GetContour
        }

        public enum DisConnectedPoint
        {
            FirstPoint,
            LastPoint
        }

        public enum CanvasType
        {
            CAD,
            CAM,
            Static,
            Preview
        }

        public enum DrawingInputControlLocation
        {
            LeftTopCorner,
            RightTopCorner
        }

        public enum FeedRateOptions
        {
            Include = 1,
            Nochange78,
            DonotIncludeAll
        }

        public enum SheetOperationMode
        {
            Selected,
            All,
            Cancel
        }

        public enum CuttingPathStragtegyMode
        {
            [Description("All shapes marking then cut")]
            AllShapeMarkThenCut,
            [Description("All sheets marking then cut")]
            AllSheetsmarkThenCut,
            Cancel
        }

        public enum FlyCutAxisOption
        {
            XAxisCuttingDirection,
            YAxisCuttingDirection,
            Cancel
        }

        public enum TextMarkOperationType
        {
            InsertTextMark,
            DeleteTextMark,
            DeleteAllTextMark
        }
    }
}
