using SteelsFab.CadCam.Shared.Canvases;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using SteelsFab.CadCam.CAD.Input.InputParamClasses;
using SteelsFab.CadCam.CAD.Commands;

namespace SteelsFab.CadCam.Shared.Core
{
    internal class TextToolInputDataParameter : ShapeEditInputParameters
    {
        public const string VARIES = "*VARIES*";

        [LocalizedDisplayName("EnterText")]
        [LocCategory("EnterText")]
        [PropertyOrderAttribute(0)]
        [TypeConverter(typeof(TextStringConverter))]
        [LocalizedDescription("SELECT_TEXT_FONT_SETTINGS")]
        public string? Text { get; set; }

        [PropertyOrderAttribute(1)]
        [LocalizedDescription("SELECT_TEXT_FONT_SETTINGS")]
        [LocalizedDisplayName("TEXT_HEIGHT")]
        public double FontSize { get; set; }

        [LocalizedDisplayName("TEXT_WIDTH")]
        [LocalizedDescription("SELECT_TEXT_FONT_SETTINGS")]
        [PropertyOrderAttribute(2)]
        public double TextWidth { get; set; }

        [LocalizedDisplayName("SLANT")]
        [PropertyOrderAttribute(3)]
        [LocalizedDescription("SELECT_TEXT_FONT_SETTINGS")]
        public double SkewAngle { get; set; }

        public string? FontStyleValue { get; set; }

        [PropertyOrderAttribute(4)]
        [LocalizedDisplayName("TEXT_STYLE")]
        [LocalizedDescription("SELECT_TEXT_FONT_SETTINGS")]
        public CadFontStyle FontStyle { get; set; }

        [LocalizedDescription("SELECT_TEXT_FONT_SETTINGS")]
        [LocalizedDisplayName("UNITS")]
        [PropertyOrderAttribute(5)]
        [ReadOnly(true)]
        public CommonEnums.EMeasurementUnit Units { get; set; }

        public string? FontFamilyValue { get; set; }

        [LocalizedDescription("SELECT_TEXT_FONT_SETTINGS")]
        [PropertyOrderAttribute(6)]
        [LocalizedDisplayName("TEXT_FONT")]
        public CadFont Font { get; set; }

        public string FontFamily { get; set; }

        public double FontAngle { get; set; }

        public VectorTextParam.VectorType VectorTextType { get; set; }

        public bool IsContinuousDrawing => VectorTextType == VectorTextParam.VectorType.Continue;

        public bool IsVector { get; set; }

        public TextToolInputDataParameter()
        {
            Font = TextHelper.DefaultFont();
            FontStyle = CadFontStyle.Regular;
            FontSize = 10.0;
            Units = Configuration.GetConfiguration().MeasurementUnit;
            TextWidth = 0.0;
            FontFamily = Font.FamilyName;
        }

        public override void UpdateOriginalObjects(IReadOnlyList<IDrawObject> shapesToUpdate, ICanvas iCurrentCanvas)
        {
            ArgumentNullException.ThrowIfNull(shapesToUpdate);
            foreach (IDrawObject item in shapesToUpdate)
            {
                TextParameter? textParameter = item.ShapeParam as TextParameter;
                if (!IsVector)
                {
                    if (!string.IsNullOrEmpty(Text) && !Text.Equals("*VARIES*", StringComparison.Ordinal))
                    {
                        (textParameter ?? throw new UnreachableException("textParameter has no value.")).Text = Text;
                    }
                    if (ParameterHelper.IsValidValue(FontSize))
                    {
                        (textParameter ?? throw new UnreachableException("textParameter has no value.")).FontSize = FontSize;
                    }
                    if (ParameterHelper.IsValidValue(TextWidth))
                    {
                        (textParameter ?? throw new UnreachableException("textParameter has no value.")).TextWidth = TextWidth;
                    }
                    if (ParameterHelper.IsValidValue(SkewAngle))
                    {
                        (textParameter ?? throw new UnreachableException("textParameter has no value.")).ObliqueAngle = SkewAngle;
                    }
                    if (ParameterHelper.IsValidValue(FontAngle))
                    {
                        (textParameter ?? throw new UnreachableException("textParameter has no value.")).Angle = FontAngle;
                    }
                    if (!string.IsNullOrEmpty(FontStyleValue) && !FontStyleValue.Equals("*VARIES*", StringComparison.Ordinal))
                    {
                        (textParameter ?? throw new UnreachableException("textParameter has no value.")).FontStyle = Enum.Parse<CadFontStyle>(FontStyleValue);
                    }
                    if (!string.IsNullOrEmpty(FontFamilyValue) && !FontFamilyValue.Equals("*VARIES*", StringComparison.Ordinal) &&
                        TextHelper.IsStyleAvailable(FontFamilyValue, (textParameter ?? throw new UnreachableException("textParameter has no value.")).FontStyle))
                    {
                        textParameter.TextFont = new CadFont(FontFamilyValue, (float)textParameter.FontSize, textParameter.FontStyle);
                    }
                }
                if (IsVector)
                {
                    VectorTextParam? vectorTextParam = ToVectorTextParam(this);
                    if (vectorTextParam == null)
                    {
                        continue;
                    }
                    if (!string.IsNullOrEmpty(vectorTextParam.Text) && vectorTextParam.Text.Equals("*VARIES*", StringComparison.Ordinal))
                    {
                        vectorTextParam.Text = (textParameter ?? throw new UnreachableException("textParameter has no value.")).Text;
                    }
                    UnitPoint referencePoint4 = new(item.GetBoundingRect().Location);
                    if (iCurrentCanvas != null)
                    {
                        CommonCanvas? wPFCommonCanvas = iCurrentCanvas as CommonCanvas;
                        bool isCommandBunchStarted;
                        if (!(isCommandBunchStarted = (wPFCommonCanvas ?? throw new UnreachableException("wPFCommonCanvas has no value.")).DataModel.UndoRedoBuffer.IsCommandBunchStarted))
                        {
                            wPFCommonCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                        }
                        wPFCommonCanvas.DataModel.DeleteObject(item);
                        wPFCommonCanvas.DataModel.RemoveSelectedObjects();
                        wPFCommonCanvas.DataModel.AddObjects(wPFCommonCanvas.DataModel.ActiveLayer, VectorTextCommand.GetVectorTextDrawObjs(referencePoint4, vectorTextParam));
                        if (!isCommandBunchStarted)
                        {
                            iCurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
                        }
                    }
                }
                else
                {
                    item.ShapeParam = textParameter ?? throw new UnreachableException("textParameter has no value.");
                    item.UpdateInRTree();
                }
            }
        }

        private static VectorTextParam? ToVectorTextParam(TextToolInputDataParameter? textToolInputDataParameter)
        {
            if (textToolInputDataParameter == null)
            {
                return null;
            }
            VectorTextParam vectorTextParam = new()
            {
                FontAngle = textToolInputDataParameter.FontAngle,
                FontHeight = textToolInputDataParameter.FontSize,
                SkewAngle = textToolInputDataParameter.SkewAngle,
                Text = textToolInputDataParameter.Text,
                TextWidth = textToolInputDataParameter.TextWidth,
                Units = textToolInputDataParameter.Units,
                VectorTextType = textToolInputDataParameter.VectorTextType
            };
            return vectorTextParam;
        }

        public override void UpdateOriginalObjects(IReadOnlyList<IDrawObject> shapesToUpdate)
        {
        }
    }
}
