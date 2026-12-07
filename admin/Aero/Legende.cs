// ImageShack by antquu (github.com/antquu)
// SPDX-License-Identifier: GPL-3.0-or-later

using System.Windows;

namespace ImageShackAdmin.Aero;

// Corners of each caption button: the three buttons form one block whose two
// bottom outer corners are rounded
public static class Legende
{
    public static readonly DependencyProperty CoinsProperty = DependencyProperty.RegisterAttached(
        "Coins", typeof(CornerRadius), typeof(Legende), new FrameworkPropertyMetadata(new CornerRadius(0)));

    public static CornerRadius GetCoins(DependencyObject o) => (CornerRadius)o.GetValue(CoinsProperty);
    public static void SetCoins(DependencyObject o, CornerRadius v) => o.SetValue(CoinsProperty, v);

    // The white inner line sits 1 px inside: its corners are 1 px less round
    public static readonly DependencyProperty CoinsInterieursProperty = DependencyProperty.RegisterAttached(
        "CoinsInterieurs", typeof(CornerRadius), typeof(Legende), new FrameworkPropertyMetadata(new CornerRadius(0)));

    public static CornerRadius GetCoinsInterieurs(DependencyObject o) => (CornerRadius)o.GetValue(CoinsInterieursProperty);
    public static void SetCoinsInterieurs(DependencyObject o, CornerRadius v) => o.SetValue(CoinsInterieursProperty, v);
}
