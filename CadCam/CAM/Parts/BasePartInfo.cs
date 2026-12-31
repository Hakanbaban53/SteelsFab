using SteelsFab.CadCam.Shared.Core;
using System.Globalization;
using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace SteelsFab.CadCam.CAM.Parts
{
    internal abstract class BasePartInfo : IComparer<IPartInfo>, INotifyPropertyChanged, IPartInfo
    {
        private bool _isExcluded;

        private bool _isVisible = true;

        private int _totalParts;

        private int _nestedParts;

        private string? _title;

        private string? _drawingFillColor;

        private string? _data;

        private string? _backgroundString;

        private IDrawObject? _part;

        private Dictionary<IPartInfo, int>? _parentParts;

        private HashSet<IPartInfo>? _dependentParts;

        public virtual List<IDrawObject>? PreviewParts => null;

        public virtual bool Exclude
        {
            get => _isExcluded;
            set
            {
                _isExcluded = value;
                RaisePropertyChanged(nameof(Exclude));
            }
        }

        public virtual bool IsVisible
        {
            get => _isVisible; set => _isVisible = value;
        }

        public virtual int TotalParts
        {
            get => _totalParts;
            set
            {
                _totalParts = value;
                RaisePropertyChanged(nameof(TotalParts));
                RaisePropertyChanged(nameof(RemainingParts));
            }
        }

        public virtual int NestedParts
        {
            get => _nestedParts;
            set
            {
                _nestedParts = value;
                RaisePropertyChanged(nameof(NestedParts));
                RaisePropertyChanged(nameof(RemainingParts));
            }
        }

        public virtual string? Title
        {
            get => _title;
            set
            {
                _title = value;
                RaisePropertyChanged(nameof(Title));
            }
        }

        public virtual string? DrawingFillColor
        {
            get => _drawingFillColor;
            set
            {
                _drawingFillColor = value;
                RaisePropertyChanged(nameof(DrawingFillColor));
            }
        }

        public virtual string? Data
        {
            get => _data;
            set
            {
                _data = value;
                RaisePropertyChanged(nameof(Data));
            }
        }

        public virtual string? BackgroundString
        {
            get => _backgroundString; set => _backgroundString = value;
        }

        public virtual IDrawObject? Part
        {
            get => _part;
            set
            {
                _part = value;
                RaisePropertyChanged(nameof(Part));
            }
        }

        public virtual Dictionary<IPartInfo, int>? ParentParts
        {
            get => _parentParts;
            set
            {
                _parentParts = value;
                RaisePropertyChanged(nameof(ParentParts));
            }
        }

        public virtual HashSet<IPartInfo>? DependentParts
        {
            get => _dependentParts;
            set
            {
                _dependentParts = value;
                RaisePropertyChanged(nameof(DependentParts));
            }
        }

        public virtual int RemainingParts => TotalParts - NestedParts;

        [field: NonSerialized]
        public event PropertyChangedEventHandler? PropertyChanged;

        public void RaisePropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public virtual void UpdateNestedPartQuantity(int quantity, int sheetRepeatCount)
        {
            NestedParts += quantity * sheetRepeatCount;
        }

        public virtual void Inflect(int inflectQuantity)
        {
            NestedParts += inflectQuantity;
        }

        public virtual void UpdateTotalPartsQuantity()
        {
        }

        public int Compare(IPartInfo? x, IPartInfo? y)
        {
            if (x is null)
            {
                return y is null ? 0 : -1;
            }

            if (y is null)
            {
                return 1;
            }

            ArgumentNullException.ThrowIfNull(x);
            ArgumentNullException.ThrowIfNull(y);
            return CultureInfo.CurrentCulture.CompareInfo.Compare(x.Data, y.Data);
        }

        public virtual object Clone()
        {
            BasePartInfo partInfo = this switch
            {
                SinglePartInfo => new SinglePartInfo(),
                GroupedPartInfo => new GroupedPartInfo(),
                ConnectedPartInfo => new ConnectedPartInfo(),
                CommonCutPartInfo => new CommonCutPartInfo(),
                _ => throw new InvalidOperationException($"Unknown part info type: {GetType()}.")
            };
            partInfo.BackgroundString = BackgroundString;
            partInfo.Data = Data;
            partInfo.DependentParts = DependentParts;
            partInfo.DrawingFillColor = DrawingFillColor;
            partInfo.NestedParts = NestedParts;
            partInfo.ParentParts = ParentParts;
            if (Part != null)
            {
                partInfo.Part = Part.Clone();
            }
            partInfo.Title = Title;
            partInfo.TotalParts = TotalParts;
            return partInfo;
        }
    }
}
