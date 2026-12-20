using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.DrawingDialogs;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam.Canvases
{
    public class CadCanvas : CommonCanvas
    {
        [CompilerGenerated]
        private List<TemporaryTrackPointData> list_0;

        [CompilerGenerated]
        public override CommonEnums.CanvasType Type => CommonEnums.CanvasType.CAD;

        public List<TemporaryTrackPointData> TemporaryTrackPointData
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

        public void AddCadImage(string string_4, RectangleF rectangleF_2)
        {
            ImageTool imageTool = ImageTool.GetImageTool(new ImageParameter(string_4, rectangleF_2));
            if (imageTool != null)
            {
                imageTool.IsSelected = false;
                DataModel.AddObject(DataModel.ImageLayer, imageTool);
            }
        }

        public void DrawSnapPoints(Action<ISnapPoint> action_0)
        {
            if (SnapPoint != null)
            {
                action_0(SnapPoint);
            }
            if (SuggestedSnapPoint != null)
            {
                action_0(SuggestedSnapPoint);
            }
            if (TemporaryTrackPointData == null)
            {
                return;
            }
            List<ISnapPoint> list = new();
            for (int i = 0; i < TemporaryTrackPointData.Count; i++)
            {
                TemporaryTrackPointData temporaryTrackPointData = TemporaryTrackPointData[i];
                if (temporaryTrackPointData == null || temporaryTrackPointData.TemporaryTrackPoints.IsNullOrEmpty())
                {
                    continue;
                }
                List<ISnapPoint> temporaryTrackPoints = temporaryTrackPointData.TemporaryTrackPoints;
                for (int j = 0; j < temporaryTrackPoints.Count; j++)
                {
                    ISnapPoint isnapPoint_0 = temporaryTrackPoints[j];
                    if (isnapPoint_0 != null && !list.Exists((ISnapPoint snapPoint) => snapPoint.SnapPoint.EqualsInPrecision4(isnapPoint_0.SnapPoint)))
                    {
                        isnapPoint_0.IsAcquired = false;
                        if (SnapPoint != null && isnapPoint_0.SnapPoint.EqualsInPrecision4(SnapPoint.SnapPoint))
                        {
                            isnapPoint_0.IsAcquired = SnapPoint.IsAcquired;
                        }
                        action_0(isnapPoint_0);
                        list.Add(isnapPoint_0);
                    }
                }
            }
        }

        internal Func<DrawingProperties, Task> PresentProperties { get; set; }
        internal Func<RadiusSlotInput, Task> PresentRadiusSlotInput { get; set; }
        internal Func<CopyArrayInput, Task> PresentCopyArrayInput { get; set; }
        internal Func<ScaleInputParam, Task<bool>> PresentScaleInput { get; set; }

        internal override async void OnMouseLeftButtonDownDoubleClick(PointF position)
        {
            if (!(CurrentCommand is NoneCommand) && !(CurrentCommand is SelectCommand))
            {
                base.OnMouseLeftButtonDownDoubleClick(position);
                return;
            }
            MMouseDownPoint = position;
            UnitPoint point = MCoOrdinateSystem.ToUnit(MMouseDownPoint);
            List<IDrawObject> hitObjects = DataModel.GetHitObjects(this, point);
            hitObjects.RemoveAll(shape => !shape.CanEditInCad);
            if (hitObjects.Count != 0)
            {
                PropertyCommand propertyCommand = new(this);
                SetCommand(propertyCommand);
                await propertyCommand.UpdateProperties(this, hitObjects);
                if (!(CurrentCommand is DimensionBaseCommand))
                {
                    SetCommand(new SelectCommand());
                }
            }
        }

        internal override bool OnMouseRightButtonDown(PointF position)
        {
            return true;
        }

        protected override void SetPreviousCommand(ICommand newCurrentCommand)
        {
            if (CurrentCommand is DimensionBaseCommand dimension && dimension != newCurrentCommand)
            {
                dimension.CloseHiddenPropertyDialog();
            }

            if (CurrentCommand is DrawCommand)
            {
                if (newCurrentCommand is DrawCommand)
                {
                    (newCurrentCommand as DrawCommand).NewAddedObjects.AddRange((CurrentCommand as DrawCommand).NewAddedObjects);
                }
                else
                {
                    CurrentCommand.Cancel();
                }
            }
        }

        public override ICommand GetCurrentCommand()
        {
            return CurrentCommand;
        }

        public override void SetCursor(CommonEnums.CursorType cursorType)
        {
            SetCursorDx(cursorType);
        }

        public override void SetCursorAndImage()
        {
            DirectXCanvas?.HideCursorImage();
            if (!(CurrentCommand is OpenFileCommand) && !(CurrentCommand is UndoRedoCommand))
            {
                CommonEnums.CursorType cursorType = GetCursorType();
                SetCursor(cursorType);
                DirectXCanvas?.SetCursorImage(cursorType);
            }
        }

        public override CommonEnums.CursorType GetCursorType()
        {
            if (!(CurrentCommand is DrawCommand) && !(CurrentCommand is EditDrawingNodesCommand))
            {
                return CommonEnums.CursorType.ArrowWithSquare;
            }
            return CommonEnums.CursorType.Crosshair;
        }

        public override SnapPointData GetSnapPoint(UnitPoint mousePoint)
        {
            List<IDrawObject> list = DataModel.MouseHoverObjects.ToList();
            if (list.IsNullOrEmpty())
            {
                list = ShapeFinder.smethod_20(this, DataModel.ImageLayer.Objects, mousePoint);
            }
            if (list == null)
            {
                list = new List<IDrawObject>();
            }
            bool flag = method_46();
            SnapPointSettings snapPointSettings = ConfigurationSettings.SnapPointSettings;
            if (flag && !list.Exists((IDrawObject idrawObject_0) => idrawObject_0 == NewDrawingObject))
            {
                list.Add(NewDrawingObject);
            }
            if (CurrentCommand is DrawCommand && (snapPointSettings.TemporaryTrackSnapPointEnable || snapPointSettings.ExtensionSnapPointEnable))
            {
                List<IDrawObject> list2 = ShapeFinder.smethod_19(this, DataModel.SnapPointLayer, mousePoint);
                if (!list2.IsNullOrEmpty())
                {
                    list.AddRange(list2);
                }
            }
            if (!flag)
            {
                list.Remove(NewDrawingObject);
            }
            if (list.IsNullOrEmpty())
            {
                return null;
            }
            List<SnapPointData> list3 = new();
            for (int num = 0; num < list.Count; num++)
            {
                IDrawObject drawObject = list[num];
                if (drawObject == null)
                {
                    continue;
                }
                CommonEnums.SnapPointMode snapPointMode = GetSnapPointMode(drawObject);
                List<ISnapPoint> snapPoints = drawObject.GetSnapPoints(snapPointMode, this, snapPointSettings, mousePoint, NewDrawingObject);
                if (snapPoints.IsNullOrEmpty())
                {
                    continue;
                }
                if (flag && NewDrawingObject.Id == drawObject.Id)
                {
                    ISnapPoint snapPoint = snapPoints.FirstOrDefault((ISnapPoint isnapPoint_2) => isnapPoint_2.SnapPoint.EqualsInPrecision4(MousePoint));
                    if (snapPoint == null)
                    {
                        continue;
                    }
                    snapPoints.Remove(snapPoint);
                    if (snapPoints.IsNullOrEmpty())
                    {
                        continue;
                    }
                }
                for (int num2 = 0; num2 < snapPoints.Count; num2++)
                {
                    ISnapPoint snapPoint2 = snapPoints[num2];
                    if (snapPoint2 != null)
                    {
                        list3.Add(new SnapPointData
                        {
                            Mode = snapPointMode,
                            SnapPoint = snapPoint2
                        });
                    }
                }
            }
            if (list3.IsNullOrEmpty())
            {
                return null;
            }
            return SnapPointHelper.smethod_7(list3, mousePoint);
        }

        public bool CanDrawNonCalculativeSnapPoints(IDrawObject idrawObject_0)
        {
            if (CurrentCommand is DrawCommand && NewDrawingObject != null && idrawObject_0 == NewDrawingObject)
            {
                return true;
            }
            if ((CurrentCommand is EditNodeCommand || CurrentCommand is EditDrawingNodesCommand) && NewDrawingObject != null && idrawObject_0 == NewDrawingObject)
            {
                return true;
            }
            CommonEnums.SnapPointMode snapPointMode = GetSnapPointMode(idrawObject_0);
            if (snapPointMode == CommonEnums.SnapPointMode.NonCalculative)
            {
                return true;
            }
            return false;
        }

        public override CommonEnums.SnapPointMode GetSnapPointMode(IDrawObject drawingObject)
        {
            bool isSelected = drawingObject.IsSelected;
            if (CurrentCommand is NoneCommand && isSelected)
            {
                return CommonEnums.SnapPointMode.NonCalculative;
            }
            if (CurrentCommand is SelectCommand && isSelected)
            {
                return CommonEnums.SnapPointMode.NonCalculative;
            }
            if ((CurrentCommand is DrawCommand || CurrentCommand is EditNodeCommand || CurrentCommand is EditDrawingNodesCommand) && isSelected && drawingObject.ObjectType == CommonEnums.eShape.Spline)
            {
                return CommonEnums.SnapPointMode.NonCalculative;
            }
            return CommonEnums.SnapPointMode.Calculative;
        }

        public void ShowTrackingObjectDetails(double double_0, double double_1, string string_4)
        {
            string text = string.Empty;
            if (double_1.GreaterThanInP4(0.0))
            {
                text = $"{string_4}: {double_1.RoundToThreePrecision().ToString(CurrentUICulture)} {ConfigurationSettings.MeasurementUnit}";
            }
            if (!double.IsNaN(double_0))
            {
                string angle = double_0.RoundToThreePrecision().ToString(CurrentUICulture);
                text = (!string.IsNullOrEmpty(text)) ? string.Format(CurrentUICulture, "{0} | {1}: {2}{3}", text, CommonFunction.GetUIMessage("ANGLE"), angle, '°') : string.Format(CurrentUICulture, "{0}: {1}{2}", CommonFunction.GetUIMessage("ANGLE"), angle, '°');
            }
            if (!string.IsNullOrEmpty(text))
            {
                DirectXCanvas?.ShowCursorToolTip(MousePoint, text);
            }
        }

        internal string GetDrawingPreviewDetails()
        {
            if (CurrentCommand is not DrawCommand || NewDrawingObject == null)
            {
                return CurrentCommand is DrawCommand ? GetCursorCoordinateDetails() : null;
            }

            try
            {
                string details = NewDrawingObject.GetInfoAsString();
                return string.IsNullOrWhiteSpace(details) ? GetCursorCoordinateDetails() : details;
            }
            catch
            {
                // A shape can be incomplete during the first pointer move. The preview
                // must remain interactive even when its informational text is not ready.
                return GetCursorCoordinateDetails();
            }
        }

        private string GetCursorCoordinateDetails()
        {
            string x = Math.Round(MousePoint.X, 3).ToString(CurrentUICulture);
            string y = Math.Round(MousePoint.Y, 3).ToString(CurrentUICulture);
            return $"X={x} | Y={y} {ConfigurationSettings.MeasurementUnit}";
        }

        private bool method_46()
        {
            if (!(CurrentCommand is EditNodeCommand) && !(CurrentCommand is EditDrawingNodesCommand) && !(CurrentCommand is DrawCommand))
            {
                return false;
            }
            if (NewDrawingObject == null)
            {
                return false;
            }
            if (NewDrawingObject.ObjectType != CommonEnums.eShape.Spline && NewDrawingObject.ObjectType != CommonEnums.eShape.PolyLine)
            {
                return false;
            }
            return true;
        }

        public void UpdateViewPort()
        {
            ViewPort = method_47();
        }

        private RectangleF method_47()
        {
            return DirectXCanvas.GetViewPort();
        }

    }
}
