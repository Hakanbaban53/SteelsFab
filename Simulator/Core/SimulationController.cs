using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Threading;
using SteelsCAM.CadCam;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.DrawingDialogs;
using SteelsCAM.Data;
using SteelsCAM.DrawingGeometry;
using SteelsCAM.CadCam.Scene3D;
using SceneColor = Avalonia.Media.Color;
using Vector3 = System.Numerics.Vector3;

namespace SteelsCAM.Simulator
{
    internal partial class SimulationController : IDisposable
    {
        internal enum NavigationMode
        {
            Normal,
            Next,
            Previous,
            Back
        }

        private enum PlaybackState { Ready, Playing, Paused }

        private Class59 class59_0;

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
        private ESSIImportExport.EssiHeaderDetail essiHeaderDetail_0;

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
                inspector.txtZRotation.Text = value.ToString();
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
                inspector.txtXRotation.Text = value.ToString();
            }
        }

        private void viewPort_CameraChanged(object sender, EventArgs e)
        {
            class59_0?.method_9(viewPort.Pose);
            RequestSceneFrame();
        }

        private void method_4()
        {
            viewPort.ZoomExtents();
            bool flag = method_5();
            double num = 0.05;
            if (!flag)
            {
                for (int attempt = 0; attempt < 48 && !flag; attempt++)
                {
                    viewPort.Zoom(0.0 - num);
                    if (flag = method_5())
                    {
                        viewPort.Zoom(num);
                    }
                }
                return;
            }
            for (int attempt = 0; attempt < 48 && flag; attempt++)
            {
                viewPort.Zoom(num);
                if (!(flag = method_5()))
                {
                    viewPort.Zoom(0.0 - num);
                }
            }
        }

        private bool method_5()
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
            if (!projection.IsValid || class59_0?.SheetMesh is not { } sheet)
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

        private void method_6(double double_31, double double_32, ESSIImportExport.EssiHeaderDetail essiHeaderDetail_1)
        {
            double_12 = essiHeaderDetail_1?.MaterialThickness ?? (10.0 * UnitScale);
            class59_0 = new Class59(viewPort, double_31, double_32, double_12, unitPoint_0, configuration_0);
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
            viewPort.CameraChanged += viewPort_CameraChanged;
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

        private void RefreshScenePalette(object sender, EventArgs args)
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
            method_76(configuration_0);
            if (MachineCodePreview.DataContext is SimulationMachineCodePreviewViewModel preview)
            {
                preview.Load(document.Name, document.Lines);
            }

            MachineCodePreview.CurrentLineIndex = 0;
            method_6(rectangleF_0.Width, rectangleF_0.Height, essiHeaderDetail_0);
            torchPosition = new Point(0, rectangleF_0.Height);
        }

        private void method_63()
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
            inspector.cmbSmoothnessFactor.ItemsSource = dictionary.Select(option =>
                new ComboBoxItem { Content = option.Value, Tag = option.Key }).ToArray();
            inspector.cmbSmoothnessFactor.SelectedIndex = 1;
            double_20 = 1.0;
        }

        private void btnPlayPause_Click()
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

        private void btnStop_Click()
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

        internal void Stop()
        {
            sceneClosed = true;
            sceneTimer.Stop();
            workspaceTimer.Stop();
            workspace.ActualThemeVariantChanged -= RefreshScenePalette;
            SetPlaybackState(PlaybackState.Ready);
            RemovePlaybackClock();
            audioMixer.Dispose();
            viewPort.Dispose();
        }

        private void btnFitToScreen_Click()
        {
            method_75();
        }

        private void InitializeScene()
        {
            if (class59_0 == null)
            {
                return;
            }
            method_80();
            class59_0.method_0(() =>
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
            class59_0.Double_1 = double_14;
            class59_0.Double_2 = double_13;
            Configuration configuration = configuration_0;
            playbackControls.btnMute.IsChecked = preferences.IsMute;
            UpdateAudioVolume();
            if (essiHeaderDetail_0 != null)
            {
                simulationHeader.txtMetarialType.Text = string.IsNullOrWhiteSpace(essiHeaderDetail_0.MaterialName) ? "—" : essiHeaderDetail_0.MaterialName;
                simulationHeader.txtAmperage.Text = string.IsNullOrWhiteSpace(essiHeaderDetail_0.MaterialType) ? "—" : essiHeaderDetail_0.MaterialType;
                if (essiHeaderDetail_0.SheetWidth.HasValue && essiHeaderDetail_0.SheetHeight.HasValue)
                {
                    double width = essiHeaderDetail_0.SheetWidth.Value;
                    double height = essiHeaderDetail_0.SheetHeight.Value;
                    simulationHeader.txtSheetSize.Text = $"{width:0.##} × {height:0.##} {configuration.SimulationMeasurementUnit}";
                    ToolTip.SetTip(simulationHeader.txtSheetSize, $"{FormatAlternateUnit(width)} × {FormatAlternateUnit(height, includeUnit: true)}");
                }
                double num = essiHeaderDetail_0.MaterialThickness.GetValueOrDefault();
                if (essiHeaderDetail_0.MaterialThickness.HasValue)
                {
                    simulationHeader.txtSheetThicness.Text = $"{num:0.###} {configuration.SimulationMeasurementUnit}";
                    ToolTip.SetTip(simulationHeader.txtSheetThicness, FormatAlternateUnit(num, includeUnit: true));
                }
                unitPoint_0 = essiHeaderDetail_0.OriginPoint;
            }
            InitializeProcessEffects();
            simulationHeader.SheetMetadata.IsVisible = essiHeaderDetail_0?.SheetWidth.HasValue == true && essiHeaderDetail_0.SheetHeight.HasValue;
            simulationHeader.ThicknessMetadata.IsVisible = essiHeaderDetail_0?.MaterialThickness.HasValue == true;
            simulationHeader.MaterialMetadata.IsVisible = !string.IsNullOrWhiteSpace(essiHeaderDetail_0?.MaterialName);
            simulationHeader.CurrentMetadata.IsVisible = !string.IsNullOrWhiteSpace(essiHeaderDetail_0?.MaterialType);
            simulationHeader.HeaderMetadata.IsVisible = simulationHeader.HeaderMetadata.Children.Any(item => item.IsVisible);
            viewPort.SizeChanged += (_, _) =>
            {
                method_75();
                RequestSceneFrame();
            };
            method_72(configuration);
            method_63();
            class59_0.method_6(class59_0.method_7());
            InitializeWorkspace();
        }

        private void method_72(Configuration configuration_1)
        {
            List<string> options = [workspace.Resources["Real"].ToString()];
            CommonEnums.eMeasurementUnit measurementUnit = configuration_1.SimulationMeasurementUnit;
            for (int i = 1; i < 6; i++)
            {
                options.Add(ShapeHelper.GetConvertedSimulationKerf(i, measurementUnit).ToString());
            }
            inspector.cmbSimulationKurf.ItemsSource = options;
            inspector.cmbSimulationKurf.SelectedIndex = 0;
            method_73(configuration_1);
        }

        private void method_73(Configuration configuration_1)
        {
            ComboBox cmbSimulationKurf = inspector.cmbSimulationKurf;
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
                if (item == configuration_1.SimulationKerf.ToString())
                {
                    cmbSimulationKurf.SelectedItem = item;
                    break;
                }
            }
        }

        private void method_75()
        {
            if (class59_0 != null && viewPort.ViewSize.Width > 30 && viewPort.ViewSize.Height > 30)
            {
                method_4();
            }
        }

        private static void method_76(Configuration configuration_1)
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

        internal void HandleKeyDown(object sender, Avalonia.Input.KeyEventArgs e)
        {
            if (!e.Handled && e.Key == Avalonia.Input.Key.Space && e.Source is not (
                Button or Avalonia.Controls.Primitives.SelectingItemsControl or ListBoxItem or
                DataGrid or DataGridCell or DataGridRow or TextBox or Slider))
            {
                btnPlayPause_Click();
                e.Handled = true;
            }
        }

        private void btnMute_Unchecked()
        {
            SynchronizeAudio();
            preferences.IsMute = playbackControls.btnMute.IsChecked == true;
            preferences.Save(configuration_0.IsMute);
        }

        private static double smethod_24(string string_1)
        {
            double result = 0.0;
            switch (string_1.Trim().ToUpper(System.Globalization.CultureInfo.CurrentCulture))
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
            }
            return result;
        }

        private void method_80()
        {
            Configuration configuration = configuration_0;
            double unitScale = configuration.SimulationMeasurementUnit == CommonEnums.eMeasurementUnit.INCH ? 1.0 / 25.4 : 1.0;
            double_16 = 3000.0 * unitScale;
            double_18 = 15000.0 * unitScale;
            double_19 = 6350.0 * unitScale;
            ConfigurePreviewCuttingSpeed();
            DataSet dataSet = new MaterialMaster().FetchByMaterialID(configuration.MaterialId);
            if (dataSet == null || dataSet.Tables.Count == 0)
            {
                return;
            }
            DataSet dataSet2 = new MaterialType().FetchByMaterialTypeID(configuration.MaterialTypeId);
            if (dataSet2 == null || dataSet2.Tables.Count == 0)
            {
                return;
            }
            DataSet dataSet3 = new MaterialThickness().FetchByMaterialThicknessID(configuration.MaterialThicknessId);
            if (dataSet3 != null && dataSet3.Tables.Count != 0)
            {
                DataSet dataSet4 = new MachineMaster().FetchByMachineID(configuration.MachineId);
                string string_ = dataSet4.Tables[0].Rows[0]["MachineType"].ToString();
                DataRow dataRow = dataSet3.Tables[0].Rows[0];
                double cuttingSpeed = dataRow["CuttingSpeed"].ToString().ConvertToDoubleSafe();
                if (cuttingSpeed > 0)
                {
                    double_16 = cuttingSpeed;
                }

                double piercingSeconds = dataRow["PeircingTime"].ToString().ConvertToDoubleSafe();
                double_17 = piercingSeconds > 0 ? piercingSeconds : smethod_24(string_);
                double num2 = dataRow["Thickness"].ToString().ConvertToDoubleSafe();
                double_13 = dataRow["TorchPiercingHeight"].ToString().ConvertToDoubleSafe();
                double_14 = dataRow["TorchCuttingHeight"].ToString().ConvertToDoubleSafe();
                double num3 = 3.0 * UnitScale;
                if (double_14 > num3)
                {
                    double_14 = num3 + (num2 / 2.0);
                }
                class59_0.Double_1 = double_14;
                class59_0.Double_2 = double_13;
                ConfigurePreviewCuttingSpeed();
                method_76(configuration);
            }
        }

        private void ConfigurePreviewCuttingSpeed()
        {
            previewCuttingSpeed = double_16;
            inspector.txtCurrentCuttingSpeed.Text = previewCuttingSpeed.ToString();
            inspector.lblUnit.Content = workspace.Resources[configuration_0.SimulationMeasurementUnit == CommonEnums.eMeasurementUnit.MM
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
                inspector.txtCurrentCuttingSpeed.Text = previewCuttingSpeed.ToString();
            }
        }

        private void ApplyPreviewCuttingSpeed()
        {
            if (double.TryParse(inspector.txtCurrentCuttingSpeed.Text, out double speed) && !double.IsInfinity(speed)
                && speed >= double_16 && speed != previewCuttingSpeed)
            {
                previewCuttingSpeed = speed;
                UpdatePlaybackSpeed();
            }
            inspector.txtCurrentCuttingSpeed.Text = previewCuttingSpeed.ToString();
        }

        private void UpdatePlaybackSpeed()
        {
            playbackClock.SetSpeed(PlaybackSpeed);
        }

        private void UpdateAudioVolume()
        {
            audioMixer.Volume = inspector.sliderVolume.Value / 100.0;
        }

        private void btnChangeTorchRotation_Click()
        {
            string xRotation = inspector.txtXRotation.Text;
            string zRotation = inspector.txtZRotation.Text;
            torchTilt = double.Parse(string.IsNullOrWhiteSpace(xRotation) ? "0" : xRotation);
            torchAzimuth = double.Parse(string.IsNullOrWhiteSpace(zRotation) ? "0" : zRotation);
            DrawProcessEffects(new UnitPoint(torchPosition.X, torchPosition.Y), CurrentPlaybackTime);
            RequestSceneFrame();
        }

        private void btnApplyKerf_Click()
        {
            double simulationKerf = configuration_0.SimulationKerf;
            bool simulationKerfIsReal = configuration_0.SimulationKerfIsReal;
            bool flag = false;
            if (inspector.cmbSmoothnessFactor.SelectedItem is ComboBoxItem { Tag: double num })
            {
                if (num != double_20)
                {
                    double_20 = num;
                    flag = true;
                }
            }

            double num2 = configuration_0.SimulationCuttingOffset;
            if (inspector.cmbSimulationKurf.SelectedItem is not string kerfOption)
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
                btnStop_Click();
                double_26 = num2;
                method_76(configuration_0);
                BuildPlaybackGeometry();
                RebuildPlannedTrace();
                BuildTimeline();
                playbackControls.PlaybackProgress.Maximum = Math.Max(1, jobDuration.TotalSeconds);
                UpdatePlaybackPosition();
            }
        }

        public void Dispose()
        {
            throw new NotImplementedException();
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

        internal SceneMaterial TraceFor(CommonEnums.eOperationMode? operation)
        {
            return operation switch
            {
                null => piercing,
                CommonEnums.eOperationMode.Marking => marking,
                CommonEnums.eOperationMode.OpenShape => openShape,
                CommonEnums.eOperationMode.Cutting => throw new NotImplementedException(),
                CommonEnums.eOperationMode.Loop => throw new NotImplementedException(),
                CommonEnums.eOperationMode.MicroJoint => throw new NotImplementedException(),
                CommonEnums.eOperationMode.CommonCutConsider => throw new NotImplementedException(),
                CommonEnums.eOperationMode.CommoncutIgnore => throw new NotImplementedException(),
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
