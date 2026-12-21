using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.Command.CommandParameter;
using SteelsCAM.CadCam.DrawingHelperForms.InputParamClasses;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.DrawingDialogs.Base;

using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;
using SteelsCAM.Localization;

namespace SteelsCAM.CadCam.DrawingDialogs
{
    public partial class UcTextToolsInputShapeDialog : UcPropertyGridControlBase
    {
        [field: CompilerGenerated]
        public TextToolInputDataParameter TextToolInputData
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public List<string> ListFonts
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public List<string> ListFontStyle
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public string FontStyleOldValue
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public string FontFamilyOldValue
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public UcTextToolsInputShapeDialog() : this(new TextToolInputDataParameter())
        {
        }

        public UcTextToolsInputShapeDialog(ShapeEditInputParameters baseInputParameterV20)
        {
            InitializeComponent();
            DialogHelper.ApplyLocalizedResources(this, "uctexttoolsinputdialog");
            ShapeType = CommonEnums.eShape.Text;
            ListFonts = [];
            TextToolInputData = (TextToolInputDataParameter)baseInputParameterV20;
            if (string.IsNullOrEmpty(TextToolInputData.Text))
            {
                TextToolInputData.Text = "*VARIES*";
            }
            if (string.IsNullOrEmpty(TextToolInputData.FontFamilyValue) || TextToolInputData.FontFamilyValue.Equals("*VARIES*", StringComparison.Ordinal))
            {
                TextToolInputData.FontFamilyValue = string.Empty;
            }
            if (string.IsNullOrEmpty(TextToolInputData.FontStyleValue) || TextToolInputData.FontStyleValue.Equals("*VARIES*", StringComparison.Ordinal))
            {
                TextToolInputData.FontStyleValue = string.Empty;
            }
            ListFontStyle = [.. Enum.GetNames<CadFontStyle>()];
            ListFonts = TextHelper.SystemFontNames(TextToolInputData.FontFamilyValue);
            if (string.IsNullOrEmpty(TextToolInputData.FontStyleValue))
            {
                ListFontStyle.Insert(0, "*VARIES*");
                TextToolInputData.FontStyleValue = "*VARIES*";
            }
            if (string.IsNullOrEmpty(TextToolInputData.FontFamilyValue))
            {
                ListFonts.Insert(0, "*VARIES*");
                TextToolInputData.FontFamilyValue = "*VARIES*";
            }
            cbVectorType.ItemsSource = method_0();
            DataContext = this;
        }

        private void UcTextToolsInputDialog_Loaded(object sender, RoutedEventArgs e)
        {
            Dispatcher.UIThread.Post(() => txtText.Focus(), DispatcherPriority.Render);
        }

        private static List<string> method_0()
        {
            return [.. Enum.GetNames<VectorTextParam.VectorType>()];
        }

        private void cbTextStyle2_GotFocus(object sender, RoutedEventArgs e)
        {
            method_2(sender);
        }

        private void cbTextStyle2_LostFocus(object sender, RoutedEventArgs e)
        {
            method_3(sender);
        }

        private void cbFontFamily_GotFocus(object sender, RoutedEventArgs e)
        {
            method_2(sender);
        }

        private void cbFontFamily_LostFocus(object sender, RoutedEventArgs e)
        {
            method_3(sender);
        }

        private void method_2(object sender)
        {
            if (sender is ComboBox comboBox)
            {
                if (comboBox.Name.Equals("cbTextStyle2", StringComparison.Ordinal))
                {
                    FontStyleOldValue = comboBox.SelectedItem as string;
                }
                else if (comboBox.Name.Equals("cbFontFamily", StringComparison.Ordinal))
                {
                    FontFamilyOldValue = comboBox.SelectedItem as string;
                }
            }
        }

        private void method_3(object sender)
        {
            if (sender is not ComboBox comboBox)
            {
                return;
            }
            string? string_0 = comboBox.SelectedItem as string;
            if (comboBox.Name.Equals("cbTextStyle2", StringComparison.Ordinal))
            {
                bool flag = ListFontStyle.Any(text => text.Equals(string_0, StringComparison.Ordinal));
                if (string.IsNullOrEmpty(string_0) || !flag)
                {
                    comboBox.SelectedItem = FontStyleOldValue;
                }
            }
            else if (comboBox.Name.Equals("cbFontFamily", StringComparison.Ordinal))
            {
                bool flag2 = ListFonts.Any(text => text.Equals(string_0, StringComparison.Ordinal));
                if (string.IsNullOrEmpty(string_0) || !flag2)
                {
                    comboBox.SelectedItem = FontFamilyOldValue;
                }
            }
        }

        internal bool ValidateInput()
        {
            if (!string.IsNullOrWhiteSpace(txtText.Text) && (cbVectorTextTool.IsChecked == true ||
                (cbFontFamily.SelectedItem is string font && !string.IsNullOrWhiteSpace(font) &&
                 cbTextStyle2.SelectedItem is string style && !string.IsNullOrWhiteSpace(style))))
            {
                return true;
            }
            Control invalid = string.IsNullOrWhiteSpace(txtText.Text) ? txtText
                : cbFontFamily.SelectedItem == null ? cbFontFamily : cbTextStyle2;
            ToolTip.SetTip(invalid, LocalizedText.Get("Wpf.uctexttoolsinputdialog.EnterText"));
            _ = invalid.Focus();
            return false;
        }
    }
}
