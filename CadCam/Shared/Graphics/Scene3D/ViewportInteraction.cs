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
                MouseButton.None
                    or MouseButton.Left
                    or MouseButton.XButton1
                    or MouseButton.XButton2 => DragMode.None,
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
                DragMode.None
                    or DragMode.Zoom
                    or DragMode.ZoomRectangle => pose.Zoom(delta.Y * 0.01, pivot),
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
                    Key.None
                        or Key.Cancel
                        or Key.Back
                        or Key.Tab
                        or Key.LineFeed
                        or Key.Clear
                        or Key.Return
                        or Key.Pause
                        or Key.CapsLock
                        or Key.HangulMode
                        or Key.JunjaMode
                        or Key.FinalMode
                        or Key.KanjiMode
                        or Key.Escape
                        or Key.ImeConvert
                        or Key.ImeNonConvert
                        or Key.ImeAccept
                        or Key.ImeModeChange
                        or Key.Space
                        or Key.PageUp
                        or Key.PageDown
                        or Key.End
                        or Key.Home
                        or Key.Left
                        or Key.Up
                        or Key.Right
                        or Key.Down
                        or Key.Select
                        or Key.Print
                        or Key.Execute
                        or Key.Snapshot
                        or Key.Insert
                        or Key.Delete
                        or Key.Help
                        or Key.D0
                        or Key.D1
                        or Key.D2
                        or Key.D3
                        or Key.D4
                        or Key.D5
                        or Key.D6
                        or Key.D7
                        or Key.D8
                        or Key.D9
                        or Key.A
                        or Key.C
                        or Key.E
                        or Key.G
                        or Key.H
                        or Key.I
                        or Key.J
                        or Key.K
                        or Key.M
                        or Key.N
                        or Key.O
                        or Key.P
                        or Key.Q
                        or Key.S
                        or Key.T
                        or Key.V
                        or Key.W
                        or Key.X
                        or Key.Y
                        or Key.Z
                        or Key.LWin
                        or Key.RWin
                        or Key.Apps
                        or Key.Sleep
                        or Key.NumPad0
                        or Key.NumPad1
                        or Key.NumPad2
                        or Key.NumPad3
                        or Key.NumPad4
                        or Key.NumPad5
                        or Key.NumPad6
                        or Key.NumPad7
                        or Key.NumPad8
                        or Key.NumPad9
                        or Key.Multiply
                        or Key.Add
                        or Key.Separator
                        or Key.Subtract
                        or Key.Decimal
                        or Key.Divide
                        or Key.F1
                        or Key.F2
                        or Key.F3
                        or Key.F4
                        or Key.F5
                        or Key.F6
                        or Key.F7
                        or Key.F8
                        or Key.F9
                        or Key.F10
                        or Key.F11
                        or Key.F12
                        or Key.F13
                        or Key.F14
                        or Key.F15
                        or Key.F16
                        or Key.F17
                        or Key.F18
                        or Key.F19
                        or Key.F20
                        or Key.F21
                        or Key.F22
                        or Key.F23
                        or Key.F24
                        or Key.NumLock
                        or Key.Scroll
                        or Key.LeftShift
                        or Key.RightShift
                        or Key.LeftCtrl
                        or Key.RightCtrl
                        or Key.LeftAlt
                        or Key.RightAlt
                        or Key.BrowserBack
                        or Key.BrowserForward
                        or Key.BrowserRefresh
                        or Key.BrowserStop
                        or Key.BrowserSearch
                        or Key.BrowserFavorites
                        or Key.BrowserHome
                        or Key.VolumeMute
                        or Key.VolumeDown
                        or Key.VolumeUp
                        or Key.MediaNextTrack
                        or Key.MediaPreviousTrack
                        or Key.MediaStop
                        or Key.MediaPlayPause
                        or Key.LaunchMail
                        or Key.SelectMedia
                        or Key.LaunchApplication1
                        or Key.LaunchApplication2
                        or Key.OemSemicolon
                        or Key.OemPlus
                        or Key.OemComma
                        or Key.OemMinus
                        or Key.OemPeriod
                        or Key.OemQuestion
                        or Key.OemTilde
                        or Key.AbntC1
                        or Key.AbntC2
                        or Key.OemOpenBrackets
                        or Key.OemPipe
                        or Key.OemCloseBrackets
                        or Key.OemQuotes
                        or Key.Oem8
                        or Key.OemBackslash
                        or Key.ImeProcessed
                        or Key.System
                        or Key.OemAttn
                        or Key.OemFinish
                        or Key.DbeHiragana
                        or Key.DbeSbcsChar
                        or Key.DbeDbcsChar
                        or Key.OemBackTab
                        or Key.DbeNoRoman
                        or Key.CrSel
                        or Key.ExSel
                        or Key.EraseEof
                        or Key.Play
                        or Key.DbeNoCodeInput
                        or Key.NoName
                        or Key.DbeEnterDialogConversionMode
                        or Key.OemClear
                        or Key.DeadCharProcessed
                        or Key.FnLeftArrow
                        or Key.FnRightArrow
                        or Key.FnUpArrow
                        or Key.FnDownArrow
                        or Key.MediaHome
                        or Key.MediaChannelList
                        or Key.MediaChannelRaise
                        or Key.MediaChannelLower
                        or Key.MediaRecord
                        or Key.MediaRed
                        or Key.MediaGreen
                        or Key.MediaYellow
                        or Key.MediaBlue
                        or Key.MediaMenu
                        or Key.MediaMore
                        or Key.MediaOption
                        or Key.MediaInfo
                        or Key.MediaSearch
                        or Key.MediaSubtitle
                        or Key.MediaTvGuide
                        or Key.MediaPreviousChannel => null,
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
