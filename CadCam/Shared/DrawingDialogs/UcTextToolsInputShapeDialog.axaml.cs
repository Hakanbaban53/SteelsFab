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
        [CompilerGenerated]
        private TextToolInputDataParameter textToolInputDataParameter_0;

        [CompilerGenerated]
        private List<string> list_0;

        [CompilerGenerated]
        private List<string> list_1;

        [CompilerGenerated]
        private string string_0;

        [CompilerGenerated]
        private string string_1;

        public TextToolInputDataParameter TextToolInputData
        {
            [CompilerGenerated]
            get
            {
                return textToolInputDataParameter_0;
            }
            [CompilerGenerated]
            set
            {
                textToolInputDataParameter_0 = value;
            }
        }

        public List<string> ListFonts
        {
            [CompilerGenerated]
            get
            {
                return list_0;
            }
            [CompilerGenerated]
            set
            {
                list_0 = value;
            }
        }

        public List<string> ListFontStyle
        {
            [CompilerGenerated]
            get
            {
                return list_1;
            }
            [CompilerGenerated]
            set
            {
                list_1 = value;
            }
        }

        public string FontStyleOldValue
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

        public string FontFamilyOldValue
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

        public UcTextToolsInputShapeDialog() : this(new TextToolInputDataParameter())
        {
        }

        public UcTextToolsInputShapeDialog(ShapeEditInputParameters baseInputParameterV2_0)
        {
            InitializeComponent();
            DialogHelper.ApplyLocalizedResources(this, "uctexttoolsinputdialog");
            ShapeType = CommonEnums.eShape.Text;
            ListFonts = new List<string>();
            TextToolInputData = (TextToolInputDataParameter)baseInputParameterV2_0;
            if (string.IsNullOrEmpty(TextToolInputData.Text))
            {
                TextToolInputData.Text = "*VARIES*";
            }
            if (string.IsNullOrEmpty(TextToolInputData.FontFamilyValue) || TextToolInputData.FontFamilyValue.Equals("*VARIES*"))
            {
                TextToolInputData.FontFamilyValue = string.Empty;
            }
            if (string.IsNullOrEmpty(TextToolInputData.FontStyleValue) || TextToolInputData.FontStyleValue.Equals("*VARIES*"))
            {
                TextToolInputData.FontStyleValue = string.Empty;
            }
            ListFontStyle = Enum.GetNames(typeof(CadFontStyle)).ToList();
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

        private List<string> method_0()
        {
            return Enum.GetNames(typeof(VectorTextParam.VectorType)).ToList();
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
                if (comboBox.Name.Equals("cbTextStyle2"))
                {
                    FontStyleOldValue = comboBox.SelectedItem as string;
                }
                else if (comboBox.Name.Equals("cbFontFamily"))
                {
                    FontFamilyOldValue = comboBox.SelectedItem as string;
                }
            }
        }

        private void method_3(object sender)
        {
            if (!(sender is ComboBox comboBox))
            {
                return;
            }
            string string_0 = comboBox.SelectedItem as string;
            if (comboBox.Name.Equals("cbTextStyle2"))
            {
                bool flag = ListFontStyle.Any((string text) => text.Equals(string_0));
                if (string.IsNullOrEmpty(string_0) || !flag)
                {
                    comboBox.SelectedItem = FontStyleOldValue;
                }
            }
            else if (comboBox.Name.Equals("cbFontFamily"))
            {
                bool flag2 = ListFonts.Any((string text) => text.Equals(string_0));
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
            Control invalid = string.IsNullOrWhiteSpace(txtText.Text) ? (Control)txtText
                : cbFontFamily.SelectedItem == null ? cbFontFamily : cbTextStyle2;
            ToolTip.SetTip(invalid, LocalizedText.Get("Wpf.uctexttoolsinputdialog.EnterText"));
            invalid.Focus();
            return false;
        }
    }
}
