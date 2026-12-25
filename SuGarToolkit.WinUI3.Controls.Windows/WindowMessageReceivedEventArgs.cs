using System;

namespace SuGarToolkit.WinUI3.Controls.Windows;

public class WindowMessageReceivedEventArgs : EventArgs
{
    public WindowMessageReceivedEventArgs(nint hwnd, uint message, nuint wParam, nint lParam)
    {
        Hwnd = hwnd;
        Message = message;
        WParam = wParam;
        LParam = lParam;
    }

    public nint Hwnd { get; }
    public uint Message { get; }
    public nuint WParam { get; }
    public nint LParam { get; }
    public bool Handled { get; set; }
    public nint Result { get; set; }
}
