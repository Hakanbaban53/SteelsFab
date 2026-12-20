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
        public override CommonEnums.CanvasType Type => CommonEnums.CanvasType.CAD;

        [field: CompilerGenerated]
        public List<TemporaryTrackPointData> TemporaryTrackPointData
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public void AddCadImage(string string4, RectangleF rectangleF2)
        {
            ImageTool imageTool = ImageTool.GetImageTool(new ImageParameter(string4, rectangleF2));
            if (imageTool != null)
            {
                imageTool.IsSelected = false;
                DataModel.AddObject(DataModel.ImageLayer, imageTool);
            }
        }

        public void DrawSnapPoints(Action<ISnapPoint> action0)
        {
            if (SnapPoint != null)
            {
                action0(SnapPoint);
            }
            if (SuggestedSnapPoint != null)
            {
                action0(SuggestedSnapPoint);
            }
            if (TemporaryTrackPointData == null)
            {
                return;
            }
            List<ISnapPoint> list = [];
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
                    if (isnapPoint_0 != null && !list.Exists(snapPoint => snapPoint.SnapPoint.EqualsInPrecision4(isnapPoint_0.SnapPoint)))
                    {
                        isnapPoint_0.IsAcquired = false;
                        if (SnapPoint != null && isnapPoint_0.SnapPoint.EqualsInPrecision4(SnapPoint.SnapPoint))
                        {
                            isnapPoint_0.IsAcquired = SnapPoint.IsAcquired;
                        }
                        action0(isnapPoint_0);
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
            if (CurrentCommand is not NoneCommand and not SelectCommand)
            {
                base.OnMouseLeftButtonDownDoubleClick(position);
                return;
            }
            MMouseDownPoint = position;
            UnitPoint point = CoOrdinateHelper.ToUnit(MMouseDownPoint);
            List<IDrawObject> hitObjects = DataModel.GetHitObjects(this, point);
            _ = hitObjects.RemoveAll(shape => !shape.CanEditInCad);
            if (hitObjects.Count != 0)
            {
                PropertyCommand propertyCommand = new(this);
                SetCommand(propertyCommand);
                await propertyCommand.UpdateProperties(this, hitObjects).ConfigureAwait(false);
                if (CurrentCommand is not DimensionBaseCommand)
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
            if (CurrentCommand is not OpenFileCommand and not UndoRedoCommand)
            {
                CommonEnums.CursorType cursorType = GetCursorType();
                SetCursor(cursorType);
                DirectXCanvas?.SetCursorImage(cursorType);
            }
        }

        public override CommonEnums.CursorType GetCursorType()
        {
            return CurrentCommand is not DrawCommand and not EditDrawingNodesCommand ? CommonEnums.CursorType.ArrowWithSquare
                : CommonEnums.CursorType.Crosshair;
        }

        public override SnapPointData GetSnapPoint(UnitPoint mousePoint)
        {
            List<IDrawObject> list = [.. DataModel.MouseHoverObjects];
            if (list.IsNullOrEmpty())
            {
                list = ShapeFinder.smethod_20(this, DataModel.ImageLayer.Objects, mousePoint);
            }
            list ??= [];
            bool flag = method_46();
            SnapPointSettings snapPointSettings = ConfigurationSettings.SnapPointSettings;
            if (flag && !list.Exists(idrawObject_0 => idrawObject_0 == NewDrawingObject))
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
                _ = list.Remove(NewDrawingObject);
            }
            if (list.IsNullOrEmpty())
            {
                return null;
            }
            List<SnapPointData> list3 = [];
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
                    ISnapPoint snapPoint = snapPoints.FirstOrDefault(isnapPoint_2 => isnapPoint_2.SnapPoint.EqualsInPrecision4(MousePoint));
                    if (snapPoint == null)
                    {
                        continue;
                    }
                    _ = snapPoints.Remove(snapPoint);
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
            return list3.IsNullOrEmpty() ? null : SnapPointHelper.smethod_7(list3, mousePoint);
        }

        public bool CanDrawNonCalculativeSnapPoints(IDrawObject idrawObject0)
        {
            if (CurrentCommand is DrawCommand && NewDrawingObject != null && idrawObject0 == NewDrawingObject)
            {
                return true;
            }
            if ((CurrentCommand is EditNodeCommand || CurrentCommand is EditDrawingNodesCommand) && NewDrawingObject != null && idrawObject0 == NewDrawingObject)
            {
                return true;
            }
            CommonEnums.SnapPointMode snapPointMode = GetSnapPointMode(idrawObject0);
            return snapPointMode == CommonEnums.SnapPointMode.NonCalculative;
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
            return (CurrentCommand is DrawCommand || CurrentCommand is EditNodeCommand || CurrentCommand is EditDrawingNodesCommand) && isSelected && drawingObject.ObjectType == CommonEnums.eShape.Spline
                ? CommonEnums.SnapPointMode.NonCalculative
                : CommonEnums.SnapPointMode.Calculative;
        }

        public void ShowTrackingObjectDetails(double double0, double double1, string string4)
        {
            string text = string.Empty;
            if (double1.GreaterThanInP4(0.0))
            {
                text = $"{string4}: {double1.RoundToThreePrecision().ToString(CurrentUICulture)} {ConfigurationSettings.MeasurementUnit}";
            }
            if (!double.IsNaN(double0))
            {
                string angle = double0.RoundToThreePrecision().ToString(CurrentUICulture);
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
            if (CurrentCommand is not EditNodeCommand and not EditDrawingNodesCommand and not DrawCommand)
            {
                return false;
            }
            if (NewDrawingObject == null)
            {
                return false;
            }
            return NewDrawingObject.ObjectType is CommonEnums.eShape.Spline or CommonEnums.eShape.PolyLine;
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
