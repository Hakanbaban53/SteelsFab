using SteelsFab.CadCam.CAM.DrawingDialogs;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Globalization;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Threading;
using SteelsFab.CadCam.CAM.ImportExport;
using SteelsFab.Data;
using SteelsFab.CadCam.Shared.Graphics.Scene3D;
using SceneColor = Avalonia.Media.Color;
using Vector3 = System.Numerics.Vector3;

namespace SteelsFab.Simulator.Core
{
    internal sealed partial class SimulationController : IDisposable
    {
        private enum PlaybackState { Ready, Playing, Paused }

        private TorchRig torchRig = null!;

        private double otherThickness;

        private double travelHeight;

        private double cutHeight;

        private double previewCuttingSpeed;

        private double otherCuttingSpeed;

        private double pierceSeconds;

        private double travelSpeed;

        private double markingSpeed;

        private readonly DispatcherTimer sceneTimer = new() { Interval = TimeSpan.FromSeconds(1.0 / 60) };

        private bool sceneQueued;
        private bool sceneClosed;
        private readonly SimulationAudioMixer audioMixer;

        private UnitPoint otherStart;

        private double lastSmoothnessFactor;

        private readonly SimulationDocument document;
        private EssiHeaderDetail? essiHeaderDetail;

        private RectangleF rectangleF;

        private static readonly Configuration simulationProfile = Configuration.LoadSimulationProfile();
        private readonly SimulationPlaybackPreferences preferences = SimulationPlaybackPreferences.Load(simulationProfile.IsMute);


        private PlaybackState playbackState;

        private double otherUnitScale = 1.0;

        private static double otherWidth = 2.0;

        public double TorchScale { get; set; } = 210.09 * simulationProfile.SimulationUnitScale;
        public double TorchBeamDiameter { get; set; } = .0045 * simulationProfile.SimulationUnitScale;

        public static double UnitScale => simulationProfile.SimulationUnitScale;

        private double torchAzimuth;
        private double torchTilt;

        private double TorchZAxisRotationAngle
        {
            get => torchAzimuth;
            set
            {
                if (torchAzimuth.Equals(value))
                {
                    return;
                }

                torchAzimuth = value;
                Inspector.txtZRotation.Text = value.ToString(CultureInfo.CurrentCulture);
            }
        }

        private double Torch1RotationAngle
        {
            get => torchTilt;
            set
            {
                if (torchTilt.Equals(value))
                {
                    return;
                }

                torchTilt = value;
                Inspector.txtXRotation.Text = value.ToString(CultureInfo.CurrentCulture);
            }
        }

        private void ViewportCameraChanged(object? sender, EventArgs e)
        {
            torchRig?.CaptureCameraOffset(viewPort.Pose);
            RequestSceneFrame();
        }

        private void FitToSheet()
        {
            viewPort.ZoomExtents();
            bool flag = SheetExceedsViewport();
            double num = 0.05;
            if (!flag)
            {
                for (int attempt = 0; attempt < 48 && !flag; attempt++)
                {
                    viewPort.Zoom(0.0 - num);
                    if (flag = SheetExceedsViewport())
                    {
                        viewPort.Zoom(num);
                    }
                }
                return;
            }
            for (int attempt = 0; attempt < 48 && flag; attempt++)
            {
                viewPort.Zoom(num);
                if (!(flag = SheetExceedsViewport()))
                {
                    viewPort.Zoom(0.0 - num);
                }
            }
        }

        private bool SheetExceedsViewport()
        {
            Rect rect = Get2DBoundingBox();
            Rect otherRect = new(viewPort.ViewSize);
            otherRect = otherRect.Inflate(new Thickness(-Math.Min(86, otherRect.Width * 0.07), -Math.Min(76, otherRect.Height * 0.10)));
            bool result = false;
            if (rect.Left < otherRect.Left)
            {
                result = true;
            }
            else if (rect.Right > otherRect.Right)
            {
                result = true;
            }
            else if (rect.Top < otherRect.Top)
            {
                result = true;
            }
            else if (rect.Bottom > otherRect.Bottom)
            {
                result = true;
            }
            return result;
        }

