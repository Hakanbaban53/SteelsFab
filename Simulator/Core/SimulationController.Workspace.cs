using SteelsFab.CadCam.CAM.DrawingDialogs;
using SteelsFab.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Threading;
using SteelsFab.CadCam.Shared.Graphics.Scene3D;
using SteelsFab.Simulator.Visuals;
using SteelsFab.Localization;
using AvaloniaThumb = Avalonia.Controls.Primitives.Thumb;
using SceneBrush = Avalonia.Media.SolidColorBrush;
using SceneColor = Avalonia.Media.Color;
using Vector3 = System.Numerics.Vector3;

namespace SteelsFab.Simulator.Core
{
    internal sealed partial class SimulationController
    {
        private SimulationContour[]? contoursByIndex;
        private readonly DispatcherTimer workspaceTimer = new(DispatcherPriority.Background) { Interval = TimeSpan.FromMilliseconds(100) };
        private readonly Dictionary<int, (int Contour, int Segment)> movementByLine = [];
        private readonly List<int> seekableLines = [];
        private List<MachineCode> workspaceCommands = [];
        private int displayedLine = -1;
        private SimulationContour? activeContour;
        private static readonly Vector3[] emptyTrace = [];
        private readonly LinesVisual3DEx PlannedTravel = new() { Thickness = 1.25, RetainBuffer = true, IsVisible = false };
        private readonly LinesVisual3DEx PlannedTrace = new() { Thickness = 1.85, RetainBuffer = true, IsVisible = false };
        private readonly LinesVisual3DEx sheetOutline = new() { Thickness = 1.5 };
        private string? playbackStatusKey;
        private bool workspaceCompleted;
        private bool updatingPlaybackProgress;
        private bool changingProgressWithPointer;
        private bool resumeAfterScrubbing;
        private bool progressThumbReleased;
        private double positionBeforeScrubbing;
        private Vector3 orbitDirection;
        private Vector3 orbitUp;
        private SimulationPlaybackControls PlaybackControls => workspace.PlaybackControls;
        private SimulationInspector Inspector => workspace.Inspector;
        private SimulationViewport ViewportView => workspace.Viewport;
        private SimulationHeader HeaderView => workspace.Header;
        private UcSimulationMachineCodePreview MachineCodePreview => Inspector.machineCodePreview;

        private double PlaybackSpeed => otherCuttingSpeed > 0 ? PlaybackMultiplier * Math.Max(1, previewCuttingSpeed / otherCuttingSpeed) : PlaybackMultiplier;

        private double PlaybackMultiplier => PlaybackControls.PlaybackRate.SelectedIndex switch
        {
            0 => 0.5,
            2 => 2.0,
            3 => 4.0,
            _ => 1.0
        };

        private void InitializePlaybackControls()
        {
            PlaybackControls.btnPlayPause.Click += (_, _) => TogglePlayPause();
            PlaybackControls.btnStop.Click += (_, _) => StopPlayback();
            PlaybackControls.btnMute.IsCheckedChanged += (_, _) => ApplyMute();
            PlaybackControls.chkAutoViewMode.IsCheckedChanged += (_, _) => torchRig?.SetFollowTorch(PlaybackControls.chkAutoViewMode.IsChecked == true);
            PlaybackControls.PlaybackRate.SelectionChanged += (_, _) => PlaybackRate_Changed();
            Slider progress = PlaybackControls.PlaybackProgress;
            progress.ValueChanged += (_, e) => Progress_ValueChanged(e.NewValue);
            progress.AddHandler(AvaloniaThumb.DragStartedEvent, (_, _) => Progress_DragStarted(), handledEventsToo: true);
            progress.AddHandler(Avalonia.Input.InputElement.PointerReleasedEvent, (_, _) => progressThumbReleased = true,
                Avalonia.Interactivity.RoutingStrategies.Tunnel);
            progress.AddHandler(AvaloniaThumb.DragCompletedEvent, (_, _) => Progress_DragCompleted(), handledEventsToo: true);
        }

