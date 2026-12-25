using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.Shared.Core
{
    internal class SnapPointBase : ISnapPoint
    {
        private readonly UnitPoint snapPoint;
        private readonly RectangleF boundingRect;

        private string text = string.Empty;

        private CommonEnums.SnapPointType type;

        private bool isSelected;

        public IDrawObject? Owner { get; }

        public virtual UnitPoint SnapPoint => snapPoint;

        public virtual RectangleF BoundingRect => boundingRect;

        public virtual string Text
        {
            get => text;
            set => text = value;
        }

        public virtual CommonEnums.SnapPointType Type
        {
            get => type;
            set => type = value;
        }

        public virtual bool IsAcquired
        {
            get => isSelected;
            set => isSelected = value;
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

        protected void SetText(string messageKey)
        {
            Text = CommonFunction.GetUIMessage(messageKey);
        }
    }
}
