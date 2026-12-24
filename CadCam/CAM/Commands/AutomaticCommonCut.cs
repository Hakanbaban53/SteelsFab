using SteelsCAM.CadCam.CAM.Canvases;
using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.Shared.Commands;

namespace SteelsCAM.CadCam.CAM.Commands
{
    internal class AutomaticCommonCut : BaseCommand
    {
        private List<CommonCutType>? commonCutTypes;

        [field: CompilerGenerated]
        public CommonEnums.CommonCutType SelectedCommonCutType
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public CAMShapeTool? ShapeToCommonCut
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public CAMShapeTool? CommonCutShape
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public List<CommonCutType> CommonCutTypes
        {
            get => commonCutTypes ?? throw new UnreachableException("CommonCutTypes has no value."); set => commonCutTypes = value;
        }

        public override void Execute()
        {
            if (CanExecute())
            {
                Method0();
            }
        }

        private void Method0()
        {
            CamCanvas? wPFCamCanvas = CurrentCanvas as CamCanvas;
            Dictionary<CAMShapeTool, List<CommonCutType>>? autoCommonCutShapes = CommonCutCommand.GetAutoCommonCutShapes(ShapeToCommonCut);
            if (autoCommonCutShapes == null || autoCommonCutShapes.Count == 0)
            {
                return;
            }
            CAMShapeTool cAMShapeTool = autoCommonCutShapes.Keys.OrderByDescending(camshapeTool_2 => camshapeTool_2.CAMShapeParam.CommonCutObjects.Sum(idrawObject_0 => PolylineHelper.GetLength(((PolyLineTool)idrawObject_0).PolyLineParam.Points))).First();
            Tuple<CAMShapeTool, List<CommonCutType>> tuple = Method_1(cAMShapeTool, autoCommonCutShapes[cAMShapeTool]);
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

        private static Tuple<CAMShapeTool, List<CommonCutType>> Method_1(CAMShapeTool camshapeTool_2, List<CommonCutType> list_1)
        {
            UnitPoint unitPoint_0 = camshapeTool_2.BoundingBoxCenter;
            CAMShapeTool cAMShapeTool = (CAMShapeTool)camshapeTool_2.Clone();
            int int_0 = 0;
            int num = 0;
            int num2 = 5;
            while (num2 < 360)
            {
                CAMShapeTool cAMShapeTool2 = CAMShapeTool.NewRotation(camshapeTool_2, num2, unitPoint_0, num);
                if (cAMShapeTool.CurrentLocation.Width.Round(3) > cAMShapeTool2.CurrentLocation.Width.Round(3))
                {
                    int_0 = num2;
                    cAMShapeTool = cAMShapeTool2;
                    cAMShapeTool.Rotation = 1;
                    cAMShapeTool.RotationAngle = 0.0;
                    cAMShapeTool.UpdateMeasurements();
                }
                num2 += 5;
                num++;
            }
            list_1.ForEach(commonCutType_0 =>
            {
                commonCutType_0.Rotate(unitPoint_0, int_0);
            });
            return new Tuple<CAMShapeTool, List<CommonCutType>>(cAMShapeTool, list_1);
        }

    }
}