        private void InitializeSimulationViewport()
        {
            ViewportView.SetSceneSurface(viewPort);
            workspace.LayoutModeChanged += compact =>
            {
                viewPort.ShowViewCube = !compact && !viewPort.Orthographic;
                RequestSceneFrame();
            };
            ViewportView.TopView.IsCheckedChanged += (_, _) =>
            {
                if (ViewportView.TopView.IsChecked == true)
                {
                    Projection_Checked(top: true);
                }
            };
            ViewportView.OrbitView.IsCheckedChanged += (_, _) =>
            {
                if (ViewportView.OrbitView.IsChecked == true)
                {
                    Projection_Checked(top: false);
                }
            };
            ViewportView.btnFitToScreen.Click += (_, _) => FitToScreen();
        }

        private void InitializeInspector()
        {
            DialogHelper.ApplyLocalizedResources(MachineCodePreview, "ucsimulationmachinecodepreview");
            Inspector.ContourRequested += SeekToContour;
            MachineCodePreview.LineRequested += line => SeekToLine(line, resume: playbackState == PlaybackState.Playing);
            Inspector.txtCurrentCuttingSpeed.KeyDown += (_, e) =>
            {
                if (e.Key is Avalonia.Input.Key.Enter or Avalonia.Input.Key.Escape)
                {
                    CommitCuttingSpeed(e.Key == Avalonia.Input.Key.Enter);
                    e.Handled = true;
                }
            };
            Inspector.txtCurrentCuttingSpeed.LostFocus += (_, _) => ApplyPreviewCuttingSpeed();
            Inspector.sliderVolume.ValueChanged += (_, _) => UpdateAudioVolume();
            Inspector.btnApplyKerf.Click += (_, _) => ApplyKerf();
            Inspector.btnChangeTorchRotation.Click += (_, _) => ApplyTorchRotation();
        }

        private void InitializeWorkspace()
        {
            HeaderView.JobFileName.Text = Path.GetFileName(document.Name);
            ToolTip.SetTip(HeaderView.JobFileName, document.Name);
            orbitDirection = viewPort.Pose.Look;
            orbitUp = viewPort.Pose.Up;
            workspaceCommands = ((SimulationMachineCodePreviewViewModel)MachineCodePreview.DataContext!).MachineCodes;
            BuildPlaybackGeometry();
            BuildTimeline();
            RebuildPlannedTrace();
            if (workspaceCommands is { Count: > 0 })
            {
                ConfigureCommandViews();
            }
            PlaybackControls.btnPlayPause.IsEnabled = PlaybackControls.btnStop.IsEnabled = document.Motions.Length > 0;
            UpdatePlaybackPosition();
            workspaceTimer.Tick += (_, _) => UpdatePlaybackPosition();
            workspaceTimer.Start();

            // The viewport receives its final size after the Inspector has been arranged.
            Dispatcher.UIThread.Post(RefitScene, DispatcherPriority.Loaded);
        }