        private Rect Get2DBoundingBox()
        {
            ViewportProjection projection = viewPort.Pose.Projection(viewPort.ViewSize);
            if (!projection.IsValid || torchRig?.SheetMesh is not { } sheet)
            {
                return default;
            }

            Rect? bounds = null;
            foreach (Vector3 position in sheet.Vertices)
            {
                if (!projection.TryProject(position, out Point projected))
                {
                    continue;
                }

                if (bounds is { } current)
                {
                    Point topLeft = new(Math.Min(current.Left, projected.X), Math.Min(current.Top, projected.Y));
                    Point bottomRight = new(Math.Max(current.Right, projected.X), Math.Max(current.Bottom, projected.Y));
                    bounds = new Rect(topLeft, bottomRight);
                }
                else
                {
                    bounds = new Rect(projected, new Size(1, 1));
                }
            }
            return bounds ?? default;
        }

        private void RequestSceneFrame()
        {
            if (sceneQueued || !IsSceneVisible)
            {
                return;
            }

            sceneQueued = true;
            Dispatcher.UIThread.Post(DrawSimulationScene, DispatcherPriority.Render);
        }

        private void DrawSimulationScene()
        {
            sceneQueued = false;
            if (!IsSceneVisible)
            {
                return;
            }

            UpdateSceneMeshes();
            viewPort.UpdateFrame();
        }

        private bool IsSceneVisible => !sceneClosed && workspace.IsEffectivelyVisible
            && TopLevel.GetTopLevel(workspace) is { } topLevel && topLevel is not Window { WindowState: WindowState.Minimized };

        private void CreateTorchRig(double width, double height, EssiHeaderDetail? essiHeaderDetail)
        {
            otherThickness = essiHeaderDetail?.MaterialThickness ?? (10.0 * UnitScale);
            torchRig = new TorchRig(viewPort, width, height, otherThickness, otherStart, simulationProfile);
        }

        private readonly SceneSurface viewPort = new();
        private readonly SimulationPalette scenePalette = new();
        private readonly SimulationWorkspace workspace;

        internal SimulationController(SimulationWorkspace workspace, SimulationDocument document)
        {
            this.workspace = workspace;
            this.document = document;
            audioMixer = new SimulationAudioMixer(playbackClock);
            InitializePlaybackControls();
            InitializeInspector();
            InitializeSimulationViewport();
            sceneTimer.Tick += (_, _) => AdvancePlayback();
            viewPort.CameraChanged += ViewportCameraChanged;
            InitializeDocument();
        }

        internal void Start()
        {
            workspace.ActualThemeVariantChanged += RefreshScenePalette;
            RefreshScenePalette(workspace, EventArgs.Empty);
            InitializeScene();
            RequestSceneFrame();
        }

        internal void RefreshVisibleScene()
        {
            if (!IsSceneVisible)
            {
                return;
            }

            AdvancePlayback();
            RequestSceneFrame();
        }

        private void RefreshScenePalette(object? sender, EventArgs args)
        {
            bool dark = workspace.ActualThemeVariant == Avalonia.Styling.ThemeVariant.Dark;
            UpdateWorkspacePalette(dark);
            scenePalette.Update(dark);
            InvalidateTraceMaterials();
            sheetOutline.Color = SimulationPalette.OutlineFor(dark);
            RequestSceneFrame();
        }

        internal static SimulationDocument ReadDocument(string name, string contents)
        {
            return new(name, contents, fallbackSheet: simulationProfile.SimulationSheet);
        }

        private Rect SheetTopBounds => new(-rectangleF.Width / 2, -rectangleF.Height / 2, rectangleF.Width, rectangleF.Height);

        private double SheetTopZ => otherThickness / 2;
        // A small lift separates coplanar strokes from the sheet in model space.
        // A fixed clip-space bias can put the outline in front of the torch.
        private float SheetStrokeZ => (float)(SheetTopZ + (.01 * UnitScale));

        private Vector SheetOrigin => new(-rectangleF.Width / 2, rectangleF.Height / 2);

        private void InitializeDocument()
        {
            essiHeaderDetail = document.Job.Header;
            rectangleF = document.Sheet;
            otherStart = essiHeaderDetail?.OriginPoint ?? default;
            otherUnitScale = essiHeaderDetail?.CuttingOffset is > 0 and var kerf ? kerf : simulationProfile.SimulationCuttingOffset;
            if (otherUnitScale == 0)
            {
                otherUnitScale = UnitScale;
            }

            otherWidth = otherUnitScale;
            UpdateDefaultKerf(simulationProfile);
            if (MachineCodePreview.DataContext is SimulationMachineCodePreviewViewModel preview)
            {
                preview.Load(document.Name, document.Lines);
            }

            MachineCodePreview.CurrentLineIndex = 0;
            CreateTorchRig(rectangleF.Width, rectangleF.Height, essiHeaderDetail);
            torchPosition = new Point(0, rectangleF.Height);
        }

