using SteelsFab.CadCam.Shared.Core;
using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;
using System.Threading;

namespace SteelsFab.CadCam.Shared.DrawingDialogs
{
    internal partial class MarkingOptionValueModel : INotifyPropertyChanged
    {
        private readonly Configuration configuration_0 = Configuration.GetConfiguration();

        private string string_1;

        private string string_2;

        private string string_3;

        private string string_4;

        private PropertyChangedEventHandler? propertyChangedEventHandler_0;

        public string MarkDrillingPoint
        {
            get => string_1;
            [MemberNotNull(nameof(string_1))]
            set
            {
                string_1 = $"{GetValidValue(value)} {configuration_0.MeasurementUnit}";
                OnPropertyChanged("MarkDrillingPoint");
            }
        }

        public string PierceDrillingPoint
        {
            get => string_2;
            [MemberNotNull(nameof(string_2))]
            set
            {
                string_2 = $"{GetValidValue(value)} {configuration_0.MeasurementUnit}";
                OnPropertyChanged("PierceDrillingPoint");
            }
        }

        public string MarkCirclePoint
        {
            get => string_3;
            [MemberNotNull(nameof(string_3))]
            set
            {
                string_3 = $"{GetValidValue(value)} {configuration_0.MeasurementUnit}";
                OnPropertyChanged("MarkCirclePoint");
            }
        }

        public string MarkCenterCross
        {
            get => string_4;
            [MemberNotNull(nameof(string_4))]
            set
            {
                string_4 = $"{GetValidValue(value)} {configuration_0.MeasurementUnit}";
                OnPropertyChanged("MarkCenterCross");
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged
        {
            add
            {
                PropertyChangedEventHandler? propertyChangedEventHandler = propertyChangedEventHandler_0;
                PropertyChangedEventHandler? propertyChangedEventHandler2;
                do
                {
                    propertyChangedEventHandler2 = propertyChangedEventHandler;
                    PropertyChangedEventHandler? value2 = (PropertyChangedEventHandler?)Delegate.Combine(propertyChangedEventHandler2, value);
                    propertyChangedEventHandler = Interlocked.CompareExchange(ref propertyChangedEventHandler_0, value2, propertyChangedEventHandler2);
                }
                while ((object?)propertyChangedEventHandler != propertyChangedEventHandler2);
            }
            remove
            {
                PropertyChangedEventHandler? propertyChangedEventHandler = propertyChangedEventHandler_0;
                PropertyChangedEventHandler? propertyChangedEventHandler2;
                do
                {
                    propertyChangedEventHandler2 = propertyChangedEventHandler;
                    PropertyChangedEventHandler? value2 = (PropertyChangedEventHandler?)Delegate.Remove(propertyChangedEventHandler2, value);
                    propertyChangedEventHandler = Interlocked.CompareExchange(ref propertyChangedEventHandler_0, value2, propertyChangedEventHandler2);
                }
                while ((object?)propertyChangedEventHandler != propertyChangedEventHandler2);
            }
        }

        public MarkingOptionValueModel(MarkingOptionSettingValue markigOptionSettingValue0)
        {
            ArgumentNullException.ThrowIfNull(markigOptionSettingValue0);
            MarkDrillingPoint = $"{GetValidValue(markigOptionSettingValue0.MarkDrillingPoint.ToString(System.Globalization.CultureInfo.CurrentCulture))} {configuration_0.MeasurementUnit}";
            PierceDrillingPoint = $"{GetValidValue(markigOptionSettingValue0.PierceDrillingPoint.ToString(System.Globalization.CultureInfo.CurrentCulture))} {configuration_0.MeasurementUnit}";
            MarkCirclePoint = $"{GetValidValue(markigOptionSettingValue0.MarkCirclePoint.ToString(System.Globalization.CultureInfo.CurrentCulture))} {configuration_0.MeasurementUnit}";
            MarkCenterCross = $"{GetValidValue(markigOptionSettingValue0.MarkCenterCross.ToString(System.Globalization.CultureInfo.CurrentCulture))} {configuration_0.MeasurementUnit}";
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
            propertyChangedEventHandler_0?.Invoke(this, new PropertyChangedEventArgs(string5));
        }
    }
}
