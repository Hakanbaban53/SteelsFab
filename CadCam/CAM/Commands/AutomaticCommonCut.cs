using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class AutomaticCommonCut : BaseCommand
    {
        private List<CommonCutType>? commonCutTypes;

        public CommonEnums.CommonCutType SelectedCommonCutType { get; set; }

        public CAMShapeTool? ShapeToCommonCut { get; set; }

        public CAMShapeTool? CommonCutShape { get; set; }

        public List<CommonCutType> CommonCutTypes
        {
            get => commonCutTypes ?? throw new UnreachableException("CommonCutTypes has no value."); set => commonCutTypes = value;
        }

        public override void Execute()
        {
            if (CanExecute())
            {
                ApplyAutomaticCommonCut();
            }
        }

        private void ApplyAutomaticCommonCut()
        {
            CamCanvas? wPFCamCanvas = CurrentCanvas as CamCanvas;
            Dictionary<CAMShapeTool, List<CommonCutType>>? autoCommonCutShapes = CommonCutCommand.GetAutoCommonCutShapes(ShapeToCommonCut);
            if (autoCommonCutShapes == null || autoCommonCutShapes.Count == 0)
            {
                return;
            }
            CAMShapeTool cAMShapeTool = autoCommonCutShapes.Keys.OrderByDescending(camShape => camShape.CAMShapeParam.CommonCutObjects.Sum(drawObject => PolylineHelper.GetLength(((PolyLineTool)drawObject).PolyLineParam.Points))).First();
            Tuple<CAMShapeTool, List<CommonCutType>> tuple = FindBestRotation(cAMShapeTool, autoCommonCutShapes[cAMShapeTool]);
            CAMShapeTool item = tuple.Item1;
            item.UniqueID = IDrawObject.GenerateNewID("UID");
            string fileName = (string)(item.Data = ApplicationExtensions.GetUniqueGroupPartFileName());
            _ = new CCAImportExport().Save([item], fileName);
            UnitPoint offSet = new((wPFCamCanvas ?? throw new UnreachableException("wPFCamCanvas has no value.")).ConfigurationSettings.SheetLeftMargin - item.BoundingBox.X, wPFCamCanvas.ConfigurationSettings.SheetTopMargin - item.BoundingBox.Y);
            item.Move(offSet);
            item.UpdateMeasurementsAndLocation();
            CommonCutShape = item;
            CommonCutTypes = tuple.Item2;
        }

        private static Tuple<CAMShapeTool, List<CommonCutType>> FindBestRotation(CAMShapeTool camShape, List<CommonCutType> commonCutTypes)
        {
            UnitPoint unitPoint = camShape.BoundingBoxCenter;
            CAMShapeTool cAMShapeTool = (CAMShapeTool)camShape.Clone();
            int angle = 0;
            int num = 0;
            int degree = 5;
            while (degree < 360)
            {
                CAMShapeTool cAMShapeTool2 = CAMShapeTool.NewRotation(camShape, degree, unitPoint, num);
                if (cAMShapeTool.CurrentLocation.Width.Round(3) > cAMShapeTool2.CurrentLocation.Width.Round(3))
                {
                    angle = degree;
                    cAMShapeTool = cAMShapeTool2;
                    cAMShapeTool.Rotation = 1;
                    cAMShapeTool.RotationAngle = 0.0;
                    cAMShapeTool.UpdateMeasurements();
                }
                degree += 5;
                num++;
            }
            commonCutTypes.ForEach(commonCutType =>
            {
                commonCutType.Rotate(unitPoint, angle);
            });
            return new Tuple<CAMShapeTool, List<CommonCutType>>(cAMShapeTool, commonCutTypes);
        }

    }
}
