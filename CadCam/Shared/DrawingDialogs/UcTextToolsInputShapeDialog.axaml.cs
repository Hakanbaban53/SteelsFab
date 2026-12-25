using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs.Base;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsFab.CadCam.CAD.Input.InputParamClasses;

using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;
using SteelsFab.Localization;
using SteelsFab.CadCam.CAD.Commands;

namespace SteelsFab.CadCam.Shared.DrawingDialogs
{
    internal partial class UcTextToolsInputShapeDialog : UcPropertyGridControlBase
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
        public string? FontStyleOldValue
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public string? FontFamilyOldValue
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
            ShapeType = CommonEnums.EShape.Text;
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
            cbVectorType.ItemsSource = Method0();
            DataContext = this;
        }

        private void UcTextToolsInputDialog_Loaded(object sender, RoutedEventArgs e)
        {
            Dispatcher.UIThread.Post(() => txtText.Focus(), DispatcherPriority.Render);
        }

        private static List<string> Method0()
        {
            return [.. Enum.GetNames<VectorTextParam.VectorType>()];
        }

        private void OnCbTextStyle2GotFocus(object sender, RoutedEventArgs e)
        {
            Method2(sender);
        }

        private void OnCbTextStyle2LostFocus(object sender, RoutedEventArgs e)
        {
            Method3(sender);
        }

        private void OnCbFontFamilyGotFocus(object sender, RoutedEventArgs e)
        {
            Method2(sender);
        }

        private void OnCbFontFamilyLostFocus(object sender, RoutedEventArgs e)
        {
            Method3(sender);
        }

        private void Method2(object sender)
        {
            if (sender is ComboBox comboBox)
            {
                if ((comboBox.Name ?? throw new UnreachableException("Name has no value.")).Equals("cbTextStyle2", StringComparison.Ordinal))
                {
                    FontStyleOldValue = comboBox.SelectedItem as string;
                }
                else if (comboBox.Name.Equals("cbFontFamily", StringComparison.Ordinal))
                {
                    FontFamilyOldValue = comboBox.SelectedItem as string;
                }
            }
        }

        private void Method3(object sender)
        {
            if (sender is not ComboBox comboBox)
            {
                return;
            }
            string? string_0 = comboBox.SelectedItem as string;
            if ((comboBox.Name ?? throw new UnreachableException("Name has no value.")).Equals("cbTextStyle2", StringComparison.Ordinal))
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
