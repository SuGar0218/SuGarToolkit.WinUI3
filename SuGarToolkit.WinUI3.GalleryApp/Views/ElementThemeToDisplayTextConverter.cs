using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Data;

using System;

namespace SuGarToolkit.WinUI3.GalleryApp.Views;

internal partial class ElementThemeToDisplayTextConverter : IValueConverter
{
    public static string Convert(ElementTheme theme)
    {
        return theme switch
        {
            ElementTheme.Default => nameof(ElementTheme.Default),
            ElementTheme.Light => nameof(ElementTheme.Light),
            ElementTheme.Dark => nameof(ElementTheme.Dark),
            _ => theme.ToString(),
        };
    }

    public object Convert(object value, Type targetType, object parameter, string language)
    {
        if (value is ElementTheme theme)
            return Convert(theme);

        if (value is int number)
            return Convert((ElementTheme) number);

        throw new ArgumentOutOfRangeException(nameof(value));
    }

    public object ConvertBack(object value, Type targetType, object parameter, string language)
    {
        throw new NotSupportedException();
    }
}
