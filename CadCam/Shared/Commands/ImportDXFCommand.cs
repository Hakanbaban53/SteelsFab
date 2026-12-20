using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.Canvases;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam.Command
{
    public class ImportDXFCommand : BaseCommand
    {
        private List<IDrawObject> pendingGeometry;
        private string drawingSize;

        [CompilerGenerated]
        private List<string> list_0;

        [CompilerGenerated]
        private RectangleF rectangleF_0;

        public List<string> ImportFiles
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

        public RectangleF BoundingRectangle
        {
            [CompilerGenerated]
            get
            {
                return rectangleF_0;
            }
            [CompilerGenerated]
            set
            {
                rectangleF_0 = value;
            }
        }

        public override void Execute()
        {
            if (!CanExecute())
            {
                return;
            }
            if (CurrentCanvas is CadCanvas)
            {
                CurrentOperationStatus = CommandEnums.CommandStatus.ImportDXFStart;
                method_0();
                if (ImportFiles.Count == 0)
                {
                    CurrentCanvas.SetCommand(new NoneCommand());
                    return;
                }
                CurrentOperationStatus = CommandEnums.CommandStatus.ImportDXFMove;
                ShowPlacementStatus();
            }
            if (CurrentCanvas is CamCanvas)
            {
                method_2();
            }
        }

        public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            if (!(CurrentCanvas is CamCanvas))
            {
                MousePoint = mousePoint;
                switch (commandSenderType)
                {
                    case CommandEnums.CommandSenderType.MouseDown:
                        method_1();
                        CurrentOperationStatus = CommandEnums.CommandStatus.ImportDXFEnd;
                        break;
                    case CommandEnums.CommandSenderType.MouseMove:
                        CurrentOperationStatus = CommandEnums.CommandStatus.ImportDXFMove;
                        CurrentCanvas.SelectionRectangle = new SelectionRectangle(MousePoint);
                        CurrentCanvas.SelectionRectangle.EndPoint = MousePoint + new UnitPoint(BoundingRectangle.Width, BoundingRectangle.Height);
                        CurrentCanvas.DoInvalidate();
                        break;
                }
                ShowPlacementStatus();
            }
        }

        private void method_0()
        {
            ImportFiles = new List<string>();
            pendingGeometry = null;
            string file = FileManager.SelectFile(CommonEnums.FileExtension.DXF);
            if (file == null)
            {
                return;
            }
            DXFImportExportExtended dxf = new();
            try
            {
                pendingGeometry = dxf.Open(file, reportInvalidFormat: true,
                    (bounds, target) => OpenFileCommand.ResolveMissingDxfUnits(GetParentWindow(), bounds, target));
            }
            catch (Exception error) when (error is IOException or InvalidDataException or UnauthorizedAccessException)
            {
                DialogHelper.ShowMessage(GetParentWindow(), error.Message, CommonFunction.GetUIMessage("DXF_FILE_IMPORT"));
                return;
            }
            if (pendingGeometry.Count == 0)
            {
                return;
            }

            ImportFiles.Add(file);
            BoundingRectangle = RectangleHelper.GetBoundingRectangle(pendingGeometry);
            drawingSize = OpenFileCommand.DescribeDxfSize(BoundingRectangle, dxf.ProjectDrawingUnits);
        }

        private void ShowPlacementStatus()
        {
            string message = CurrentOperationStatus == CommandEnums.CommandStatus.ImportDXFMove
                ? CurrentCanvas.GetUIMessage("Select_Location_To_Import_DXF") + " · " + drawingSize
                : drawingSize;
            CurrentCanvas.SetStatusBarMessage(message);
        }

        private void method_1()
        {
            if (CurrentCanvas is CamCanvas)
            {
                return;
            }
            if (pendingGeometry is { } list)
            {
                pendingGeometry = null;
                UnitPoint offset = new(MousePoint.XWhole - BoundingRectangle.X, MousePoint.YWhole - BoundingRectangle.Y);
                list.ForEach(shape => shape.Move(offset));
                CurrentCanvas.DataModel.AddObjects(CurrentCanvas.DataModel.ActiveLayer, list);
                if (CurrentCanvas.SelectionRectangle != null)
                {
                    CurrentCanvas.SelectionRectangle.Reset();
                }
                CurrentCanvas.SetCommand(new NoneCommand());
                CurrentCanvas.DoInvalidate();
            }
        }

        private void method_2()
        {
            ImportFiles = new List<string>();
            string file = FileManager.SelectFile(CommonEnums.FileExtension.DXF);
            if (file == null)
            {
                return;
            }
            ImportFiles.Add(file);
            DXFImportExportExtended dXFImportExportExtended = new();
            List<CAMShapeTool> list = dXFImportExportExtended.OpenCamShapes(ImportFiles.First());
            for (int i = 0; i < list.Count; i++)
            {
                CAMShapeTool cAMShapeTool = list[i];
                cAMShapeTool.UniqueID = IDrawObject.GenerateNewID("UID");
                string fileName = (string)(cAMShapeTool.Data = ApplicationExtensions.GetUniqueTmpStandardPartFileName());
                new CCAImportExport().Save(new List<IDrawObject> { cAMShapeTool }, fileName);
            }
            CurrentCanvas.DataModel.DeleteAllObject();
            CurrentCanvas.DataModel.AddObjects(CurrentCanvas.DataModel.ActiveLayer, list.OfType<IDrawObject>().ToList());
            CurrentCanvas.DoInvalidate();
        }
    }
}
