using System;
using System.Drawing;
using System.Windows.Forms;
using SteelsCAM.Appearance;
using static SteelsCAM.Pipe.PipeEditorText;

namespace SteelsCAM.Pipe;

internal sealed class PipeEditorPanels : Panel
{
    private const int TabletWidth = 730;
    private const int DesktopWidth = 1240;
    private readonly Panel dimensions;
    private readonly PipeAvaloniaHost modelHost;
    private readonly PipeDevelopmentPane development;
    private readonly PipeAvaloniaHost developmentHost;
    private readonly FlowLayoutPanel navigation;
    private readonly ThemedFormsButton dimensionsButton;
    private readonly ThemedFormsButton modelButton;
    private readonly ThemedFormsButton developmentButton;
    private bool showDimensions = true;
    private bool showModel = true;

    internal PipeEditorPanels(Control parameters, PipeModelPane model, PipeDevelopmentPane development)
    {
        modelHost = new PipeAvaloniaHost(model) { Name = "PipeModelHost", TabIndex = 2 };
        this.development = development;
        developmentHost = new PipeAvaloniaHost(development) { Name = "PipeDevelopmentHost", TabIndex = 3 };
        Name = "PipeEditorPanels";
        SetStyle(ControlStyles.OptimizedDoubleBuffer, true);

        dimensions = new Panel { AutoScroll = true, Name = "PipeDimensions", Padding = new Padding(0, 0, 0, 3) };
        parameters.Dock = DockStyle.Top;
        FormsControlStyle.ClipRoundedCorners(parameters, 7);
        dimensions.Controls.Add(parameters);
        dimensions.TabIndex = 1;

        navigation = PipeEditorLayout.Toolbar();
        navigation.Name = "PipeViewSelector";
        navigation.Dock = DockStyle.None;
        navigation.AutoSize = false;
        navigation.WrapContents = false;
        dimensionsButton = ModeButton("ShowPipeDimensions", PipeText("Dimensions"), () => showDimensions = true);
        modelButton = ModeButton("ShowPipeAssembly", PipeText("3DAssembly"), () => { showDimensions = false; showModel = true; });
        developmentButton = ModeButton("ShowPipeDevelopment", PipeText("2DPattern"), () => { showDimensions = false; showModel = false; });
        navigation.Controls.AddRange(new Control[] { dimensionsButton, modelButton, developmentButton });
        Controls.AddRange(new Control[] { navigation, dimensions, modelHost, developmentHost });
        SizeChanged += (_, _) => Reflow();
        DpiChangedAfterParent += (_, _) => Reflow();
        Reflow();
    }

    private ThemedFormsButton ModeButton(string name, string title, Action select)
    {
        var button = PipeEditorLayout.Button(title, (_, _) =>
        {
            select();
            Reflow();
        });
        button.Name = name;
        button.Padding = new Padding(8, 3, 8, 3);
        return button;
    }

    internal bool IsOutdated => development.IsOutdated;

    internal event Action<bool> DraftStateChanged
    {
        add => development.DraftStateChanged += value;
        remove => development.DraftStateChanged -= value;
    }

    internal void ApplyPalette()
    {
        BackColor = navigation.BackColor = dimensions.BackColor = PipeAppearance.Canvas;
        Invalidate(true);
    }

    private void Reflow()
    {
        int Scale(int value) => FormsControlStyle.Scale(this, value);
        bool narrow = Width < Scale(TabletWidth);
        bool wide = Width >= Scale(DesktopWidth);
        int gutter = Scale(narrow ? 8 : 12);
        int innerWidth = Math.Max(0, Width - 2 * gutter);
        int sidebarWidth = narrow ? innerWidth : Math.Max(Scale(310), Math.Min(Scale(368), innerWidth * 28 / 100));
        int previewsX = narrow ? gutter : sidebarWidth + 2 * gutter;
        int previewsWidth = Math.Max(0, Width - previewsX - gutter);
        int modelWidth = wide ? Math.Max(0, (previewsWidth - gutter) / 2) : previewsWidth;

        SuspendLayout();
        try
        {
            dimensionsButton.Visible = narrow;
            navigation.Visible = !wide;
            navigation.WrapContents = true;
            int navHeight = wide ? 0 : Math.Max(Scale(44), navigation.GetPreferredSize(new Size(previewsWidth, 0)).Height);
            int viewTop = gutter + navHeight;
            int viewHeight = Math.Max(0, Height - viewTop - gutter);
            int dimensionsTop = narrow ? viewTop : gutter;

            navigation.Bounds = new Rectangle(previewsX, gutter, previewsWidth, navHeight);
            dimensions.Bounds = new Rectangle(gutter, dimensionsTop, sidebarWidth, Math.Max(0, Height - dimensionsTop - gutter));
            modelHost.Bounds = new Rectangle(previewsX, viewTop, modelWidth, viewHeight);
            developmentHost.Bounds = wide
                ? new Rectangle(previewsX + modelWidth + gutter, viewTop, Math.Max(0, previewsWidth - modelWidth - gutter), viewHeight)
                : modelHost.Bounds;
            dimensions.Visible = !narrow || showDimensions;
            modelHost.Visible = wide || ((!narrow || !showDimensions) && showModel);
            developmentHost.Visible = wide || ((!narrow || !showDimensions) && !showModel);
            SetActive(dimensionsButton, narrow && showDimensions);
            SetActive(modelButton, (!narrow || !showDimensions) && showModel);
            SetActive(developmentButton, (!narrow || !showDimensions) && !showModel);
        }
        finally
        {
            ResumeLayout();
        }
    }

    private static void SetActive(ThemedFormsButton button, bool active)
    {
        if (button.Primary != active)
        {
            button.Primary = active;
            button.Invalidate();
        }
    }
}