        private void RebuildPlannedTrace()
        {
            List<Vector3> trace = [];
            List<Vector3> travel = [];
            Rect sheet = SheetTopBounds;
            Vector origin = SheetOrigin;
            float surfaceZ = SheetStrokeZ;
            Point previous = new(sheet.Left + otherStart.X, sheet.Top + otherStart.Y);
            for (int contour = 0; contour < document.Motions.Length; contour++)
            {
                Point entry = ToSurface(document.Entry(contour));
                AddTravel(previous, entry);
                for (int motion = 0; motion < document.Motions[contour].Length; motion++)
                {
                    DrawingMotion segment = document.Motions[contour][motion];
                    UnitPoint[] points = tracePoints[contour][motion];
                    if (points.Length < 2)
                    {
                        continue;
                    }

                    Point first = ToSurface(points[0]);
                    Point last = ToSurface(points[^1]);
                    if (segment.Operation == CommonEnums.EOperationMode.CommoncutIgnore)
                    {
                        AddTravel(first, last);
                    }
                    else
                    {
                        for (int index = 1; index < points.Length; index++)
                        {
                            trace.Add(ToVector(ToSurface(points[index - 1])));
                            trace.Add(ToVector(ToSurface(points[index])));
                        }
                    }
                }
                previous = ToSurface(document.PreviewExit(contour));
            }
            PlannedTrace.Points = trace;
            PlannedTravel.Points = travel;
            RequestSceneFrame();

            Point ToSurface(UnitPoint point)
            {
                return new Point(point.X, point.Y) + origin;
            }

            void AddTravel(Point start, Point end)
            {
                Vector direction = end - start;
                double length = direction.Length;
                if (length <= 0)
                {
                    return;
                }
                double step = Math.Max(sheet.Width, sheet.Height) / 80.0;
                if (step <= 0)
                {
                    return;
                }
                int dashes = Math.Max(1, Math.Min(80, (int)Math.Ceiling(length / step)));
                for (int index = 0; index < dashes; index++)
                {
                    travel.Add(ToVector(start + (direction * (index / (double)dashes))));
                    travel.Add(ToVector(start + (direction * ((index + 0.55) / dashes))));
                }
            }

            Vector3 ToVector(Point point)
            {
                return new((float)point.X, (float)point.Y, surfaceZ);
            }
        }

        private static string FormatAlternateUnit(double value, bool includeUnit = false)
        {
            bool metric = simulationProfile.SimulationMeasurementUnit == CommonEnums.EMeasurementUnit.MM;
            double converted = metric ? ConfigMeasurementUnitConverter.MmToInch(value) : ConfigMeasurementUnitConverter.InchToMm(value);
            return converted.ToString("0.###", CultureInfo.CurrentCulture) + (includeUnit ? (metric ? " INCH" : " MM") : "");
        }

        private void ConfigureCommandViews()
        {
            DrawingMotion[][] motions = document.Motions;
            contoursByIndex = new SimulationContour[motions.Length];
            List<SimulationContour> contours = new(motions.Length);
            for (int index = 0; index < motions.Length; index++)
            {
                List<int> lines = [];
                for (int segment = 0; segment < motions[index].Length; segment++)
                {
                    int line = motions[index][segment].Line;
                    if (line > 0 && line <= workspaceCommands.Count && motionSteps[index][segment] != null && !movementByLine.ContainsKey(line))
                    {
                        movementByLine.Add(line, (index, segment));
                        lines.Add(line);
                    }
                }
                if (lines.Count == 0)
                {
                    continue;
                }

                int first = lines.Min();
                int last = lines.Max();
                CommonEnums.EOperationMode operation = document.Operations[index];
                string titleKey = operation == CommonEnums.EOperationMode.Marking ? "Wpf.standalonesimulation.SimMarking"
                    : operation == CommonEnums.EOperationMode.OpenShape ? "Wpf.standalonesimulation.SimOpenCut"
                    : "Wpf.standalonesimulation.SimCut";
                SimulationContour contour = new()
                {
                    Number = (index + 1).ToString("00", CultureInfo.CurrentCulture),
                    Title = document.ProgramContourTitle(index) ?? LocalizedText.GetRequired(titleKey),
                    Lines = first == last ? first.ToString(CultureInfo.CurrentCulture) : $"{first}–{last}",
                    Index = index
                };
                contours.Add(contour);
                contoursByIndex[index] = contour;
            }

            Inspector.ContourList.ItemsSource = contours;
            seekableLines.AddRange(movementByLine.Keys.OrderBy(line => line));
            PlaybackControls.PlaybackProgress.Maximum = Math.Max(1, jobDuration.TotalSeconds);
            PlaybackControls.PlaybackProgress.IsEnabled = jobDuration > TimeSpan.Zero;
            Inspector.CommandCount.Text = string.Format(CultureInfo.CurrentCulture,
                LocalizedText.GetRequired("Wpf.standalonesimulation.SimLineCount"), workspaceCommands.Count);
        }

