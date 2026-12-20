using System;
using System.Collections.Generic;
using System.ComponentModel;
using ProtoBuf;

namespace SteelsCAM.CadCam.CAM.Parts
{
    [Serializable]
    [ProtoContract]
    public abstract class BasePartInfo : IComparer<IPartInfo>, INotifyPropertyChanged, IPartInfo
    {
        [ProtoMember(1)]
        private bool _isExcluded;

        [ProtoMember(2)]
        private bool _isVisible = true;

        [ProtoMember(3)]
        private int _totalParts;

        [ProtoMember(4)]
        private int _nestedParts;

        [ProtoMember(5)]
        private string _title;

        [ProtoMember(6)]
        private string _drawingFillColor;

        [ProtoMember(7)]
        private string _data;

        [ProtoMember(8)]
        private string _backgroundString;

        [ProtoMember(9, AsReference = true)]
        private IDrawObject _part;

        [ProtoMember(10)]
        private Dictionary<IPartInfo, int> _parentParts;

        [ProtoMember(11, AsReference = true)]
        private HashSet<IPartInfo> _dependentParts;

        public virtual List<IDrawObject> PreviewParts => null;

        public virtual bool Exclude
        {
            get
            {
                return _isExcluded;
            }
            set
            {
                _isExcluded = value;
                RaisePropertyChanged("Exclude");
            }
        }

        public virtual bool IsVisible
        {
            get
            {
                return _isVisible;
            }
            set
            {
                _isVisible = value;
            }
        }

        public virtual int TotalParts
        {
            get
            {
                return _totalParts;
            }
            set
            {
                _totalParts = value;
                RaisePropertyChanged("TotalParts");
                RaisePropertyChanged("RemainingParts");
            }
        }

        public virtual int NestedParts
        {
            get
            {
                return _nestedParts;
            }
            set
            {
                _nestedParts = value;
                RaisePropertyChanged("NestedParts");
                RaisePropertyChanged("RemainingParts");
            }
        }

        public virtual string Title
        {
            get
            {
                return _title;
            }
            set
            {
                _title = value;
                RaisePropertyChanged("Title");
            }
        }

        public virtual string DrawingFillColor
        {
            get
            {
                return _drawingFillColor;
            }
            set
            {
                _drawingFillColor = value;
                RaisePropertyChanged("DrawingFillColor");
            }
        }

        public virtual string Data
        {
            get
            {
                return _data;
            }
            set
            {
                _data = value;
                RaisePropertyChanged("Data");
            }
        }

        public virtual string BackgroundString
        {
            get
            {
                return _backgroundString;
            }
            set
            {
                _backgroundString = value;
            }
        }

        public virtual IDrawObject Part
        {
            get
            {
                return _part;
            }
            set
            {
                _part = value;
                RaisePropertyChanged("Part");
            }
        }

        public virtual Dictionary<IPartInfo, int> ParentParts
        {
            get
            {
                return _parentParts;
            }
            set
            {
                _parentParts = value;
                RaisePropertyChanged("ParentParts");
            }
        }

        public virtual HashSet<IPartInfo> DependentParts
        {
            get
            {
                return _dependentParts;
            }
            set
            {
                _dependentParts = value;
                RaisePropertyChanged("DependentParts");
            }
        }

        public virtual int RemainingParts => TotalParts - NestedParts;

        [field: NonSerialized]
        public event PropertyChangedEventHandler PropertyChanged;

        public void RaisePropertyChanged(string string_0)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(string_0));
            }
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

        public int Compare(IPartInfo x, IPartInfo y)
        {
            return x.Data.CompareTo(y.Data);
        }

        public virtual object Clone()
        {
            BasePartInfo partInfo = (BasePartInfo)Activator.CreateInstance(GetType());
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