        private void InitializeSmoothness()
        {
            Dictionary<double, string> dictionary = new()
            {
                { 0.5, "200%" },
                { 1.0, "100%" },
                { 2.0, "50%" },
                { 2.5, "40%" },
                { 3.5, "25%" },
                { 5.0, "10%" }
            };
            Inspector.cmbSmoothnessFactor.ItemsSource = dictionary.Select(option =>
                new ComboBoxItem { Content = option.Value, Tag = option.Key }).ToArray();
            Inspector.cmbSmoothnessFactor.SelectedIndex = 1;
            lastSmoothnessFactor = 1.0;
        }

        private void TogglePlayPause()
        {
            if (timeline.Count == 0 || changingProgressWithPointer)
            {
                return;
            }

            if (playbackState == PlaybackState.Playing)
            {
                PausePlayback();
            }
            else if (playbackState == PlaybackState.Paused)
            {
                ResumePlayback();
            }
            else
            {
                SeekToTime(TimeSpan.Zero, resume: true);
            }
        }

        private void StopPlayback()
        {
            if (tracePoints != null)
            {
                ResetPlayback();
            }
        }

        private void ResetPlayback()
        {
            changingProgressWithPointer = false;
            SetPlaybackState(PlaybackState.Ready);
            RemovePlaybackClock();
            workspaceCompleted = false;
            ResetRenderedFrame(complete: false);
            UpdatePlaybackPosition();
        }

        private void FitToScreen()
        {
            RefitScene();
        }

        private void InitializeScene()
        {
            if (torchRig == null)
            {
                return;
            }
            LoadMaterialSettings();
            torchRig.Initialize(() =>
            {
                UpdateSceneMeshes();
                viewPort.ZoomExtents();
            });
            viewPort.RememberInitialPose();
            Rect bounds = SheetTopBounds;
            Vector3 lowerLeft = new((float)bounds.Left, (float)bounds.Top, SheetStrokeZ);
            Vector3 lowerRight = new((float)bounds.Right, lowerLeft.Y, lowerLeft.Z);
            Vector3 upperRight = new(lowerRight.X, (float)bounds.Bottom, lowerLeft.Z);
            Vector3 upperLeft = new(lowerLeft.X, upperRight.Y, lowerLeft.Z);
            sheetOutline.Points = [lowerLeft, lowerRight, lowerRight, upperRight, upperRight, upperLeft, upperLeft, lowerLeft];
            torchRig.CutHeight = cutHeight;
            torchRig.TravelHeight = travelHeight;
            Configuration configuration = simulationProfile;
            PlaybackControls.btnMute.IsChecked = preferences.IsMute;
            UpdateAudioVolume();
            if (essiHeaderDetail != null)
            {
                HeaderView.txtMetarialType.Text = string.IsNullOrWhiteSpace(essiHeaderDetail.MaterialName) ? "—" : essiHeaderDetail.MaterialName;
                HeaderView.txtAmperage.Text = string.IsNullOrWhiteSpace(essiHeaderDetail.MaterialType) ? "—" : essiHeaderDetail.MaterialType;
                if (essiHeaderDetail.SheetWidth.HasValue && essiHeaderDetail.SheetHeight.HasValue)
                {
                    double width = essiHeaderDetail.SheetWidth.Value;
                    double height = essiHeaderDetail.SheetHeight.Value;
                    HeaderView.txtSheetSize.Text = $"{width:0.##} × {height:0.##} {configuration.SimulationMeasurementUnit}";
                    ToolTip.SetTip(HeaderView.txtSheetSize, $"{FormatAlternateUnit(width)} × {FormatAlternateUnit(height, includeUnit: true)}");
                }
                double num = essiHeaderDetail.MaterialThickness.GetValueOrDefault();
                if (essiHeaderDetail.MaterialThickness.HasValue)
                {
                    HeaderView.txtSheetThicness.Text = $"{num:0.###} {configuration.SimulationMeasurementUnit}";
                    ToolTip.SetTip(HeaderView.txtSheetThicness, FormatAlternateUnit(num, includeUnit: true));
                }
                otherStart = essiHeaderDetail.OriginPoint;
            }
            InitializeProcessEffects();
            HeaderView.SheetMetadata.IsVisible = essiHeaderDetail?.SheetWidth.HasValue == true && essiHeaderDetail.SheetHeight.HasValue;
            HeaderView.ThicknessMetadata.IsVisible = essiHeaderDetail?.MaterialThickness.HasValue == true;
            HeaderView.MaterialMetadata.IsVisible = !string.IsNullOrWhiteSpace(essiHeaderDetail?.MaterialName);
            HeaderView.CurrentMetadata.IsVisible = !string.IsNullOrWhiteSpace(essiHeaderDetail?.MaterialType);
            HeaderView.HeaderMetadata.IsVisible = HeaderView.HeaderMetadata.Children.Any(item => item.IsVisible);
            viewPort.SizeChanged += (_, _) =>
            {
                RefitScene();
                RequestSceneFrame();
            };
            InitializeKerfOptions(configuration);
            InitializeSmoothness();
            torchRig.SetHome(torchRig.StartPosition());
            InitializeWorkspace();
        }

