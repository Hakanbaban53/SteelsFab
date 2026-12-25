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
        internal enum NavigationMode
        {
            Normal,
            Next,
            Previous,
            Back
        }

        private enum PlaybackState { Ready, Playing, Paused }

        private TorchRig torchRig = null!;

        private double double_12;

        private double double_13;

        private double double_14;

        private double previewCuttingSpeed;

        private double double_16;

        private double double_17;

        private double double_18;

        private double double_19;

        private readonly DispatcherTimer sceneTimer = new() { Interval = TimeSpan.FromSeconds(1.0 / 60) };

        private bool sceneQueued;
        private bool sceneClosed;
        private readonly SimulationAudioMixer audioMixer;

        private UnitPoint unitPoint_0;

        private double double_20;

        private readonly SimulationDocument document;
        private EssiHeaderDetail? essiHeaderDetail_0;

        private RectangleF rectangleF_0;

        private static readonly Configuration configuration_0 = Configuration.LoadSimulationProfile();
        private readonly SimulationPlaybackPreferences preferences = SimulationPlaybackPreferences.Load(configuration_0.IsMute);


        private PlaybackState playbackState;

        private double double_25 = 1.0;

        private static double double_26 = 2.0;

        public double TorchScale { get; set; } = 210.09 * configuration_0.SimulationUnitScale;
        public double TorchBeamDiameter { get; set; } = .0045 * configuration_0.SimulationUnitScale;

        public static double UnitScale => configuration_0.SimulationUnitScale;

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
            Rect rect2 = new(viewPort.ViewSize);
            rect2 = rect2.Inflate(new Thickness(-Math.Min(86, rect2.Width * 0.07), -Math.Min(76, rect2.Height * 0.10)));
            bool result = false;
            if (rect.Left < rect2.Left)
            {
                result = true;
            }
            else if (rect.Right > rect2.Right)
            {
                result = true;
            }
            else if (rect.Top < rect2.Top)
            {
                result = true;
            }
            else if (rect.Bottom > rect2.Bottom)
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

        private void CreateTorchRig(double double_31, double double_32, EssiHeaderDetail? essiHeaderDetail_1)
        {
            double_12 = essiHeaderDetail_1?.MaterialThickness ?? (10.0 * UnitScale);
            torchRig = new TorchRig(viewPort, double_31, double_32, double_12, unitPoint_0, configuration_0);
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
            return new(name, contents, fallbackSheet: configuration_0.SimulationSheet);
        }

        private Rect SheetTopBounds => new(-rectangleF_0.Width / 2, -rectangleF_0.Height / 2, rectangleF_0.Width, rectangleF_0.Height);

        private double SheetTopZ => double_12 / 2;
        // A small lift separates coplanar strokes from the sheet in model space.
        // A fixed clip-space bias can put the outline in front of the torch.
        private float SheetStrokeZ => (float)(SheetTopZ + (.01 * UnitScale));

        private Vector SheetOrigin => new(-rectangleF_0.Width / 2, rectangleF_0.Height / 2);

        private void InitializeDocument()
        {
            essiHeaderDetail_0 = document.Job.Header;
            rectangleF_0 = document.Sheet;
            unitPoint_0 = essiHeaderDetail_0?.OriginPoint ?? default;
            double_25 = essiHeaderDetail_0?.CuttingOffset is > 0 and var kerf ? kerf : configuration_0.SimulationCuttingOffset;
            if (double_25 == 0)
            {
                double_25 = UnitScale;
            }

            double_26 = double_25;
            UpdateDefaultKerf(configuration_0);
            if (MachineCodePreview.DataContext is SimulationMachineCodePreviewViewModel preview)
            {
                preview.Load(document.Name, document.Lines);
            }

            MachineCodePreview.CurrentLineIndex = 0;
            CreateTorchRig(rectangleF_0.Width, rectangleF_0.Height, essiHeaderDetail_0);
            torchPosition = new Point(0, rectangleF_0.Height);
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
            double_20 = 1.0;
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
            torchRig.CutHeight = double_14;
            torchRig.TravelHeight = double_13;
            Configuration configuration = configuration_0;
            PlaybackControls.btnMute.IsChecked = preferences.IsMute;
            UpdateAudioVolume();
            if (essiHeaderDetail_0 != null)
            {
                HeaderView.txtMetarialType.Text = string.IsNullOrWhiteSpace(essiHeaderDetail_0.MaterialName) ? "—" : essiHeaderDetail_0.MaterialName;
                HeaderView.txtAmperage.Text = string.IsNullOrWhiteSpace(essiHeaderDetail_0.MaterialType) ? "—" : essiHeaderDetail_0.MaterialType;
                if (essiHeaderDetail_0.SheetWidth.HasValue && essiHeaderDetail_0.SheetHeight.HasValue)
                {
                    double width = essiHeaderDetail_0.SheetWidth.Value;
                    double height = essiHeaderDetail_0.SheetHeight.Value;
                    HeaderView.txtSheetSize.Text = $"{width:0.##} × {height:0.##} {configuration.SimulationMeasurementUnit}";
                    ToolTip.SetTip(HeaderView.txtSheetSize, $"{FormatAlternateUnit(width)} × {FormatAlternateUnit(height, includeUnit: true)}");
                }
                double num = essiHeaderDetail_0.MaterialThickness.GetValueOrDefault();
                if (essiHeaderDetail_0.MaterialThickness.HasValue)
                {
                    HeaderView.txtSheetThicness.Text = $"{num:0.###} {configuration.SimulationMeasurementUnit}";
                    ToolTip.SetTip(HeaderView.txtSheetThicness, FormatAlternateUnit(num, includeUnit: true));
                }
                unitPoint_0 = essiHeaderDetail_0.OriginPoint;
            }
            InitializeProcessEffects();
            HeaderView.SheetMetadata.IsVisible = essiHeaderDetail_0?.SheetWidth.HasValue == true && essiHeaderDetail_0.SheetHeight.HasValue;
            HeaderView.ThicknessMetadata.IsVisible = essiHeaderDetail_0?.MaterialThickness.HasValue == true;
            HeaderView.MaterialMetadata.IsVisible = !string.IsNullOrWhiteSpace(essiHeaderDetail_0?.MaterialName);
            HeaderView.CurrentMetadata.IsVisible = !string.IsNullOrWhiteSpace(essiHeaderDetail_0?.MaterialType);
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

        private void InitializeKerfOptions(Configuration configuration_1)
        {
            List<string> options = [workspace.Resources["Real"]!.ToString()!];
            CommonEnums.EMeasurementUnit measurementUnit = configuration_1.SimulationMeasurementUnit;
            for (int i = 1; i < 6; i++)
            {
                options.Add(ShapeHelper.GetConvertedSimulationKerf(i, measurementUnit).ToString(CultureInfo.CurrentCulture));
            }
            Inspector.cmbSimulationKurf.ItemsSource = options;
            Inspector.cmbSimulationKurf.SelectedIndex = 0;
            SelectKerfOption(configuration_1);
        }

        private void SelectKerfOption(Configuration configuration_1)
        {
            ComboBox cmbSimulationKurf = Inspector.cmbSimulationKurf;
            if (configuration_1.SimulationKerf < 0.0)
            {
                cmbSimulationKurf.SelectedIndex = configuration_1.IsLaserMachine ? 3 : 0;
            }
            if (configuration_1.SimulationKerfIsReal)
            {
                cmbSimulationKurf.SelectedIndex = 0;
                return;
            }
            foreach (string item in cmbSimulationKurf.Items.Cast<string>())
            {
                if (item == configuration_1.SimulationKerf.ToString(CultureInfo.CurrentCulture))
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

        private static void UpdateDefaultKerf(Configuration configuration_1)
        {
            if (configuration_1.IsLaserMachine && configuration_1.SimulationKerf < 0.0)
            {
                double_26 = 3.0 * UnitScale;
            }
            else if (configuration_1.SimulationKerf > 0.0)
            {
                double_26 = configuration_1.SimulationKerf;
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
            preferences.Save(configuration_0.IsMute);
        }

        private static double DefaultPierceSeconds(string string_1)
        {
            double result = 0.0;
            switch (string_1.Trim().ToUpper(CultureInfo.CurrentCulture))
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
            Configuration configuration = configuration_0;
            double unitScale = configuration.SimulationMeasurementUnit == CommonEnums.EMeasurementUnit.INCH ? 1.0 / 25.4 : 1.0;
            double_16 = 3000.0 * unitScale;
            double_18 = 15000.0 * unitScale;
            double_19 = 6350.0 * unitScale;
            ConfigurePreviewCuttingSpeed();
            DataSet dataSet = MaterialMaster.FetchByMaterialID(configuration.MaterialId);
            if (dataSet == null || dataSet.Tables.Count == 0)
            {
                return;
            }
            DataSet dataSet2 = MaterialType.FetchByMaterialTypeID(configuration.MaterialTypeId);
            if (dataSet2 == null || dataSet2.Tables.Count == 0)
            {
                return;
            }
            DataSet dataSet3 = MaterialThickness.FetchByMaterialThicknessID(configuration.MaterialThicknessId);
            if (dataSet3 != null && dataSet3.Tables.Count != 0)
            {
                DataSet dataSet4 = MachineMaster.FetchByMachineID(configuration.MachineId);
                string string_ = dataSet4.Tables[0].Rows[0]["MachineType"].ToString()!;
                DataRow dataRow = dataSet3.Tables[0].Rows[0];
                double cuttingSpeed = dataRow["CuttingSpeed"].ToString().ConvertToDoubleSafe();
                if (cuttingSpeed > 0)
                {
                    double_16 = cuttingSpeed;
                }

                double piercingSeconds = dataRow["PeircingTime"].ToString().ConvertToDoubleSafe();
                double_17 = piercingSeconds > 0 ? piercingSeconds : DefaultPierceSeconds(string_);
                double num2 = dataRow["Thickness"].ToString().ConvertToDoubleSafe();
                double_13 = dataRow["TorchPiercingHeight"].ToString().ConvertToDoubleSafe();
                double_14 = dataRow["TorchCuttingHeight"].ToString().ConvertToDoubleSafe();
                double num3 = 3.0 * UnitScale;
                if (double_14 > num3)
                {
                    double_14 = num3 + (num2 / 2.0);
                }
                torchRig.CutHeight = double_14;
                torchRig.TravelHeight = double_13;
                ConfigurePreviewCuttingSpeed();
                UpdateDefaultKerf(configuration);
            }
        }

        private void ConfigurePreviewCuttingSpeed()
        {
            previewCuttingSpeed = double_16;
            Inspector.txtCurrentCuttingSpeed.Text = previewCuttingSpeed.ToString(CultureInfo.CurrentCulture);
            Inspector.lblUnit.Content = workspace.Resources[configuration_0.SimulationMeasurementUnit == CommonEnums.EMeasurementUnit.MM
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
                && speed >= double_16 && speed != previewCuttingSpeed)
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
            double simulationKerf = configuration_0.SimulationKerf;
            bool simulationKerfIsReal = configuration_0.SimulationKerfIsReal;
            bool flag = false;
            if (Inspector.cmbSmoothnessFactor.SelectedItem is ComboBoxItem { Tag: double num })
            {
                if (num != double_20)
                {
                    double_20 = num;
                    flag = true;
                }
            }

            double num2 = configuration_0.SimulationCuttingOffset;
            if (Inspector.cmbSimulationKurf.SelectedItem is not string kerfOption)
            {
                return;
            }
            bool flag2 = double.TryParse(kerfOption, out double result);
            configuration_0.SimulationKerf = flag2 ? result : num2;
            configuration_0.SimulationKerfIsReal = !flag2;
            if (flag || !simulationKerf.EqualsInPrecision4(configuration_0.SimulationKerf) || simulationKerfIsReal != configuration_0.SimulationKerfIsReal)
            {
                if (num2 == 0.0)
                {
                    num2 = UnitScale;
                }
                double_25 = num2;
                StopPlayback();
                double_26 = num2;
                UpdateDefaultKerf(configuration_0);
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
