using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.Command.CommandParameter;
using SteelsCAM.CadCam.DrawingHelperForms.InputParamClasses;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.Canvases;

namespace SteelsCAM.CadCam
{
    public class TextToolInputDataParameter : ShapeEditInputParameters
    {
        public const string VARIES = "*VARIES*";

        [CompilerGenerated]
        private string string_0;

        [CompilerGenerated]
        private double double_0;

        [CompilerGenerated]
        private double double_1;

        [CompilerGenerated]
        private double double_2;

        [CompilerGenerated]
        private string string_1;

        [CompilerGenerated]
        private CadFontStyle fontStyle_0;

        [CompilerGenerated]
        private CommonEnums.eMeasurementUnit eMeasurementUnit_0;

        [CompilerGenerated]
        private string string_2;

        [CompilerGenerated]
        private CadFont font_0;

        [CompilerGenerated]
        private string fontFamily_0;

        [CompilerGenerated]
        private double double_3;

        [CompilerGenerated]
        private VectorTextParam.VectorType vectorType_0;

        [CompilerGenerated]
        private bool bool_0;

        [LocalizedDisplayName("EnterText")]
        [LocCategory("EnterText")]
        [Attribute0(0)]
        [TypeConverter(typeof(TextStringConvertor))]
        [LocalizedDescription("SELECT_TEXT_FONT_SETTINGS")]
        public string Text
        {
            [CompilerGenerated]
            get
            {
                return string_0;
            }
            [CompilerGenerated]
            set
            {
                string_0 = value;
            }
        }

        [Attribute0(1)]
        [LocalizedDescription("SELECT_TEXT_FONT_SETTINGS")]
        [LocalizedDisplayName("TEXT_HEIGHT")]
        public double FontSize
        {
            [CompilerGenerated]
            get
            {
                return double_0;
            }
            [CompilerGenerated]
            set
            {
                double_0 = value;
            }
        }

        [LocalizedDisplayName("TEXT_WIDTH")]
        [LocalizedDescription("SELECT_TEXT_FONT_SETTINGS")]
        [Attribute0(2)]
        public double TextWidth
        {
            [CompilerGenerated]
            get
            {
                return double_1;
            }
            [CompilerGenerated]
            set
            {
                double_1 = value;
            }
        }

        [LocalizedDisplayName("SLANT")]
        [Attribute0(3)]
        [LocalizedDescription("SELECT_TEXT_FONT_SETTINGS")]
        public double SkewAngle
        {
            [CompilerGenerated]
            get
            {
                return double_2;
            }
            [CompilerGenerated]
            set
            {
                double_2 = value;
            }
        }

        public string FontStyleValue
        {
            [CompilerGenerated]
            get
            {
                return string_1;
            }
            [CompilerGenerated]
            set
            {
                string_1 = value;
            }
        }

        [Attribute0(4)]
        [LocalizedDisplayName("TEXT_STYLE")]
        [LocalizedDescription("SELECT_TEXT_FONT_SETTINGS")]
        public CadFontStyle FontStyle
        {
            [CompilerGenerated]
            get
            {
                return fontStyle_0;
            }
            [CompilerGenerated]
            set
            {
                fontStyle_0 = value;
            }
        }

        [LocalizedDescription("SELECT_TEXT_FONT_SETTINGS")]
        [LocalizedDisplayName("UNITS")]
        [Attribute0(5)]
        [ReadOnly(true)]
        public CommonEnums.eMeasurementUnit Units
        {
            [CompilerGenerated]
            get
            {
                return eMeasurementUnit_0;
            }
            [CompilerGenerated]
            set
            {
                eMeasurementUnit_0 = value;
            }
        }

        public string FontFamilyValue
        {
            [CompilerGenerated]
            get
            {
                return string_2;
            }
            [CompilerGenerated]
            set
            {
                string_2 = value;
            }
        }

        [LocalizedDescription("SELECT_TEXT_FONT_SETTINGS")]
        [Attribute0(6)]
        [LocalizedDisplayName("TEXT_FONT")]
        public CadFont Font
        {
            [CompilerGenerated]
            get
            {
                return font_0;
            }
            [CompilerGenerated]
            set
            {
                font_0 = value;
            }
        }

        public string FontFamily
        {
            [CompilerGenerated]
            get
            {
                return fontFamily_0;
            }
            [CompilerGenerated]
            set
            {
                fontFamily_0 = value;
            }
        }