        private void InitializeKerfOptions(Configuration configuration)
        {
            List<string> options = [workspace.Resources["Real"]!.ToString()!];
            CommonEnums.EMeasurementUnit measurementUnit = configuration.SimulationMeasurementUnit;
            for (int i = 1; i < 6; i++)
            {
                options.Add(ShapeHelper.GetConvertedSimulationKerf(i, measurementUnit).ToString(CultureInfo.CurrentCulture));
            }
            Inspector.cmbSimulationKurf.ItemsSource = options;
            Inspector.cmbSimulationKurf.SelectedIndex = 0;
            SelectKerfOption(configuration);
        }

        private void SelectKerfOption(Configuration configuration)
        {
            ComboBox cmbSimulationKurf = Inspector.cmbSimulationKurf;
            if (configuration.SimulationKerf < 0.0)
            {
                cmbSimulationKurf.SelectedIndex = configuration.IsLaserMachine ? 3 : 0;
            }
            if (configuration.SimulationKerfIsReal)
            {
                cmbSimulationKurf.SelectedIndex = 0;
                return;
            }
            foreach (string item in cmbSimulationKurf.Items.Cast<string>())
            {
                if (item == configuration.SimulationKerf.ToString(CultureInfo.CurrentCulture))
                {
                    cmbSimulationKurf.SelectedItem = item;
                    break;
                }
            }
        }

        private void RefitScene()
        {
            if (torchRig != null && viewPort.ViewSize.Width > 30 && viewPort.ViewSize.Height > 30)
            {
                FitToSheet();
            }
        }

        private static void UpdateDefaultKerf(Configuration configuration)
        {
            if (configuration.IsLaserMachine && configuration.SimulationKerf < 0.0)
            {
                otherWidth = 3.0 * UnitScale;
            }
            else if (configuration.SimulationKerf > 0.0)
            {
                otherWidth = configuration.SimulationKerf;
            }
        }

        internal void HandleKeyDown(object? sender, Avalonia.Input.KeyEventArgs e)
        {
            if (!e.Handled && e.Key == Avalonia.Input.Key.Space && e.Source is not (
                Button or Avalonia.Controls.Primitives.SelectingItemsControl or ListBoxItem or
                DataGrid or DataGridCell or DataGridRow or TextBox or Slider))
            {
                TogglePlayPause();
                e.Handled = true;
            }
        }

        private void ApplyMute()
        {
            SynchronizeAudio();
            preferences.IsMute = PlaybackControls.btnMute.IsChecked == true;
            preferences.Save(simulationProfile.IsMute);
        }

        private static double DefaultPierceSeconds(string text)
        {
            double result = 0.0;
            switch (text.Trim().ToUpper(CultureInfo.CurrentCulture))
            {
                case "PLASMA":
                case "PLASMA 400AMP":
                case "PLASMA 460AMP":
                case "GRATING":
                    result = 0.3;
                    break;
                case "OXYGEN":
                    result = 2.0;
                    break;
                case "FIB210":
                case "FIB3000":
                    result = 0.1;
                    break;
                default:
                    break;
            }
            return result;
        }

