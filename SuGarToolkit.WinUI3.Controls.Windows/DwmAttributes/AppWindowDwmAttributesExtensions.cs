using Microsoft.UI;
using Microsoft.UI.Windowing;

using Windows.UI;

namespace SuGarToolkit.WinUI3.Controls.Windows;

public static class AppWindowDwmAttributesExtensions
{
    extension(AppWindow appWindow)
    {
        public Color? BorderColor() => Win32DwmWindowAttributes.GetBorderColor(appWindow.Handle());
        public void BorderColor(Color? color) => Win32DwmWindowAttributes.SetBorderColor(appWindow.Handle(), color);

        public Color? TitleBarColor() => Win32DwmWindowAttributes.GetTitleBarColor(appWindow.Handle());
        public void TitleBarColor(Color? color) => Win32DwmWindowAttributes.SetTitleBarColor(appWindow.Handle(), color);

        public Color? TitleTextColor() => Win32DwmWindowAttributes.GetTitleTextColor(appWindow.Handle());
        public void TitleTextColor(Color? color) => Win32DwmWindowAttributes.SetTitleTextColor(appWindow.Handle(), color);

        public WindowSystemBackdrop DwmSystemBackdrop() => Win32DwmWindowAttributes.GetSystemBackdrop(appWindow.Handle());
        public void DwmSystemBackdrop(WindowSystemBackdrop systemBackdrop) => Win32DwmWindowAttributes.SetSystemBackdrop(appWindow.Handle(), systemBackdrop);

        public WindowCornerRoundness CornerRoundness() => Win32DwmWindowAttributes.GetCornerRoundness(appWindow.Handle());
        public void CornerRoundness(WindowCornerRoundness cornerRoundness) => Win32DwmWindowAttributes.SetCornerRoundness(appWindow.Handle(), cornerRoundness);

        public bool IsDarkMode() => Win32DwmWindowAttributes.GetIsDarkMode(appWindow.Handle());
        public void IsDarkMode(bool enable) => Win32DwmWindowAttributes.SetIsDarkMode(appWindow.Handle(), enable);

        private nint Handle() => Win32Interop.GetWindowFromWindowId(appWindow.Id);
    }
}
