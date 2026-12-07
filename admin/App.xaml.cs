// ImageShack by antquu (github.com/antquu)
// SPDX-License-Identifier: GPL-3.0-or-later

using System.Globalization;
using System.Windows;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace ImageShackAdmin;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        // French dates and numbers everywhere, whatever the Windows language
        var fr = CultureInfo.GetCultureInfo("fr-FR");
        CultureInfo.DefaultThreadCurrentCulture = fr;
        CultureInfo.DefaultThreadCurrentUICulture = fr;
        FrameworkElement.LanguageProperty.OverrideMetadata(typeof(FrameworkElement), new FrameworkPropertyMetadata(XmlLanguage.GetLanguage("fr-FR")));
        base.OnStartup(e);

        // --fond <image>: shows a picture behind the window, to check the glass during development
        int i = Array.IndexOf(e.Args, "--fond");
        if (i >= 0 && i + 1 < e.Args.Length)
        {
            new Window
            {
                WindowStyle = WindowStyle.None, ResizeMode = ResizeMode.NoResize, ShowInTaskbar = false, Topmost = true,
                Left = 100, Top = 60, Width = 1180, Height = 860,
                Background = new ImageBrush(new BitmapImage(new Uri(System.IO.Path.GetFullPath(e.Args[i + 1])))) { Stretch = Stretch.UniformToFill },
            }.Show();
        }
        var w = new MainWindow();
        MainWindow = w;
        if (i >= 0) { w.Topmost = true; w.WindowStartupLocation = WindowStartupLocation.Manual; w.Left = 140; w.Top = 90; }
        w.Show();
        w.Activate();
    }
}