        private void LoadMaterialSettings()
        {
            Configuration configuration = simulationProfile;
            double unitScale = configuration.SimulationMeasurementUnit == CommonEnums.EMeasurementUnit.INCH ? 1.0 / 25.4 : 1.0;
            otherCuttingSpeed = 3000.0 * unitScale;
            travelSpeed = 15000.0 * unitScale;
            markingSpeed = 6350.0 * unitScale;
            ConfigurePreviewCuttingSpeed();
            DataSet dataSet = MaterialMaster.FetchByMaterialID(configuration.MaterialId);
            if (dataSet == null || dataSet.Tables.Count == 0)
            {
                return;
            }
            DataSet otherDataSet = MaterialType.FetchByMaterialTypeID(configuration.MaterialTypeId);
            if (otherDataSet == null || otherDataSet.Tables.Count == 0)
            {
                return;
            }
            DataSet secondDataSet = MaterialThickness.FetchByMaterialThicknessID(configuration.MaterialThicknessId);
            if (secondDataSet != null && secondDataSet.Tables.Count != 0)
            {
                DataSet thirdDataSet = MachineMaster.FetchByMachineID(configuration.MachineId);
                string text = thirdDataSet.Tables[0].Rows[0]["MachineType"].ToString()!;
                DataRow dataRow = secondDataSet.Tables[0].Rows[0];
                double cuttingSpeed = dataRow["CuttingSpeed"].ToString().ConvertToDoubleSafe();
                if (cuttingSpeed > 0)
                {
                    otherCuttingSpeed = cuttingSpeed;
                }

                double piercingSeconds = dataRow["PeircingTime"].ToString().ConvertToDoubleSafe();
                pierceSeconds = piercingSeconds > 0 ? piercingSeconds : DefaultPierceSeconds(text);
                double thickness = dataRow["Thickness"].ToString().ConvertToDoubleSafe();
                travelHeight = dataRow["TorchPiercingHeight"].ToString().ConvertToDoubleSafe();
                cutHeight = dataRow["TorchCuttingHeight"].ToString().ConvertToDoubleSafe();
                double maximumCutHeight = 3.0 * UnitScale;
                if (cutHeight > maximumCutHeight)
                {
                    cutHeight = maximumCutHeight + (thickness / 2.0);
                }
                torchRig.CutHeight = cutHeight;
                torchRig.TravelHeight = travelHeight;
                ConfigurePreviewCuttingSpeed();
                UpdateDefaultKerf(configuration);
            }
        }

        private void ConfigurePreviewCuttingSpeed()
        {
            previewCuttingSpeed = otherCuttingSpeed;
            Inspector.txtCurrentCuttingSpeed.Text = previewCuttingSpeed.ToString(CultureInfo.CurrentCulture);
            Inspector.lblUnit.Content = workspace.Resources[simulationProfile.SimulationMeasurementUnit == CommonEnums.EMeasurementUnit.MM
                ? "SimMillimetresPerMinute" : "SimInchesPerMinute"];
        }

        private void CommitCuttingSpeed(bool apply)
        {
            if (apply)
            {
                ApplyPreviewCuttingSpeed();
            }
            else
            {
                Inspector.txtCurrentCuttingSpeed.Text = previewCuttingSpeed.ToString(CultureInfo.CurrentCulture);
            }
        }

        private void ApplyPreviewCuttingSpeed()
        {
            if (double.TryParse(Inspector.txtCurrentCuttingSpeed.Text, out double speed) && !double.IsInfinity(speed)
                && speed >= otherCuttingSpeed && speed != previewCuttingSpeed)
            {
                previewCuttingSpeed = speed;
                UpdatePlaybackSpeed();
            }
            Inspector.txtCurrentCuttingSpeed.Text = previewCuttingSpeed.ToString(CultureInfo.CurrentCulture);
        }

        private void UpdatePlaybackSpeed()
        {
            playbackClock.SetSpeed(PlaybackSpeed);
        }

        private void UpdateAudioVolume()
        {
            audioMixer.Volume = Inspector.sliderVolume.Value / 100.0;
        }

        private void ApplyTorchRotation()
        {
            string? xRotation = Inspector.txtXRotation.Text;
            string? zRotation = Inspector.txtZRotation.Text;
            torchTilt = double.Parse(string.IsNullOrWhiteSpace(xRotation) ? "0" : xRotation, CultureInfo.CurrentCulture);
            torchAzimuth = double.Parse(string.IsNullOrWhiteSpace(zRotation) ? "0" : zRotation, CultureInfo.CurrentCulture);
            DrawProcessEffects(new UnitPoint(torchPosition.X, torchPosition.Y), CurrentPlaybackTime);
            RequestSceneFrame();
        }

