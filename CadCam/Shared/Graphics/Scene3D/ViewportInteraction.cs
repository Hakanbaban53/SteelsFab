using System;
using System.Collections.Generic;
using System.Numerics;
using Avalonia;
using Avalonia.Input;

namespace SteelsCAM.CadCam.Shared.Graphics.Scene3D
{
    internal sealed class ViewportInteraction(
        Func<ViewportCamera> getPose, Action<ViewportCamera> applyPose, Func<Size> getViewSize,
        Func<IReadOnlyList<SceneMeshInstance>> getMeshes, Action zoomExtents, Action<Rect?> setSelection)
    {
        private Point lastPointer;
        private Point dragStart;
        private ViewportCamera initialPose;
        private Vector3 pivot;
        private DragMode drag;

        internal bool ShowViewCube { get; set; } = true;
        internal bool IsRotationEnabled { get; set; } = true;
        internal bool IsDragging => drag != DragMode.None;
        private ViewportCamera Pose => getPose();
        private Size ViewSize => getViewSize();

        internal void RememberInitialPose()
        {
            initialPose = Pose;
        }

        private void ResetCamera()
        {
            if (IsRotationEnabled && initialPose.Look.LengthSquared() > 0)
            {
                applyPose(initialPose);
            }

            zoomExtents();
        }

        internal void ZoomAt(Point point, double delta)
        {
            ViewportCamera pose = Pose;
            applyPose(pose.Zoom(delta, Pick(pose, point)));
        }

        internal bool Press(Point point, MouseButton button, KeyModifiers modifiers, int clicks)
        {
            if (button == MouseButton.Left && ShowViewCube &&
                ViewportGizmos.PickFace(Pose, new Point(point.X - ViewSize.Width + ViewportGizmos.CubeSize,
                    point.Y - ViewSize.Height + ViewportGizmos.CubeSize)) is { } face)
            {
                applyPose(Pose.Face(face.Normal, face.Up));
                return true;
            }

            if (button == MouseButton.Middle && clicks == 2)
            {
                ResetCamera();
                return true;
            }

            if (button == MouseButton.Right && clicks == 2 && modifiers == KeyModifiers.None)
            {
                ViewportCamera pose = Pose;
                Vector3 target = Pick(pose, point);
                applyPose(pose with { Position = target - pose.Look });
                return true;
            }

            drag = button switch
            {
                MouseButton.Middle => DragMode.Pan,
                MouseButton.Right when modifiers == (KeyModifiers.Control | KeyModifiers.Shift) => DragMode.ZoomRectangle,
                MouseButton.Right when modifiers == KeyModifiers.Shift => DragMode.Pan,
                MouseButton.Right when modifiers == KeyModifiers.Control => DragMode.Zoom,
                MouseButton.Right when modifiers == KeyModifiers.Alt && Pose.OrthographicWidth <= 0 => DragMode.FieldOfView,
                MouseButton.Right when IsRotationEnabled => DragMode.Rotate,
                MouseButton.None => throw new NotImplementedException(),
                MouseButton.Left => throw new NotImplementedException(),
                MouseButton.XButton1 => throw new NotImplementedException(),
                MouseButton.XButton2 => throw new NotImplementedException(),
                _ => DragMode.None
            };
            if (drag == DragMode.None)
            {
                return false;
            }

            dragStart = lastPointer = point;
            pivot = Pick(Pose, point);
            return true;
        }

        internal bool Move(Point point)
        {
            if (drag == DragMode.None)
            {
                return false;
            }

            Point delta = point - lastPointer;
            lastPointer = point;
            if (drag == DragMode.ZoomRectangle)
            {
                Rect rectangle = new Rect(dragStart, point).Normalize();
                setSelection(rectangle);
                return true;
            }

            ViewportCamera pose = Pose;
            applyPose(drag switch
            {
                DragMode.Rotate => pose.Rotate(delta, pivot),
                DragMode.Pan => pose.Pan(delta, ViewSize, pivot),
                DragMode.FieldOfView => pose.ChangeFieldOfView(delta.Y * 0.01),
                DragMode.None => throw new NotImplementedException(),
                DragMode.Zoom => throw new NotImplementedException(),
                DragMode.ZoomRectangle => throw new NotImplementedException(),
                _ => pose.Zoom(delta.Y * 0.01, pivot)
            });
            return true;
        }

        internal bool Release(Point point)
        {
            if (drag == DragMode.None)
            {
                return false;
            }

            if (drag == DragMode.ZoomRectangle)
            {
                Rect rect = new Rect(dragStart, point).Normalize();
                setSelection(null);
                if (rect.Width >= 5 && rect.Height >= 5)
                {
                    applyPose(Pose.ZoomToArea(rect, ViewSize));
                }
            }
            drag = DragMode.None;
            return true;
        }

        internal void CancelDrag()
        {
            if (drag == DragMode.ZoomRectangle)
            {
                setSelection(null);
            }

            drag = DragMode.None;
        }

        internal bool HandleKey(Key key, KeyModifiers modifiers)
        {
            if (key == Key.Home)
            {
                ResetCamera();
                return true;
            }
            if (key == Key.E && modifiers == (KeyModifiers.Control | KeyModifiers.Shift))
            {
                zoomExtents();
                return true;
            }
            if (IsRotationEnabled && modifiers == KeyModifiers.Control)
            {
                ViewportGizmos.Face? face = key switch
                {
                    Key.F => ViewportGizmos.Front,
                    Key.B => ViewportGizmos.Back,
                    Key.L => ViewportGizmos.Left,
                    Key.R => ViewportGizmos.Right,
                    Key.U => ViewportGizmos.Top,
                    Key.D => ViewportGizmos.Bottom,
                    Key.None => throw new NotImplementedException(),
                    Key.Cancel => throw new NotImplementedException(),
                    Key.Back => throw new NotImplementedException(),
                    Key.Tab => throw new NotImplementedException(),
                    Key.LineFeed => throw new NotImplementedException(),
                    Key.Clear => throw new NotImplementedException(),
                    Key.Return => throw new NotImplementedException(),
                    Key.Pause => throw new NotImplementedException(),
                    Key.CapsLock => throw new NotImplementedException(),
                    Key.HangulMode => throw new NotImplementedException(),
                    Key.JunjaMode => throw new NotImplementedException(),
                    Key.FinalMode => throw new NotImplementedException(),
                    Key.KanjiMode => throw new NotImplementedException(),
                    Key.Escape => throw new NotImplementedException(),
                    Key.ImeConvert => throw new NotImplementedException(),
                    Key.ImeNonConvert => throw new NotImplementedException(),
                    Key.ImeAccept => throw new NotImplementedException(),
                    Key.ImeModeChange => throw new NotImplementedException(),
                    Key.Space => throw new NotImplementedException(),
                    Key.PageUp => throw new NotImplementedException(),
                    Key.PageDown => throw new NotImplementedException(),
                    Key.End => throw new NotImplementedException(),
                    Key.Home => throw new NotImplementedException(),
                    Key.Left => throw new NotImplementedException(),
                    Key.Up => throw new NotImplementedException(),
                    Key.Right => throw new NotImplementedException(),
                    Key.Down => throw new NotImplementedException(),
                    Key.Select => throw new NotImplementedException(),
                    Key.Print => throw new NotImplementedException(),
                    Key.Execute => throw new NotImplementedException(),
                    Key.Snapshot => throw new NotImplementedException(),
                    Key.Insert => throw new NotImplementedException(),
                    Key.Delete => throw new NotImplementedException(),
                    Key.Help => throw new NotImplementedException(),
                    Key.D0 => throw new NotImplementedException(),
                    Key.D1 => throw new NotImplementedException(),
                    Key.D2 => throw new NotImplementedException(),
                    Key.D3 => throw new NotImplementedException(),
                    Key.D4 => throw new NotImplementedException(),
                    Key.D5 => throw new NotImplementedException(),
                    Key.D6 => throw new NotImplementedException(),
                    Key.D7 => throw new NotImplementedException(),
                    Key.D8 => throw new NotImplementedException(),
                    Key.D9 => throw new NotImplementedException(),
                    Key.A => throw new NotImplementedException(),
                    Key.C => throw new NotImplementedException(),
                    Key.E => throw new NotImplementedException(),
                    Key.G => throw new NotImplementedException(),
                    Key.H => throw new NotImplementedException(),
                    Key.I => throw new NotImplementedException(),
                    Key.J => throw new NotImplementedException(),
                    Key.K => throw new NotImplementedException(),
                    Key.M => throw new NotImplementedException(),
                    Key.N => throw new NotImplementedException(),
                    Key.O => throw new NotImplementedException(),
                    Key.P => throw new NotImplementedException(),
                    Key.Q => throw new NotImplementedException(),
                    Key.S => throw new NotImplementedException(),
                    Key.T => throw new NotImplementedException(),
                    Key.V => throw new NotImplementedException(),
                    Key.W => throw new NotImplementedException(),
                    Key.X => throw new NotImplementedException(),
                    Key.Y => throw new NotImplementedException(),
                    Key.Z => throw new NotImplementedException(),
                    Key.LWin => throw new NotImplementedException(),
                    Key.RWin => throw new NotImplementedException(),
                    Key.Apps => throw new NotImplementedException(),
                    Key.Sleep => throw new NotImplementedException(),
                    Key.NumPad0 => throw new NotImplementedException(),
                    Key.NumPad1 => throw new NotImplementedException(),
                    Key.NumPad2 => throw new NotImplementedException(),
                    Key.NumPad3 => throw new NotImplementedException(),
                    Key.NumPad4 => throw new NotImplementedException(),
                    Key.NumPad5 => throw new NotImplementedException(),
                    Key.NumPad6 => throw new NotImplementedException(),
                    Key.NumPad7 => throw new NotImplementedException(),
                    Key.NumPad8 => throw new NotImplementedException(),
                    Key.NumPad9 => throw new NotImplementedException(),
                    Key.Multiply => throw new NotImplementedException(),
                    Key.Add => throw new NotImplementedException(),
                    Key.Separator => throw new NotImplementedException(),
                    Key.Subtract => throw new NotImplementedException(),
                    Key.Decimal => throw new NotImplementedException(),
                    Key.Divide => throw new NotImplementedException(),
                    Key.F1 => throw new NotImplementedException(),
                    Key.F2 => throw new NotImplementedException(),
                    Key.F3 => throw new NotImplementedException(),
                    Key.F4 => throw new NotImplementedException(),
                    Key.F5 => throw new NotImplementedException(),
                    Key.F6 => throw new NotImplementedException(),
                    Key.F7 => throw new NotImplementedException(),
                    Key.F8 => throw new NotImplementedException(),
                    Key.F9 => throw new NotImplementedException(),
                    Key.F10 => throw new NotImplementedException(),
                    Key.F11 => throw new NotImplementedException(),
                    Key.F12 => throw new NotImplementedException(),
                    Key.F13 => throw new NotImplementedException(),
                    Key.F14 => throw new NotImplementedException(),
                    Key.F15 => throw new NotImplementedException(),
                    Key.F16 => throw new NotImplementedException(),
                    Key.F17 => throw new NotImplementedException(),
                    Key.F18 => throw new NotImplementedException(),
                    Key.F19 => throw new NotImplementedException(),
                    Key.F20 => throw new NotImplementedException(),
                    Key.F21 => throw new NotImplementedException(),
                    Key.F22 => throw new NotImplementedException(),
                    Key.F23 => throw new NotImplementedException(),
                    Key.F24 => throw new NotImplementedException(),
                    Key.NumLock => throw new NotImplementedException(),
                    Key.Scroll => throw new NotImplementedException(),
                    Key.LeftShift => throw new NotImplementedException(),
                    Key.RightShift => throw new NotImplementedException(),
                    Key.LeftCtrl => throw new NotImplementedException(),
                    Key.RightCtrl => throw new NotImplementedException(),
                    Key.LeftAlt => throw new NotImplementedException(),
                    Key.RightAlt => throw new NotImplementedException(),
                    Key.BrowserBack => throw new NotImplementedException(),
                    Key.BrowserForward => throw new NotImplementedException(),
                    Key.BrowserRefresh => throw new NotImplementedException(),
                    Key.BrowserStop => throw new NotImplementedException(),
                    Key.BrowserSearch => throw new NotImplementedException(),
                    Key.BrowserFavorites => throw new NotImplementedException(),
                    Key.BrowserHome => throw new NotImplementedException(),
                    Key.VolumeMute => throw new NotImplementedException(),
                    Key.VolumeDown => throw new NotImplementedException(),
                    Key.VolumeUp => throw new NotImplementedException(),
                    Key.MediaNextTrack => throw new NotImplementedException(),
                    Key.MediaPreviousTrack => throw new NotImplementedException(),
                    Key.MediaStop => throw new NotImplementedException(),
                    Key.MediaPlayPause => throw new NotImplementedException(),
                    Key.LaunchMail => throw new NotImplementedException(),
                    Key.SelectMedia => throw new NotImplementedException(),
                    Key.LaunchApplication1 => throw new NotImplementedException(),
                    Key.LaunchApplication2 => throw new NotImplementedException(),
                    Key.OemSemicolon => throw new NotImplementedException(),
                    Key.OemPlus => throw new NotImplementedException(),
                    Key.OemComma => throw new NotImplementedException(),
                    Key.OemMinus => throw new NotImplementedException(),
                    Key.OemPeriod => throw new NotImplementedException(),
                    Key.OemQuestion => throw new NotImplementedException(),
                    Key.OemTilde => throw new NotImplementedException(),
                    Key.AbntC1 => throw new NotImplementedException(),
                    Key.AbntC2 => throw new NotImplementedException(),
                    Key.OemOpenBrackets => throw new NotImplementedException(),
                    Key.OemPipe => throw new NotImplementedException(),
                    Key.OemCloseBrackets => throw new NotImplementedException(),
                    Key.OemQuotes => throw new NotImplementedException(),
                    Key.Oem8 => throw new NotImplementedException(),
                    Key.OemBackslash => throw new NotImplementedException(),
                    Key.ImeProcessed => throw new NotImplementedException(),
                    Key.System => throw new NotImplementedException(),
                    Key.OemAttn => throw new NotImplementedException(),
                    Key.OemFinish => throw new NotImplementedException(),
                    Key.DbeHiragana => throw new NotImplementedException(),
                    Key.DbeSbcsChar => throw new NotImplementedException(),
                    Key.DbeDbcsChar => throw new NotImplementedException(),
                    Key.OemBackTab => throw new NotImplementedException(),
                    Key.DbeNoRoman => throw new NotImplementedException(),
                    Key.CrSel => throw new NotImplementedException(),
                    Key.ExSel => throw new NotImplementedException(),
                    Key.EraseEof => throw new NotImplementedException(),
                    Key.Play => throw new NotImplementedException(),
                    Key.DbeNoCodeInput => throw new NotImplementedException(),
                    Key.NoName => throw new NotImplementedException(),
                    Key.DbeEnterDialogConversionMode => throw new NotImplementedException(),
                    Key.OemClear => throw new NotImplementedException(),
                    Key.DeadCharProcessed => throw new NotImplementedException(),
                    Key.FnLeftArrow => throw new NotImplementedException(),
                    Key.FnRightArrow => throw new NotImplementedException(),
                    Key.FnUpArrow => throw new NotImplementedException(),
                    Key.FnDownArrow => throw new NotImplementedException(),
                    Key.MediaHome => throw new NotImplementedException(),
                    Key.MediaChannelList => throw new NotImplementedException(),
                    Key.MediaChannelRaise => throw new NotImplementedException(),
                    Key.MediaChannelLower => throw new NotImplementedException(),
                    Key.MediaRecord => throw new NotImplementedException(),
                    Key.MediaRed => throw new NotImplementedException(),
                    Key.MediaGreen => throw new NotImplementedException(),
                    Key.MediaYellow => throw new NotImplementedException(),
                    Key.MediaBlue => throw new NotImplementedException(),
                    Key.MediaMenu => throw new NotImplementedException(),
                    Key.MediaMore => throw new NotImplementedException(),
                    Key.MediaOption => throw new NotImplementedException(),
                    Key.MediaInfo => throw new NotImplementedException(),
                    Key.MediaSearch => throw new NotImplementedException(),
                    Key.MediaSubtitle => throw new NotImplementedException(),
                    Key.MediaTvGuide => throw new NotImplementedException(),
                    Key.MediaPreviousChannel => throw new NotImplementedException(),
                    _ => null
                };
                if (face is { } direction)
                {
                    applyPose(Pose.Face(direction.Normal, direction.Up));
                    return true;
                }
            }
            return false;
        }

        private Vector3 Pick(ViewportCamera pose, Point point)
        {
            return pose.Pick(point, ViewSize, getMeshes()) ?? pose.Target;
        }

        private enum DragMode { None, Rotate, Pan, Zoom, ZoomRectangle, FieldOfView }
    }
}
