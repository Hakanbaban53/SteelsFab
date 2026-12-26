using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.Shared.Core;
using System.Collections.Generic;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace SteelsFab.CadCam.CAM.DrawingDialogs
{
    internal partial class UcBevelCuttingSequence : UserControl
    {
        public delegate void OnCuttingSequenceChanged(List<BevelCuttingType> sequence);

        private bool updating;
        private BevelCuttingSequence? cuttingSequence;

        public Configuration? Configuration { get; set; }
        public BevelCuttingSequence? CuttingSequence
        {
            get => cuttingSequence;
            set
            {
                cuttingSequence = value;
                LoadSequence();
            }
        }
        public bool SaveCuttingSequenceOnSelectionChanged { get; set; }

        public event OnCuttingSequenceChanged? OnChangeCuttingSequence;

        public UcBevelCuttingSequence()
        {
            InitializeComponent();
            UpdateControl();
        }

        public void UpdateControl()
        {
            DialogHelper.ApplyLocalizedResources(this, "ucbevelcuttingsequence");
            LoadSequence();
        }

        public void SaveBevelCuttingSequesnce()
        {
            List<BevelCuttingType>? sequence = GetBevelCuttingSequence();
            if (Configuration == null || sequence == null)
            {
                return;
            }

            Configuration.BevelSetting.BevelCuttingSequence = sequence;
            Configuration.Save(Configuration);
            Configuration.ReadAndUpdateLastJobConfig();
            OnChangeCuttingSequence?.Invoke(sequence);
        }

        public List<BevelCuttingType>? GetBevelCuttingSequence()
        {
            return cmbBevelSequence1.SelectedItem is KeyValuePair<BevelCuttingType, string> first &&
            cmbBevelSequence2.SelectedItem is KeyValuePair<BevelCuttingType, string> second &&
            cmbBevelSequence3.SelectedItem is KeyValuePair<BevelCuttingType, string> third
                ? [first.Key, second.Key, third.Key] : null;
        }

        private void LoadSequence()
        {
            if (Configuration == null)
            {
                return;
            }

            List<BevelCuttingType> sequence = Configuration.BevelSetting.BevelCuttingSequence ?? BevelSetting.DefaultSetting().BevelCuttingSequence;
            updating = true;
            try
            {
                cmbBevelSequence1.Items.Clear();
                foreach (BevelCuttingType item in sequence)
                {
                    _ = cmbBevelSequence1.Items.Add(new KeyValuePair<BevelCuttingType, string>(item, GetResourceText(item.ToString())));
                }

                BevelCuttingType first = CuttingSequence?.First.Key ?? sequence[0];
                BevelCuttingType second = CuttingSequence?.Second.Key ?? sequence[1];
                cmbBevelSequence1.SelectedItem = new KeyValuePair<BevelCuttingType, string>(first, GetResourceText(first.ToString()));
                PopulateRemainingCuts(cmbBevelSequence1, cmbBevelSequence2);
                cmbBevelSequence2.SelectedItem = new KeyValuePair<BevelCuttingType, string>(second, GetResourceText(second.ToString()));
                PopulateRemainingCuts(cmbBevelSequence2, cmbBevelSequence3);
                cmbBevelSequence3.SelectedIndex = 0;
            }
            finally
            {
                updating = false;
            }
        }

        private string GetResourceText(string resourceKey)
        {
            return Resources[resourceKey]?.ToString() ?? resourceKey;
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            UpdateControl();
        }

        private static void PopulateRemainingCuts(ComboBox source, ComboBox target)
        {
            target.Items.Clear();
            foreach (object? item in source.Items)
            {
                if (!Equals(item, source.SelectedItem))
                {
                    _ = target.Items.Add(item);
                }
            }
            target.SelectedIndex = 0;
        }

        private void OnBevelSequence1SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (updating || cmbBevelSequence1.SelectedItem == null)
            {
                return;
            }

            updating = true;
            PopulateRemainingCuts(cmbBevelSequence1, cmbBevelSequence2);
            PopulateRemainingCuts(cmbBevelSequence2, cmbBevelSequence3);
            updating = false;
            UpdateCuttingSequence();
            e.Handled = true;
        }

        private void OnBevelSequence2SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (updating || cmbBevelSequence2.SelectedItem == null)
            {
                return;
            }

            updating = true;
            PopulateRemainingCuts(cmbBevelSequence2, cmbBevelSequence3);
            updating = false;
            UpdateCuttingSequence();
            e.Handled = true;
        }

        private void OnBevelSequence3SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!updating)
            {
                UpdateCuttingSequence();
            }

            e.Handled = true;
        }

        private void UpdateCuttingSequence()
        {
            if (cmbBevelSequence1.SelectedItem is not KeyValuePair<BevelCuttingType, string> first ||
                cmbBevelSequence2.SelectedItem is not KeyValuePair<BevelCuttingType, string> second ||
                cmbBevelSequence3.SelectedItem is not KeyValuePair<BevelCuttingType, string> third)
            {
                return;
            }

            if (cuttingSequence == null)
            {
                cuttingSequence = new BevelCuttingSequence(first, second, third);
            }
            else
            {
                cuttingSequence.First = first;
                cuttingSequence.Second = second;
                cuttingSequence.Third = third;
            }
            if (SaveCuttingSequenceOnSelectionChanged)
            {
                SaveBevelCuttingSequesnce();
            }
        }
    }
}
