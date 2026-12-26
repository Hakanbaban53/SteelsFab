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

        private string drillingPoint;

        private string pierceDrillingPoint;

        private string circlePoint;

        private string centerCross;

        public string MarkDrillingPoint
        {
            get => drillingPoint;
            [MemberNotNull(nameof(drillingPoint))]
            set
            {
                drillingPoint = $"{GetValidValue(value)} {configuration.MeasurementUnit}";
                OnPropertyChanged(nameof(MarkDrillingPoint));
            }
        }

        public string PierceDrillingPoint
        {
            get => pierceDrillingPoint;
            [MemberNotNull(nameof(pierceDrillingPoint))]
            set
            {
                pierceDrillingPoint = $"{GetValidValue(value)} {configuration.MeasurementUnit}";
                OnPropertyChanged(nameof(PierceDrillingPoint));
            }
        }

        public string MarkCirclePoint
        {
            get => circlePoint;
            [MemberNotNull(nameof(circlePoint))]
            set
            {
                circlePoint = $"{GetValidValue(value)} {configuration.MeasurementUnit}";
                OnPropertyChanged(nameof(MarkCirclePoint));
            }
        }

        public string MarkCenterCross
        {
            get => centerCross;
            [MemberNotNull(nameof(centerCross))]
            set
            {
                centerCross = $"{GetValidValue(value)} {configuration.MeasurementUnit}";
                OnPropertyChanged(nameof(MarkCenterCross));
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

        public static string GetValidValue(string input)
        {
            string text = NonNumericCharacters().Replace(input, string.Empty);
            if (text.Length == 1 && !char.IsNumber(text[0]))
            {
                text = "0" + text;
            }
            return text;
        }

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
