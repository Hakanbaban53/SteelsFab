using System;
using System.ComponentModel;
using System.Text.RegularExpressions;
using System.Threading;

namespace SteelsCAM.CadCam.DrawingDialogs
{
    public class MarkingOptionValueModel : INotifyPropertyChanged
    {
        private readonly Configuration configuration_0 = Configuration.GetConfiguration();

        private string string_1;

        private string string_2;

        private string string_3;

        private string string_4;

        private PropertyChangedEventHandler propertyChangedEventHandler_0;

        public string MarkDrillingPoint
        {
            get
            {
                return string_1;
            }
            set
            {
                string_1 = $"{GetValidValue(value)} {configuration_0.MeasurementUnit}";
                OnPropertyChanged("MarkDrillingPoint");
            }
        }

        public string PierceDrillingPoint
        {
            get
            {
                return string_2;
            }
            set
            {
                string_2 = $"{GetValidValue(value)} {configuration_0.MeasurementUnit}";
                OnPropertyChanged("PierceDrillingPoint");
            }
        }

        public string MarkCirclePoint
        {
            get
            {
                return string_3;
            }
            set
            {
                string_3 = $"{GetValidValue(value)} {configuration_0.MeasurementUnit}";
                OnPropertyChanged("MarkCirclePoint");
            }
        }

        public string MarkCenterCross
        {
            get
            {
                return string_4;
            }
            set
            {
                string_4 = $"{GetValidValue(value)} {configuration_0.MeasurementUnit}";
                OnPropertyChanged("MarkCenterCross");
            }
        }

        public event PropertyChangedEventHandler PropertyChanged
        {
            add
            {
                PropertyChangedEventHandler propertyChangedEventHandler = propertyChangedEventHandler_0;
                PropertyChangedEventHandler propertyChangedEventHandler2;
                do
                {
                    propertyChangedEventHandler2 = propertyChangedEventHandler;
                    PropertyChangedEventHandler value2 = (PropertyChangedEventHandler)Delegate.Combine(propertyChangedEventHandler2, value);
                    propertyChangedEventHandler = Interlocked.CompareExchange(ref propertyChangedEventHandler_0, value2, propertyChangedEventHandler2);
                }
                while ((object)propertyChangedEventHandler != propertyChangedEventHandler2);
            }
            remove
            {
                PropertyChangedEventHandler propertyChangedEventHandler = propertyChangedEventHandler_0;
                PropertyChangedEventHandler propertyChangedEventHandler2;
                do
                {
                    propertyChangedEventHandler2 = propertyChangedEventHandler;
                    PropertyChangedEventHandler value2 = (PropertyChangedEventHandler)Delegate.Remove(propertyChangedEventHandler2, value);
                    propertyChangedEventHandler = Interlocked.CompareExchange(ref propertyChangedEventHandler_0, value2, propertyChangedEventHandler2);
                }
                while ((object)propertyChangedEventHandler != propertyChangedEventHandler2);
            }
        }

        public MarkingOptionValueModel(MarkigOptionSettingValue markigOptionSettingValue_0)
        {
            MarkDrillingPoint = $"{GetValidValue(markigOptionSettingValue_0.MarkDrillingPoint.ToString())} {configuration_0.MeasurementUnit.ToString()}";
            PierceDrillingPoint = $"{GetValidValue(markigOptionSettingValue_0.PierceDrillingPoint.ToString())} {configuration_0.MeasurementUnit.ToString()}";
            MarkCirclePoint = $"{GetValidValue(markigOptionSettingValue_0.MarkCirclePoint.ToString())} {configuration_0.MeasurementUnit.ToString()}";
            MarkCenterCross = $"{GetValidValue(markigOptionSettingValue_0.MarkCenterCross.ToString())} {configuration_0.MeasurementUnit.ToString()}";
        }

        public MarkigOptionSettingValue GetConfigurableValue()
        {
            MarkigOptionSettingValue markigOptionSettingValue = new();
            markigOptionSettingValue.MarkDrillingPoint = Convert.ToDouble(Regex.Replace(MarkDrillingPoint, "[^0-9.]", string.Empty));
            markigOptionSettingValue.PierceDrillingPoint = Convert.ToDouble(Regex.Replace(PierceDrillingPoint, "[^0-9.]", string.Empty));
            markigOptionSettingValue.MarkCirclePoint = Convert.ToDouble(Regex.Replace(MarkCirclePoint, "[^0-9.]", string.Empty));
            markigOptionSettingValue.MarkCenterCross = Convert.ToDouble(Regex.Replace(MarkCenterCross, "[^0-9.]", string.Empty));
            return markigOptionSettingValue;
        }

        public string GetValidValue(string string_5)
        {
            string text = Regex.Replace(string_5, "[^0-9.]", string.Empty);
            if (text.Length == 1 && !char.IsNumber(text[0]))
            {
                text = "0" + text;
            }
            return text;
        }

        protected void OnPropertyChanged(string string_5)
        {
            if (propertyChangedEventHandler_0 != null)
            {
                propertyChangedEventHandler_0(this, new PropertyChangedEventArgs(string_5));
            }
        }
    }
}
