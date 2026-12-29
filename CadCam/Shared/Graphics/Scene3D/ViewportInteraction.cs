using System;
using System.Collections.Generic;
using System.Numerics;
using Avalonia;
using Avalonia.Input;

namespace SteelsFab.CadCam.Shared.Graphics.Scene3D
{
    internal sealed class ViewportInteraction(
        Func<ViewportCamera> getPose, Action<ViewportCamera> applyPose, Func<Size> getViewSize,
        Func<IReadOnlyList<SceneMeshInstance>> getMeshes, Action zoomExtents, Action<Rect?> setSelection)
    {
        private static readonly (Key, ViewportGizmos.Face)[] FaceShortcuts =
        [
            (Key.F, ViewportGizmos.Front), (Key.B, ViewportGizmos.Back), (Key.L, ViewportGizmos.Left),
            (Key.R, ViewportGizmos.Right), (Key.U, ViewportGizmos.Top), (Key.D, ViewportGizmos.Bottom)
        ];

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

        internal bool Press(Point point, MouseButton button, KeyModifiers modifiers, int clicks, bool touch = false)
        {
            if (button == MouseButton.Left && ShowViewCube &&
                ViewportGizmos.PickFace(Pose, new Point(point.X - ViewSize.Width + ViewportGizmos.CubeSize,
                    point.Y - ViewSize.Height + ViewportGizmos.CubeSize)) is { } face)
            {
                applyPose(Pose.Face(face.Normal, face.Up));
                return true;
            }

            if (touch)
            {
                // One finger orbits, or pans where the view does not rotate. A double tap resets the view.
                button = clicks == 2 || !IsRotationEnabled ? MouseButton.Middle : MouseButton.Right;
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
                    or DragMode.ZoomRectangle
                    or DragMode.Pinch => pose.Zoom(delta.Y * 0.01, pivot),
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

        /// <summary>Moves and scales the view with two fingers, keeping the point first held between them under them.</summary>
        internal void Pinch(Point from, Point to, double factor)
        {
            if (drag != DragMode.Pinch)
            {
                drag = DragMode.Pinch;
                pivot = Pick(Pose, from);
            }

            applyPose(Pose.Pan(to - from, ViewSize, pivot).Zoom(-Math.Log(factor, 2.5), pivot));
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
                foreach ((Key faceKey, ViewportGizmos.Face face) in FaceShortcuts)
                {
                    if (faceKey == key)
                    {
                        applyPose(Pose.Face(face.Normal, face.Up));
                        return true;
                    }
                }
            }
            return false;
        }

        private Vector3 Pick(ViewportCamera pose, Point point)
        {
            return pose.Pick(point, ViewSize, getMeshes()) ?? pose.Target;
        }

        private enum DragMode { None, Rotate, Pan, Zoom, ZoomRectangle, FieldOfView, Pinch }
    }
}
