using SteelsCAM.CadCam.Shared.Canvases;
using SteelsCAM.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.CAD.Input.InputParamClasses;
using SteelsCAM.CadCam.CAD.Commands;

namespace SteelsCAM.CadCam.Shared.Core
{
    internal class TextToolInputDataParameter : ShapeEditInputParameters
    {
        public const string VARIES = "*VARIES*";

        [field: CompilerGenerated]
        [LocalizedDisplayName("EnterText")]
        [LocCategory("EnterText")]
        [Attribute0(0)]
        [TypeConverter(typeof(TextStringConvertor))]
        [LocalizedDescription("SELECT_TEXT_FONT_SETTINGS")]
        public string? Text
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        [Attribute0(1)]
        [LocalizedDescription("SELECT_TEXT_FONT_SETTINGS")]
        [LocalizedDisplayName("TEXT_HEIGHT")]
        public double FontSize
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        [LocalizedDisplayName("TEXT_WIDTH")]
        [LocalizedDescription("SELECT_TEXT_FONT_SETTINGS")]
        [Attribute0(2)]
        public double TextWidth
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        [LocalizedDisplayName("SLANT")]
        [Attribute0(3)]
        [LocalizedDescription("SELECT_TEXT_FONT_SETTINGS")]
        public double SkewAngle
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public string? FontStyleValue
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        [Attribute0(4)]
        [LocalizedDisplayName("TEXT_STYLE")]
        [LocalizedDescription("SELECT_TEXT_FONT_SETTINGS")]
        public CadFontStyle FontStyle
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        [LocalizedDescription("SELECT_TEXT_FONT_SETTINGS")]
        [LocalizedDisplayName("UNITS")]
        [Attribute0(5)]
        [ReadOnly(true)]
        public CommonEnums.EMeasurementUnit Units
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public string? FontFamilyValue
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        [LocalizedDescription("SELECT_TEXT_FONT_SETTINGS")]
        [Attribute0(6)]
        [LocalizedDisplayName("TEXT_FONT")]
        public CadFont Font
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public string FontFamily
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public double FontAngle
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public VectorTextParam.VectorType VectorTextType
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public bool IsContinuousDrawing => VectorTextType == VectorTextParam.VectorType.Continue;

        [field: CompilerGenerated]
        public bool IsVector
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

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
                    VectorTextParam? vectorTextParam = Method0(this);
                    if (vectorTextParam == null)
                    {
                        continue;
                    }
                    if (!string.IsNullOrEmpty(vectorTextParam.Text) && vectorTextParam.Text.Equals("*VARIES*", StringComparison.Ordinal))
                    {
                        vectorTextParam.Text = (textParameter ?? throw new UnreachableException("textParameter has no value.")).Text;
                    }
                    UnitPoint unitPoint_ = new(item.GetBoundingRect().Location);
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
                        wPFCommonCanvas.DataModel.AddObjects(wPFCommonCanvas.DataModel.ActiveLayer, VectorTextCommand.GetVectorTextDrawObjs(unitPoint_, vectorTextParam));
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

        private static VectorTextParam? Method0(TextToolInputDataParameter? textToolInputDataParameter_0)
        {
            if (textToolInputDataParameter_0 == null)
            {
                return null;
            }
            VectorTextParam vectorTextParam = new()
            {
                FontAngle = textToolInputDataParameter_0.FontAngle,
                FontHeight = textToolInputDataParameter_0.FontSize,
                SkewAngle = textToolInputDataParameter_0.SkewAngle,
                Text = textToolInputDataParameter_0.Text,
                TextWidth = textToolInputDataParameter_0.TextWidth,
                Units = textToolInputDataParameter_0.Units,
                VectorTextType = textToolInputDataParameter_0.VectorTextType
            };
            return vectorTextParam;
        }

        public override void UpdateOriginalObjects(IReadOnlyList<IDrawObject> shapesToUpdate)
        {
        }
    }
}
