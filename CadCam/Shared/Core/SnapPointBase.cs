using SteelsFab.CadCam.Shared.Graphics.Geometry;
using System.Runtime.CompilerServices;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.Shared.Core
{
    internal class SnapPointBase : ISnapPoint
    {
        private readonly UnitPoint snapPoint;
        private readonly RectangleF boundingRect;

        [CompilerGenerated]
        private string string_0 = string.Empty;

        [CompilerGenerated]
        private CommonEnums.SnapPointType snapPointType_0;

        [CompilerGenerated]
        private bool bool_0;

        public IDrawObject? Owner { get; }

        public virtual UnitPoint SnapPoint => snapPoint;

        public virtual RectangleF BoundingRect => boundingRect;

        public virtual string Text
        {
            [CompilerGenerated]
            get => string_0; [CompilerGenerated]
            set => string_0 = value;
        }

        public virtual CommonEnums.SnapPointType Type
        {
            [CompilerGenerated]
            get => snapPointType_0; [CompilerGenerated]
            set => snapPointType_0 = value;
        }

        public virtual bool IsAcquired
        {
            [CompilerGenerated]
            get => bool_0; [CompilerGenerated]
            set => bool_0 = value;
        }

        public SnapPointBase(IDrawObject? owner, UnitPoint point)
        {
            Owner = owner;
            snapPoint = point;
            boundingRect = new RectangleF
            {
                X = point.X - 7.0,
                Y = point.Y - 7.0,
                Width = 14.0,
                Height = 14.0
            };
        }

        protected void SetText(string string1)
        {
            Text = CommonFunction.GetUIMessage(string1);
        }
    }
}
