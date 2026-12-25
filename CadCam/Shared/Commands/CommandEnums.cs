namespace SteelsFab.CadCam.Shared.Commands
{
    internal static class CommandEnums
    {
        public enum ErrorDisplayCommandType
        {
            Detect,
            Fix
        }

        public enum InputPropertyStatus
        {
            Unlocked,
            Locked
        }

        public enum CommandStatusExtended
        {
            None,
            Select,
            OperationFailed,
            EditProperty,
            Step1,
            Step2,
            Step3,
            Step4
        }

        public enum CommandStatus
        {
            None,
            Select,
            CopyStart,
            CopyMove,
            CopyEnd,
            MoveStart,
            Moving,
            MoveEnd,
            MeetLinesStarted,
            MeetLinesSelectLine1,
            MeetLinesSelectLine2,
            TrimExtendStarted,
            TrimExtendSelectObjects,
            TrimExtendSelectTrimToLine,
            TrimCompleted,
            LineToArcStarted,
            LineToArcSelectObjects,
            LineToArcSelectionDone,
            DimensionPoint1,
            DimensionPoint2,
            DimensionCalculate,
            DimensionReset,
            DeleteLeadsAndAutoGenerate,
            ManualCuttingOrder,
            CopyAsArrayStart,
            CopyAsArrayMove,
            CopyAsArrayEnd,
            OffsetStarted,
            OffsetSelectObjects,
            OffsetSelectOffsetValue,
            OffsetSelectOffsetSide,
            OffsetSelectionDone,
            DrawStart,
            DrawMove,
            DrawEnd,
            SelectStart,
            SelectMove,
            SelectEnd,
            DeletedShape,
            AutoToolPathGenerated,
            CleardToolPath,
            MoveLeadInLeadOut,
            RotateSelectReferancePoint,
            Rotate,
            RotateCamShape,
            DrawRemnant,
            DrawWithInputDialog,
            SLTextDrawingStarted,
            ManuallyAutotoolpathForPart,
            ImportDXFStart,
            ImportDXFMove,
            ImportDXFEnd,
            ModifyLeadCommandStartSelection,
            ModifyLeadCommandStartEdit,
            ModifyLeadCommandEndEdit,
            ChamferLinesStarted,
            ChamferLinesSelectLine1,
            ChamferLinesSelectLine2,
            StepLinesStarted,
            StepLinesSelectLine1,
            StepLinesSelectLine2,
            RoundCornerLinesStarted,
            RoundCornerLinesSelectLine1,
            RoundCornerLinesSelectLine2,
            ShapeDimensionStartSelect,
            CutManyPartsWithSingleLeadInManuallySelectShape1,
            CutManyPartsWithSingleLeadInManuallySelectShape2,
            SelectShapeToEditProperty,
            OperationFailed,
            ExtendSpecifyCuttingEdges,
            ExtendSpecifySegmentToExtend,
            TrimSpecifyCuttingEdges,
            TrimSpecifySegmentToTrim,
            CorrectContourCountContourAndNodes,
            CorrectContourDoCorrection,
            CommonCutEdgeSelect,
            CommonCutEdgeSelected,
            CopyAsArrayCadInit,
            CopyAsArrayCadInited,
            ScaleStarted,
            ScaleEnded,
            MirrorCadInit,
            MirrorCadInited,
            SelectObject1,
            SelectObject2,
            SelectObject,
            RotateCadInit,
            RotateCadInited
        }

        public enum CommandType
        {
            DimensionHorizontal = 1,
            DimensionVertical,
            DimensionDiagonal,
            MirrorHorizontal,
            MirroVertical,
            RemnantAuto,
            RemnantManual,
            RemnantDelete,
            RemnantDeleteAll,
            RemnantSave,
            DimensionPolar,
            DimensionAngular,
            DimensionDiameter
        }

        public enum CommandSenderType
        {
            None,
            MouseDown,
            MouseMove,
            MouseUp,
            MouseDownRight
        }

        public enum KeySenderType
        {
            None,
            KeyDown,
            KeyUp
        }

        public enum OutputFileType
        {
            DXF,
            ESSI,
            GCode
        }

        public enum ImageFormats
        {
            PNG,
            BMP,
            JPG
        }
    }
}