        private void UpdateWorkspacePalette(bool dark)
        {
            SetBrush("ThemeSurface", dark ? 0x17212E : 0xFFFFFF);
            SetBrush("ThemeRaised", dark ? 0x202C3A : 0xEFF4FA);
            SetBrush("ThemeInput", dark ? 0x202C3A : 0xF0F5FB);
            SetBrush("ThemeCanvas", dark ? 0x121E2B : 0xF1F7FC);
            SetBrush("ThemeText", dark ? 0xEDF4FF : 0x162839);
            SetBrush("ThemeMuted", dark ? 0xA8BBD0 : 0x506581);
            SetBrush("ThemeBorder", dark ? 0x374A5F : 0xC6D5E4);
            SetBrush("ThemeHover", dark ? 0x253548 : 0xEAF1F9);
            SetBrush("ThemeSelected", dark ? 0x2A4666 : 0xDEECFC);
            SetBrush("ThemeAccent", dark ? 0xA4CFFF : 0x205DA6);
            SetBrush("ThemeAccentFill", dark ? 0xA6D1FF : 0x205BA2);
            SetBrush("ThemeOnAccent", dark ? 0x11263A : 0xFFFFFF);
            SetBrush("ThemeDisabled", dark ? 0x8899AF : 0x66768B);
            viewPort.CoordinateSystemLabelForeground = ToColor(dark ? 0xEDF4FF : 0x162839);
            PlannedTrace.Color = ToColor(dark ? 0xF2B879 : 0x8B4E25);
            PlannedTravel.Color = ToColor(dark ? 0x8BBFE3 : 0x376B92);
            ViewportView.PlannedTraceSwatch.Fill = new SceneBrush(PlannedTrace.Color);
            ViewportView.PlannedTravelSwatch.Stroke = new SceneBrush(PlannedTravel.Color);

            void SetBrush(string key, int rgb)
            {
                workspace.Resources[key] = new SceneBrush(ToColor(rgb));
            }

            static SceneColor ToColor(int rgb)
            {
                return SceneColor.FromRgb((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb);
            }
        }

        private void SeekToContour(SimulationContour contour)
        {
            SeekToTime(contourEntryTimes[contour.Index], resume: playbackState == PlaybackState.Playing);
        }

        private void UpdatePlaybackPosition()
        {
            if (workspaceCommands == null || changingProgressWithPointer)
            {
                return;
            }

            int current = workspaceCompleted ? workspaceCommands.Count
                : playbackState == PlaybackState.Ready ? 0 : PlaybackLine;
            TimeSpan time = CurrentPlaybackTime;
            updatingPlaybackProgress = true;
            PlaybackControls.PlaybackProgress.Value = time.TotalSeconds;
            updatingPlaybackProgress = false;
            UpdateTimeLabel(time);
            UpdatePlaybackInspector(current);
        }

        private void UpdateTimeLabel(TimeSpan time)
        {
            PlaybackControls.PlaybackPosition.Text = $"{FormatTime(time)} / {FormatTime(jobDuration)}";

            static string FormatTime(TimeSpan value)
            {
                return $"{(int)value.TotalMinutes}:{value.Seconds:00}.{value.Milliseconds / 100}";
            }
        }

        private void UpdatePlaybackInspector(int current)
        {
            if (displayedLine != current)
            {
                displayedLine = current;
                MachineCodePreview.CurrentLineIndex = current - 1;
            }
            double x = torchPosition.X;
            double y = rectangleF.Height + torchPosition.Y;
            if ((!changingProgressWithPointer && playbackState == PlaybackState.Ready) || double.IsNaN(x) || double.IsNaN(y))
            {
                x = otherStart.X;
                y = otherStart.Y;
            }
            ViewportView.TorchPosition.Text = $"X {x:0.##} · Y {y:0.##}";
            string status = workspaceCompleted ? "SimComplete" : playbackState switch
            {
                PlaybackState.Playing => "SimPlaying",
                PlaybackState.Paused => "SimPaused",
                PlaybackState.Ready => "SimReady",
                _ => "SimReady"
            };
            if (playbackStatusKey != status)
            {
                playbackStatusKey = status;
                PlaybackControls.PlaybackStatus.Text = LocalizedText.GetRequired("Wpf.standalonesimulation." + status);
            }
            bool showPlan = current == 0 && !changingProgressWithPointer && playbackState == PlaybackState.Ready
                && PlannedTrace.Points.Count > 0;
            if (PlannedTrace.IsVisible != showPlan)
            {
                PlannedTrace.IsVisible = PlannedTravel.IsVisible = showPlan;
                RequestSceneFrame();
            }
            int contourIndex = renderedStep?.Contour ?? (current == 0 ? 0 : -1);
            if (contoursByIndex != null && contourIndex >= 0 && contourIndex < contoursByIndex.Length)
            {
                SetActiveContour(contoursByIndex[contourIndex]);
            }
            else
            {
                SetActiveContour(null);
            }
        }

        private void SetActiveContour(SimulationContour? contour)
        {
            if (activeContour == contour)
            {
                return;
            }

            activeContour = contour;
            Inspector.ContourList.SelectedItem = contour;
            if (contour != null && Inspector.ContourList.IsEffectivelyVisible)
            {
                Inspector.ContourList.ScrollIntoView(contour);
            }
        }

        private void Progress_DragStarted()
        {
            if (changingProgressWithPointer)
            {
                return;
            }

            positionBeforeScrubbing = CurrentPlaybackTime.TotalSeconds;
            changingProgressWithPointer = true;
            progressThumbReleased = false;
            resumeAfterScrubbing = playbackState == PlaybackState.Playing;
            SetPlaybackState(PlaybackState.Paused);
            RemovePlaybackClock();
            RenderScrubPreview(PlaybackTime(positionBeforeScrubbing));
        }

        private void Progress_DragCompleted()
        {
            if (!changingProgressWithPointer)
            {
                return;
            }

            changingProgressWithPointer = false;
            SeekToTime(PlaybackTime(progressThumbReleased ? PlaybackControls.PlaybackProgress.Value : positionBeforeScrubbing), resumeAfterScrubbing);
        }

        private void Progress_ValueChanged(double value)
        {
            if (updatingPlaybackProgress || timeline.Count == 0)
            {
                return;
            }
            TimeSpan time = PlaybackTime(value);
            UpdateTimeLabel(time);
            if (changingProgressWithPointer)
            {
                RenderScrubPreview(time);
            }
            else
            {
                SeekToTime(time, playbackState == PlaybackState.Playing);
            }
        }

        private void SeekToLine(int requestedLine, bool resume)
        {
            if (seekableLines.Count == 0)
            {
                return;
            }

            if (requestedLine <= 0)
            {
                StopPlayback();
                return;
            }
            if (requestedLine > seekableLines[^1])
            {
                CompletePlayback();
                return;
            }
            int index = seekableLines.BinarySearch(requestedLine);
            if (index < 0)
            {
                index = ~index;
            }

            int line = seekableLines[index];
            (int contour, int segment) = movementByLine[line];
            TimelineStep step = motionSteps[contour][segment]!;
            SeekToTime(step.Start, resume);
        }

        private void Projection_Checked(bool top)
        {
            if (torchRig == null)
            {
                return;
            }
            viewPort.Orthographic = top;
            viewPort.IsRotationEnabled = !top;
            viewPort.ShowViewCube = !top && !workspace.IsCompact;
            ViewportCamera camera = viewPort.Pose;
            Vector3 direction = top ? new Vector3(0, 0, -camera.Look.Length()) : orbitDirection;
            viewPort.Pose = camera with { Up = top ? Vector3.UnitY : orbitUp, Look = direction, Position = camera.Target - direction };
            RefitScene();
        }

        private void PlaybackRate_Changed()
        {
            if (playbackState != PlaybackState.Ready)
            {
                UpdatePlaybackSpeed();
            }
        }
    }
}
