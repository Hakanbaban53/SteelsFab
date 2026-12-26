using SteelsFab.CadCam.Shared.Core;
using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;

namespace SteelsFab.CadCam.Shared.DrawingDialogs
{
    internal partial class MarkingOptionValueModel : INotifyPropertyChanged
    {
        private readonly Configuration configuration = Configuration.GetConfiguration();

        private string text2;

        private string text3;

        private string text4;

        private string text5;

        public string MarkDrillingPoint
        {
            get => text2;
            [MemberNotNull(nameof(text2))]
            set
            {
                text2 = $"{GetValidValue(value)} {configuration.MeasurementUnit}";
                OnPropertyChanged("MarkDrillingPoint");
            }
        }

        public string PierceDrillingPoint
        {
            get => text3;
            [MemberNotNull(nameof(text3))]
            set
            {
                text3 = $"{GetValidValue(value)} {configuration.MeasurementUnit}";
                OnPropertyChanged("PierceDrillingPoint");
            }
        }

        public string MarkCirclePoint
        {
            get => text4;
            [MemberNotNull(nameof(text4))]
            set
            {
                text4 = $"{GetValidValue(value)} {configuration.MeasurementUnit}";
                OnPropertyChanged("MarkCirclePoint");
            }
        }

        public string MarkCenterCross
        {
            get => text5;
            [MemberNotNull(nameof(text5))]
            set
            {
                text5 = $"{GetValidValue(value)} {configuration.MeasurementUnit}";
                OnPropertyChanged("MarkCenterCross");
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        public MarkingOptionValueModel(MarkingOptionSettingValue markigOptionSettingValue0)
        {
            ArgumentNullException.ThrowIfNull(markigOptionSettingValue0);
            MarkDrillingPoint = $"{GetValidValue(markigOptionSettingValue0.MarkDrillingPoint.ToString(System.Globalization.CultureInfo.CurrentCulture))} {configuration.MeasurementUnit}";
            PierceDrillingPoint = $"{GetValidValue(markigOptionSettingValue0.PierceDrillingPoint.ToString(System.Globalization.CultureInfo.CurrentCulture))} {configuration.MeasurementUnit}";
            MarkCirclePoint = $"{GetValidValue(markigOptionSettingValue0.MarkCirclePoint.ToString(System.Globalization.CultureInfo.CurrentCulture))} {configuration.MeasurementUnit}";
            MarkCenterCross = $"{GetValidValue(markigOptionSettingValue0.MarkCenterCross.ToString(System.Globalization.CultureInfo.CurrentCulture))} {configuration.MeasurementUnit}";
        }

        public MarkingOptionSettingValue GetConfigurableValue()
        {
            MarkingOptionSettingValue markingOptionSettingValue = new()
            {
                MarkDrillingPoint = Convert.ToDouble(NonNumericCharacters().Replace(MarkDrillingPoint, string.Empty), System.Globalization.CultureInfo.CurrentCulture),
                PierceDrillingPoint = Convert.ToDouble(NonNumericCharacters().Replace(PierceDrillingPoint, string.Empty), System.Globalization.CultureInfo.CurrentCulture),
                MarkCirclePoint = Convert.ToDouble(NonNumericCharacters().Replace(MarkCirclePoint, string.Empty), System.Globalization.CultureInfo.CurrentCulture),
                MarkCenterCross = Convert.ToDouble(NonNumericCharacters().Replace(MarkCenterCross, string.Empty), System.Globalization.CultureInfo.CurrentCulture)
            };
            return markingOptionSettingValue;
        }

        [GeneratedRegex("[^0-9.]")]
        private static partial Regex NonNumericCharacters();

        public static string GetValidValue(string string5)
        {
            string text = NonNumericCharacters().Replace(string5, string.Empty);
            if (text.Length == 1 && !char.IsNumber(text[0]))
            {
                text = "0" + text;
            }
            return text;
        }

        protected void OnPropertyChanged(string string5)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string5));
        }
    }
}
