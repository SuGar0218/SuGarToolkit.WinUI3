using Microsoft.UI.Xaml;

using Windows.UI;

namespace SuGarToolkit.WinUI3.Controls.Windows;

public static class WindowDwmAttributesExtensions
{
    extension(Window window)
    {
        public Color? BorderColor() => window.AppWindow.BorderColor();
        public void BorderColor(Color? color) => window.AppWindow.BorderColor(color);

        public Color? TitleBarColor() => window.AppWindow.TitleBarColor();
        public void TitleBarColor(Color? color) => window.AppWindow.TitleBarColor(color);

        public Color? TitleTextColor() => window.AppWindow.TitleTextColor();
        public void TitleTextColor(Color? color) => window.AppWindow.TitleTextColor(color);

        public WindowSystemBackdrop DwmSystemBackdrop() => window.AppWindow.DwmSystemBackdrop();
        public void DwmSystemBackdrop(WindowSystemBackdrop systemBackdrop) => window.AppWindow.DwmSystemBackdrop(systemBackdrop);

        public WindowCornerRoundness CornerRoundness() => window.AppWindow.CornerRoundness();
        public void CornerRoundness(WindowCornerRoundness cornerRoundness) => window.AppWindow.CornerRoundness(cornerRoundness);

        public bool IsDarkMode() => window.AppWindow.IsDarkMode();
        public void IsDarkMode(bool enable) => window.AppWindow.IsDarkMode(enable);
    }
}
