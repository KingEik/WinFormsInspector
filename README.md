# WinFormsInspector

## What is this?

This is a simple debugging aid for WinForms applications.

![Overlay example](https://raw.githubusercontent.com/KingEik/WinFormsInspector/HEAD/images/overlay-screenshot.webp)\
*The overlay that is drawn when selecting controls.*

You can use this by pressing `Ctrl + Shift + Alt + F12` while the application is running to enter selection mode.
Clicking on any control in selection mode displays some info about the control in a seperate window.
You can jump to the debugger from this window into a context where you can examine the selection further.
You can also `Ctrl + Click` on a control to jump to the debugger immediately.

## How to use?

After installing the NuGet package add this before your `Application.Run` call.

```
#if DEBUG
UiInspector.Attach();
#endif
```

You probably want to add this condition to either the `ItemGroup` or `PackageReference` in your `.csproj` file.

```
Condition="'$(Configuration)' == 'Debug'"
```

You can look at the `WinFormsInspectorTestApp` which provides a minimal implementation.

## Limitations

This is currently designed for applications with just one UI thread.
If you need support for multiple UI threads feel free to open an issue.

## Additional info

You can detach the inspector at any time.

```
UiInspector.Detach();
```

You can also just close your application the inspector gets closed automatically.

Pressing `Ctrl + Shift + Alt + F12` again aborts the selection.
