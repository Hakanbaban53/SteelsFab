using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using System.Collections.Generic;
using System.Linq;

namespace SteelsFab.CadCam.CAM.Sheets
{
    internal class UsedPortionTool : CAMShapeTool, IStaticObject
    {
        public List<IDrawObject> UsedIDrawObjs { get; set; }

        public new bool IsSelected { get; set; }

        public UsedPortionTool()
        {
            DrawingFillColor = Avalonia.Media.Colors.LightGray.ToString("X", null);
            ShapeParam = new CAMShapeParameter();
            UniqueID = GenerateNewID("UsedPortion");
            UsedIDrawObjs = [];
            IsSelected = false;
        }

        public override void Move(UnitPoint offSet)
        {
            UsedIDrawObjs.ForEach(drawObject =>
            {
                drawObject.Move(offSet);
            });
            base.Move(offSet);
        }

        public override void RotateShape(double degree, UnitPoint referencePoint)
        {
            base.RotateShape(degree, referencePoint);
        }

        public new void UpdateShapeLocation()
        {
            Update();
        }

        public new void UpdateMeasurements()
        {
            Update();
        }

        public new void UpdateMeasurementsAndLocation()
        {
            Update();
        }

        private void Update()
        {
            base.UpdateMeasurementsAndLocation();
            CAMShapeParam.RequireClosedShapeOuterLayer().InvalidateContourRegion();
        }

        protected override IDrawObject CloneMembers()
        {
            UsedPortionTool usedPortion = new()
            {
                UsedIDrawObjs = [.. UsedIDrawObjs.Select(drawObject => drawObject.Clone())]
            };
            usedPortion.CAMShapeParam.ClosedShapeOuterLayer = (CloseShapeTool)CAMShapeParam.RequireClosedShapeOuterLayer().Clone();
            usedPortion.ShowNodePoint = ShowNodePoint;
            usedPortion.Data = Data;
            usedPortion.ShapeName = ShapeName;
            usedPortion.UniqueID = GenerateNewID("UsedPortion");
            usedPortion.OperationMode = OperationMode;
            usedPortion.GroupId = GroupId;
            usedPortion.Rotation = Rotation;
            usedPortion.RotationAngle = RotationAngle;
            usedPortion.DrawingFillColor = DrawingFillColor;
            usedPortion.DrawingOffset = DrawingOffset;
            usedPortion.Id = Id;
            return usedPortion;
        }

    }
}
