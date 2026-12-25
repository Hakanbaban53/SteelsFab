using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.IO;

namespace SteelsFab.CadCam.CAM.DrawingDialogs
{
    internal class SimulationMachineCodePreviewViewModel : INotifyPropertyChanged
    {
        private string? machineFilePath;

        [DisallowNull]
        public string? MachineFilePath
        {
            get => machineFilePath;
            set => Load(value, File.ReadAllLines(value));
        }

        internal void Load(string path, IReadOnlyList<string> lines)
        {
            List<MachineCode> codes = new(lines.Count);
            foreach (string line in lines)
            {
                codes.Add(new MachineCode { LineNumber = codes.Count + 1, MachineCodeLine = line });
            }

            machineFilePath = path;
            MachineCodes = codes;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(MachineFilePath)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(MachineCodes)));
        }

        public List<MachineCode> MachineCodes { get; private set; } = [];

        public event PropertyChangedEventHandler? PropertyChanged;
    }
}
