using System;
using ProtoBuf;

namespace SteelsCAM.DrawingGeometry
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    public struct SizeF : IEquatable<SizeF>
    {
        [NonSerialized]
        public static readonly SizeF Empty;

        [ProtoMember(1)]
        private double width;

        [ProtoMember(2)]
        private double height;

        [NonSerialized]
        private static readonly object IsEmptyLocker;

        [NonSerialized]
        private bool? localisEmpty;

        [NonSerialized]
        private static readonly object IsNaNLocker;

        [NonSerialized]
        private bool? localisNaN;

        [NonSerialized]
        private static readonly object IsNullLocker;

        [NonSerialized]
        private bool? localisNull;

        public double Width
        {
            readonly get => width;
            set
            {
                width = value;
                method_0();
            }
        }

        public double Height
        {
            readonly get => height;
            set
            {
                height = value;
                method_0();
            }
        }

        public bool IsEmpty
        {
            get
            {
                if (localisEmpty.HasValue)
                {
                    return localisEmpty.Value;
                }
                lock (IsEmptyLocker)
                {
                    localisEmpty = width == 0.0 && height == 0.0;
                    return localisEmpty.Value;
                }
            }
        }

        public bool IsZero => IsEmpty;

        public bool IsNaN
        {
            get
            {
                if (localisNaN.HasValue)
                {
                    return localisNaN.Value;
                }
                lock (IsNaNLocker)
                {
                    localisNaN = double.IsNaN(width) && double.IsNaN(height);
                    return localisNaN.Value;
                }
            }
        }

        public bool IsNull
        {
            get
            {
                if (localisNull.HasValue)
                {
                    return localisNull.Value;
                }
                lock (IsNullLocker)
                {
                    localisNull = double.IsPositiveInfinity(width) && double.IsPositiveInfinity(height);
                    return localisNull.Value;
                }
            }
        }

        [ProtoAfterDeserialization]
        private void method_0()
        {
            localisEmpty = null;
            localisNaN = null;
            localisNull = null;
        }

        internal void method_4()
        {
            localisEmpty = true;
        }

        static SizeF()
        {
            IsEmptyLocker = new object();
            IsNaNLocker = new object();
            IsNullLocker = new object();
            Empty = new SizeF(0.0, 0.0);
            Empty.method_4();
        }

        public SizeF(PointF pointF0)
        {
            width = pointF0.X;
            height = pointF0.Y;
            localisEmpty = null;
            localisNaN = null;
            localisNull = null;
        }

        public SizeF(System.Drawing.SizeF sizeF0)
        {
            width = sizeF0.Width;
            height = sizeF0.Height;
            localisEmpty = null;
            localisNaN = null;
            localisNull = null;
        }

        public SizeF(double double0, double double1)
        {
            width = double0;
            height = double1;
            localisEmpty = null;
            localisNaN = null;
            localisNull = null;
        }

        public static bool operator ==(SizeF sizeF_0, SizeF sizeF_1)
        {
            return sizeF_0.Equals(sizeF_1);
        }

        public static bool operator !=(SizeF sizeF_0, SizeF sizeF_1)
        {
            return !sizeF_0.Equals(sizeF_1);
        }

        public override readonly string ToString()
        {
            return $"{{Width={width}, Height={height}}}";
        }

        public override readonly int GetHashCode()
        {
            return width.GetHashCode() + height.GetHashCode();
        }

        public override bool Equals(object obj)
        {
            return obj is SizeF ? Equals((SizeF)obj) : base.Equals(obj);
        }

        public readonly bool Equals(SizeF sizeF_0)
        {
            return width == sizeF_0.width && height == sizeF_0.height;
        }

        public bool Equals(SizeF other)
        {
            throw new NotImplementedException();
        }
    }
}