        public double FontAngle
        {
            [CompilerGenerated]
            get
            {
                return double_3;
            }
            [CompilerGenerated]
            set
            {
                double_3 = value;
            }
        }

        public VectorTextParam.VectorType VectorTextType
        {
            [CompilerGenerated]
            get
            {
                return vectorType_0;
            }
            [CompilerGenerated]
            set
            {
                vectorType_0 = value;
            }
        }

        public bool IsContinuousDrawing => VectorTextType == VectorTextParam.VectorType.Continue;

        public bool IsVector
        {
            [CompilerGenerated]
            get
            {
                return bool_0;
            }
            [CompilerGenerated]
            set
            {
                bool_0 = value;
            }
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

        public override void UpdateOriginalObjects(List<IDrawObject> shapesToUpdate, ICanvas iCurrentCanvas)
        {
            foreach (IDrawObject item in shapesToUpdate)
            {
                TextParameter textParameter = item.ShapeParam as TextParameter;
                if (!IsVector)
                {
                    if (!string.IsNullOrEmpty(Text) && !Text.Equals("*VARIES*"))
                    {
                        textParameter.Text = Text;
                    }
                    if (ParameterHelper.IsValidValue(FontSize))
                    {
                        textParameter.FontSize = FontSize;
                    }
                    if (ParameterHelper.IsValidValue(TextWidth))
                    {
                        textParameter.TextWidth = TextWidth;
                    }
                    if (ParameterHelper.IsValidValue(SkewAngle))
                    {
                        textParameter.ObliqueAngle = SkewAngle;
                    }
                    if (ParameterHelper.IsValidValue(FontAngle))
                    {
                        textParameter.Angle = FontAngle;
                    }
                    if (!string.IsNullOrEmpty(FontStyleValue) && !FontStyleValue.Equals("*VARIES*"))
                    {
                        textParameter.FontStyle = (CadFontStyle)Enum.Parse(typeof(CadFontStyle), FontStyleValue);
                    }
                    if (!string.IsNullOrEmpty(FontFamilyValue) && !FontFamilyValue.Equals("*VARIES*") &&
                        TextHelper.IsStyleAvailable(FontFamilyValue, textParameter.FontStyle))
                    {
                        textParameter.TextFont = new CadFont(FontFamilyValue, (float)textParameter.FontSize, textParameter.FontStyle);
                    }
                }
                if (IsVector)
                {
                    VectorTextParam vectorTextParam = method_0(this);
                    if (vectorTextParam == null)
                    {
                        continue;
                    }
                    if (!string.IsNullOrEmpty(vectorTextParam.Text) && vectorTextParam.Text.Equals("*VARIES*"))
                    {
                        vectorTextParam.Text = textParameter.Text;
                    }
                    UnitPoint unitPoint_ = new(item.GetBoundingRect().Location);
                    if (iCurrentCanvas != null)
                    {
                        CommonCanvas wPFCommonCanvas = iCurrentCanvas as CommonCanvas;
                        bool isCommandBunchStarted;
                        if (!(isCommandBunchStarted = wPFCommonCanvas.DataModel.UndoRedoBuffer.IsCommandBunchStarted))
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
                    item.ShapeParam = textParameter;
                    item.UpdateInRTree();
                }
            }
        }

        private VectorTextParam method_0(TextToolInputDataParameter textToolInputDataParameter_0)
        {
            if (textToolInputDataParameter_0 == null)
            {
                return null;
            }
            VectorTextParam vectorTextParam = new();
            vectorTextParam.FontAngle = textToolInputDataParameter_0.FontAngle;
            vectorTextParam.FontHeight = textToolInputDataParameter_0.FontSize;
            vectorTextParam.SkewAngle = textToolInputDataParameter_0.SkewAngle;
            vectorTextParam.Text = textToolInputDataParameter_0.Text;
            vectorTextParam.TextWidth = textToolInputDataParameter_0.TextWidth;
            vectorTextParam.Units = textToolInputDataParameter_0.Units;
            vectorTextParam.VectorTextType = textToolInputDataParameter_0.VectorTextType;
            return vectorTextParam;
        }

        public override void UpdateOriginalObjects(List<IDrawObject> shapesToUpdate)
        {
        }
    }
}
