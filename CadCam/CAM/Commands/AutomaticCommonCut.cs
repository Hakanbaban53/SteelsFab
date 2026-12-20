using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.Canvases;

namespace SteelsCAM.CadCam.Command
{
    public class AutomaticCommonCut : BaseCommand
    {
        [CompilerGenerated]
        private CommonEnums.CommonCutType commonCutType_0;

        [CompilerGenerated]
        private CAMShapeTool camshapeTool_0;

        [CompilerGenerated]
        private CAMShapeTool camshapeTool_1;

        [CompilerGenerated]
        private List<CommonCutType> list_0;

        public CommonEnums.CommonCutType SelectedCommonCutType
        {
            [CompilerGenerated]
            get
            {
                return commonCutType_0;
            }
            [CompilerGenerated]
            set
            {
                commonCutType_0 = value;
            }
        }

        public CAMShapeTool ShapeToCommonCut
        {
            [CompilerGenerated]
            get
            {
                return camshapeTool_0;
            }
            [CompilerGenerated]
            set
            {
                camshapeTool_0 = value;
            }
        }

        public CAMShapeTool CommonCutShape
        {
            [CompilerGenerated]
            get
            {
                return camshapeTool_1;
            }
            [CompilerGenerated]
            set
            {
                camshapeTool_1 = value;
            }
        }

        public List<CommonCutType> CommonCutTypes
        {
            [CompilerGenerated]
            get
            {
                return list_0;
            }
            [CompilerGenerated]
            set
            {
                list_0 = value;
            }
        }

        public override void Execute()
        {
            if (CanExecute())
            {
                method_0();
            }
        }

        private void method_0()
        {
            CamCanvas wPFCamCanvas = CurrentCanvas as CamCanvas;
            Dictionary<CAMShapeTool, List<CommonCutType>> autoCommonCutShapes = CommonCutCommand.GetAutoCommonCutShapes(ShapeToCommonCut);
            if (autoCommonCutShapes == null || autoCommonCutShapes.Count == 0)
            {
                return;
            }
            CAMShapeTool cAMShapeTool = autoCommonCutShapes.Keys.OrderByDescending((CAMShapeTool camshapeTool_2) => camshapeTool_2.CAMShapeParam.CommonCutObjects.Sum((IDrawObject idrawObject_0) => PolylineHelper.GetLength((idrawObject_0 as PolyLineTool).PolyLineParam.Points))).First();
            Tuple<CAMShapeTool, List<CommonCutType>> tuple = method_1(cAMShapeTool, autoCommonCutShapes[cAMShapeTool]);
            CAMShapeTool item = tuple.Item1;
            item.UniqueID = IDrawObject.GenerateNewID("UID");
            string fileName = (string)(item.Data = ApplicationExtensions.GetUniqueGroupPartFileName());
            new CCAImportExport().Save(new List<IDrawObject> { item }, fileName);
            UnitPoint offSet = new(wPFCamCanvas.ConfigurationSettings.SheetLeftMargin - item.BoundingBox.X, wPFCamCanvas.ConfigurationSettings.SheetTopMargin - item.BoundingBox.Y);
            item.Move(offSet);
            item.UpdateMeasurementsAndLocation();
            CommonCutShape = item;
            CommonCutTypes = tuple.Item2;
        }

        private Tuple<CAMShapeTool, List<CommonCutType>> method_1(CAMShapeTool camshapeTool_2, List<CommonCutType> list_1)
        {
            UnitPoint unitPoint_0 = camshapeTool_2.BoundingBoxCenter;
            CAMShapeTool cAMShapeTool = camshapeTool_2.Clone() as CAMShapeTool;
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
            list_1.ForEach((CommonCutType commonCutType_0) =>
            {
                commonCutType_0.Rotate(unitPoint_0, int_0);
            });
            return new Tuple<CAMShapeTool, List<CommonCutType>>(cAMShapeTool, list_1);
        }

    }
}
