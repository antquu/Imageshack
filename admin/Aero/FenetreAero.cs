// ImageShack by antquu (github.com/antquu)
// SPDX-License-Identifier: GPL-3.0-or-later

using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shell;

namespace ImageShackAdmin.Aero;

// A window drawn like Windows 7 Aero: blurred glass frame, rounded corners, glass
// caption buttons. The look itself is in Themes/Generic.xaml.
//
// How it is built on Windows 11:
// - the window is layered (AllowsTransparency) so every pixel can be see-through;
// - SetWindowCompositionAttribute blurs what is behind it, like DWM did on Windows 7;
// - DWM rounds its corners (DWMWA_WINDOW_CORNER_PREFERENCE), anti-aliased, which also
//   clips the blur: a window region or a blur region is ignored for layered windows;
// - there is no shadow: drawn in a second window behind this one, it lagged a frame
//   behind while the window was dragged.
// (A normal, non-layered window was tried too: on Windows 11 its glass is filled with
// a solid color instead of the blurred desktop.)
// Windows 10 has no rounded windows: the corners stay square there.
public class FenetreAero : Window
{
    // DWMWCP_ROUND cuts 8 px on all four corners; the frame is drawn with the same radius
    public const double RayonHaut = 8;
    public const double RayonBas = 8;

