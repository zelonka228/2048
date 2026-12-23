using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Input;
using Windows.System;

namespace Game2048;

public partial class MainPage
{
    private UIElement? keyboardRoot;

    private void AttachKeyboard(object? sender, EventArgs e)
    {
        if (Window?.Handler?.PlatformView is Microsoft.UI.Xaml.Window window)
        {
            keyboardRoot = window.Content;
            keyboardRoot.PreviewKeyDown += HandleKey;
        }
    }

    private void DetachKeyboard(object? sender, EventArgs e)
    {
        if (keyboardRoot != null) keyboardRoot.PreviewKeyDown -= HandleKey;
        keyboardRoot = null;
    }

    private void HandleKey(object sender, KeyRoutedEventArgs e)
    {
        Direction? direction = e.Key switch
        {
            VirtualKey.Up or VirtualKey.W => Direction.Up,
            VirtualKey.Down or VirtualKey.S => Direction.Down,
            VirtualKey.Left or VirtualKey.A => Direction.Left,
            VirtualKey.Right or VirtualKey.D => Direction.Right,
            _ => null
        };
        if (direction is not Direction move) return;
        e.Handled = true;
        Play(move);
    }
}