        private void ApplyKerf()
        {
            double simulationKerf = simulationProfile.SimulationKerf;
            bool simulationKerfIsReal = simulationProfile.SimulationKerfIsReal;
            bool flag = false;
            if (Inspector.cmbSmoothnessFactor.SelectedItem is ComboBoxItem { Tag: double num })
            {
                if (num != lastSmoothnessFactor)
                {
                    lastSmoothnessFactor = num;
                    flag = true;
                }
            }

            double cuttingOffset = simulationProfile.SimulationCuttingOffset;
            if (Inspector.cmbSimulationKurf.SelectedItem is not string kerfOption)
            {
                return;
            }
            bool hasCustomKerf = double.TryParse(kerfOption, out double result);
            simulationProfile.SimulationKerf = hasCustomKerf ? result : cuttingOffset;
            simulationProfile.SimulationKerfIsReal = !hasCustomKerf;
            if (flag || !simulationKerf.EqualsInPrecision4(simulationProfile.SimulationKerf) || simulationKerfIsReal != simulationProfile.SimulationKerfIsReal)
            {
                if (cuttingOffset == 0.0)
                {
                    cuttingOffset = UnitScale;
                }
                otherUnitScale = cuttingOffset;
                StopPlayback();
                otherWidth = cuttingOffset;
                UpdateDefaultKerf(simulationProfile);
                BuildPlaybackGeometry();
                RebuildPlannedTrace();
                BuildTimeline();
                PlaybackControls.PlaybackProgress.Maximum = Math.Max(1, jobDuration.TotalSeconds);
                UpdatePlaybackPosition();
            }
        }

        public void Dispose()
        {
            if (sceneClosed)
            {
                return;
            }

            sceneClosed = true;
            sceneTimer.Stop();
            workspaceTimer.Stop();
            workspace.ActualThemeVariantChanged -= RefreshScenePalette;
            SetPlaybackState(PlaybackState.Ready);
            RemovePlaybackClock();
            audioMixer.Dispose();
            viewPort.CameraChanged -= ViewportCameraChanged;
            viewPort.Dispose();
        }
    }

    internal sealed class SimulationPalette
    {
        private SceneMaterial cut;
        private SceneMaterial marking;
        private SceneMaterial openShape;
        private SceneMaterial piercing;

        internal SceneMaterial Sheet { get; private set; }

        internal static SceneColor OutlineFor(bool dark)
        {
            return dark ? SceneColor.FromRgb(149, 177, 208) : SceneColor.FromRgb(61, 83, 111);
        }

        internal SceneMaterial TraceFor(CommonEnums.EOperationMode? operation)
        {
            return operation switch
            {
                null => piercing,
                CommonEnums.EOperationMode.Marking => marking,
                CommonEnums.EOperationMode.OpenShape => openShape,
                CommonEnums.EOperationMode.Cutting or CommonEnums.EOperationMode.Loop or CommonEnums.EOperationMode.MicroJoint
                    or CommonEnums.EOperationMode.CommonCutConsider or CommonEnums.EOperationMode.CommoncutIgnore => cut,
                _ => cut
            };
        }

        internal void Update(bool dark)
        {
            // Use dedicated colors for the simulation. Emissive traces remain visible even under different lighting.
            Sheet = SceneMaterial.Emissive(dark ? SceneColor.FromRgb(53, 72, 94) : SceneColor.FromRgb(174, 192, 210));
            cut = SceneMaterial.Emissive(dark ? SceneColor.FromRgb(255, 221, 139) : SceneColor.FromRgb(101, 53, 0));
            marking = SceneMaterial.Emissive(dark ? SceneColor.FromRgb(138, 240, 206) : SceneColor.FromRgb(0, 75, 60));
            openShape = SceneMaterial.Emissive(dark ? SceneColor.FromRgb(168, 207, 255) : SceneColor.FromRgb(32, 54, 112));
            piercing = SceneMaterial.Emissive(dark ? SceneColor.FromRgb(255, 163, 166) : SceneColor.FromRgb(126, 21, 52));
        }
    }
}
