# Add a widget
A widget is a small WPF window of the app, in C#. The one for brightness, [`Brightness.cs`](../app/src/Vitra/Brightness.cs), is the best to read first: it is short and complete.

1. **Make the window** in `app/src/Vitra/`. No border, transparent, out of the taskbar, and it doesn't take the focus. Remember its place with `Store.App("mywidget.x", …)`.
2. **Open and close it** in [`AppHost.cs`](../app/src/AppHost.cs), from an option: `Store.App("mywidget") == "1"`. New widgets start turned off. Add it to `Needed` as well, so that the app stays open for it.
3. **Give it a switch** in the `widgets` page of [`Central.cs`](../app/src/Vitra/Central.cs).
4. **Write its texts twice**: `Lang.T("English", "Português")`.
5. **Test it** at 100% and 150% of scale, with two monitors if you can, in light and dark, and with a window in full screen.

Rules that keep Vitra light:
- React to events. If there is no event, look at it only while the widget is on the screen, and slowly.
- An animation has an end. `CompositionTarget.Rendering` is unhooked when nothing moves.
- Free what you hold when the window closes. Turned off, a widget costs nothing.

The code is compiled by the C# compiler that comes with Windows, so it uses **C# 5**: no `?.`, `$"…"`, `nameof` or expression bodies.