    static FenetreAero()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(FenetreAero), new FrameworkPropertyMetadata(typeof(FenetreAero)));
    }

    public static readonly DependencyProperty HauteurVerreProperty = DependencyProperty.Register(
        nameof(HauteurVerre), typeof(double), typeof(FenetreAero), new PropertyMetadata(30.0, (d, _) => ((FenetreAero)d).MajChrome()));

    // Height of the glass at the top (title bar plus any toolbar drawn on the glass):
    // the whole strip drags the window, like in Explorer
    public double HauteurVerre
    {
        get => (double)GetValue(HauteurVerreProperty);
        set => SetValue(HauteurVerreProperty, value);
    }

    public static readonly DependencyProperty AfficherAgrandirProperty = DependencyProperty.Register(
        nameof(AfficherAgrandir), typeof(bool), typeof(FenetreAero), new PropertyMetadata(true));

    public bool AfficherAgrandir
    {
        get => (bool)GetValue(AfficherAgrandirProperty);
        set => SetValue(AfficherAgrandirProperty, value);
    }

    private IntPtr hwnd;
    private FrameworkElement? racine;
    private bool fermetureAnimee;
    private bool ouvert;

    public FenetreAero()
    {
        WindowStyle = WindowStyle.None;
        AllowsTransparency = true;
        Background = Brushes.Transparent;
        UseLayoutRounding = true;
        SnapsToDevicePixels = true;
        TextOptions.SetTextFormattingMode(this, TextFormattingMode.Display);
        Opacity = 0; // faded in by the opening animation
        MajChrome();

        CommandBindings.Add(new CommandBinding(SystemCommands.MinimizeWindowCommand, (_, _) => Animer(false, 0.9, () =>
        {
            SystemCommands.MinimizeWindow(this);
            Reinitialiser();
        })));
        CommandBindings.Add(new CommandBinding(SystemCommands.MaximizeWindowCommand, (_, _) => SystemCommands.MaximizeWindow(this)));
        CommandBindings.Add(new CommandBinding(SystemCommands.RestoreWindowCommand, (_, _) => SystemCommands.RestoreWindow(this)));
        CommandBindings.Add(new CommandBinding(SystemCommands.CloseWindowCommand, (_, _) => Close()));

        SourceInitialized += (_, _) =>
        {
            hwnd = new WindowInteropHelper(this).Handle;
            HwndSource.FromHwnd(hwnd).AddHook(Crochet);
            Dwm.Definir(hwnd, Dwm.DWMWA_WINDOW_CORNER_PREFERENCE, 2 /* DWMWCP_ROUND */);
            Dwm.Definir(hwnd, Dwm.DWMWA_BORDER_COLOR, unchecked((int)0xFFFFFFFE) /* no Windows 11 border */);
            Natif.Flou(hwnd);
        };
        StateChanged += (_, _) =>
        {
            MajChrome();
            // Back from the taskbar: the window grows back in, like Windows 7
            if (WindowState != WindowState.Minimized && etatPrecedent == WindowState.Minimized) Animer(true, 0.9);
            etatPrecedent = WindowState;
        };
    }

    private WindowState etatPrecedent = WindowState.Normal;

    // ---------- Open, close and minimize animations ----------
    // Windows 7 zoomed and faded windows in and out. DWM does not animate layered
    // windows, so the same short animation is played here.
    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        racine = GetTemplateChild("Cadre") as FrameworkElement;
        if (racine != null)
        {
            racine.RenderTransformOrigin = new Point(0.5, 0.5);
            racine.RenderTransform = new ScaleTransform(ouvert ? 1 : 0.94, ouvert ? 1 : 0.94);
        }
    }

    protected override void OnContentRendered(EventArgs e)
    {
        base.OnContentRendered(e);
        if (ouvert) return;
        ouvert = true;
        Animer(true, 0.94);
    }

    protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
    {
        base.OnClosing(e);
        if (e.Cancel || fermetureAnimee || !ouvert || WindowState == WindowState.Minimized) return;
        // The close is played first, then done for real. A dialog keeps its result.
        e.Cancel = true;
        bool? resultat = EstDialogue ? DialogResultSiDialogue() : null;
        Animer(false, 0.94, () =>
        {
            fermetureAnimee = true;
            if (resultat != null) DialogResult = resultat;
            else Close();
        });
    }

    private bool EstDialogue => System.Windows.Interop.ComponentDispatcher.IsThreadModal && Owner != null;

    private bool? DialogResultSiDialogue()
    {
        try { return DialogResult; } catch (InvalidOperationException) { return null; }
    }

    private void Animer(bool apparition, double echelle, Action? ensuite = null)
    {
        var duree = TimeSpan.FromMilliseconds(apparition ? 190 : 150);
        var courbe = new CubicEase { EasingMode = apparition ? EasingMode.EaseOut : EasingMode.EaseIn };
        DoubleAnimation Anim(double de, double a) => new(de, a, duree) { EasingFunction = courbe };
        var fondu = Anim(apparition ? 0 : 1, apparition ? 1 : 0);
        // Smooth on fast screens: WPF limits animations to 60 frames a second otherwise
        Timeline.SetDesiredFrameRate(fondu, 240);
        if (ensuite != null) fondu.Completed += (_, _) => ensuite();
        BeginAnimation(OpacityProperty, fondu);
        if (racine?.RenderTransform is ScaleTransform zoom)
        {
            var taille = Anim(apparition ? echelle : 1, apparition ? 1 : echelle);
            Timeline.SetDesiredFrameRate(taille, 240);
            zoom.BeginAnimation(ScaleTransform.ScaleXProperty, taille);
            zoom.BeginAnimation(ScaleTransform.ScaleYProperty, taille);
        }
    }

    private void Reinitialiser()
    {
        BeginAnimation(OpacityProperty, null);
        Opacity = 1;
        if (racine?.RenderTransform is ScaleTransform zoom)
        {
            zoom.BeginAnimation(ScaleTransform.ScaleXProperty, null);
            zoom.BeginAnimation(ScaleTransform.ScaleYProperty, null);
            zoom.ScaleX = zoom.ScaleY = 1;
        }
    }

    private void MajChrome()
    {
        bool max = WindowState == WindowState.Maximized;
        WindowChrome.SetWindowChrome(this, new WindowChrome
        {
            CaptionHeight = Math.Max(0, HauteurVerre - (max ? 8 : 6)),
            ResizeBorderThickness = max ? new Thickness(0) : new Thickness(7),
            GlassFrameThickness = new Thickness(0),
            CornerRadius = new CornerRadius(0),
            UseAeroCaptionButtons = false,
        });
    }

    private IntPtr Crochet(IntPtr h, int msg, IntPtr wParam, IntPtr lParam, ref bool traite)
    {
        if (msg == Natif.WM_GETMINMAXINFO) Natif.TailleMaximisee(h, lParam);
        return IntPtr.Zero;
    }
}

