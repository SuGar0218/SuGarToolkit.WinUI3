# SuGarToolkit.WinUI3.Controls.Dialogs

Provides `ContentDialogView` similar to `Microsoft.UI.Xaml.Controls.ContentDialog`.

## WindowedContentDialog

Allows you to display a `ContentDialog`-style dialog in a **separate window**.

```csharp
ContentDialogResult result = await new WindowedContentDialog
{
    Header = "Header",
    Content = "Lorem ipsum sit amet.",
    PrimaryButtonContent = "PrimaryButtonText",
    SecondaryButtonContent = "SecondaryButtonText",
    CloseButtonContent = "CloseButtonText",
    SystemBackdrop = new MicaBackdrop(),
    OwnerAppWindow = AppWindow.GetFromWindowId(XamlRoot.ContentIslandEnvironment.AppWindowId)
}
.ShowAsync();
```

## MessageBox

Show MessageBox in `ContentDialog` style.

```csharp
MessageBoxResult  = await MessageBox.Show(
    AppWindow.GetFromWindowId(XamlRoot.ContentIslandEnvironment.AppWindowId),
    messageBoxInfo.Message,
    messageBoxInfo.Title,
    messageBoxInfo.Buttons,
    messageBoxInfo.Icon,
    messageBoxInfo.DefaultButton);
```
