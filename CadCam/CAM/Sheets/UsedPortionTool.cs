using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using ProtoBuf;

namespace SteelsCAM.CadCam.CAM.Sheets
{
    [Serializable]
    [ProtoContract]
    internal class UsedPortionTool : CAMShapeTool, IStaticObject
    {
        [ProtoMember(1, AsReference = true)]
        public List<IDrawObject> UsedIDrawObjs { get; set; }

        [ProtoMember(2)]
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
            UsedIDrawObjs.ForEach(idrawObject_0 =>
            {
                idrawObject_0.Move(offSet);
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
            UsedPortionTool usedPortionTool_0 = new()
            {
                UsedIDrawObjs = [.. UsedIDrawObjs.Select(idrawObject_0 => idrawObject_0.Clone())]
            };
            usedPortionTool_0.CAMShapeParam.ClosedShapeOuterLayer = (CloseShapeTool)CAMShapeParam.RequireClosedShapeOuterLayer().Clone();
            usedPortionTool_0.ShowNodePoint = ShowNodePoint;
            usedPortionTool_0.Data = Data;
            usedPortionTool_0.ShapeName = ShapeName;
            usedPortionTool_0.UniqueID = GenerateNewID("UsedPortion");
            usedPortionTool_0.OperationMode = OperationMode;
            usedPortionTool_0.GroupId = GroupId;
            usedPortionTool_0.Rotation = Rotation;
            usedPortionTool_0.RotationAngle = RotationAngle;
            usedPortionTool_0.DrawingFillColor = DrawingFillColor;
            usedPortionTool_0.DrawingOffset = DrawingOffset;
            usedPortionTool_0.Id = Id;
            return usedPortionTool_0;
        }

    }
}
