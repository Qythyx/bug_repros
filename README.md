# iPhone Duo: theme change not detected on the inner screen

The page is gold in light mode and dark blue in dark mode, and shows the appearance that MAUI, `UIScreen.MainScreen`
and the window's scene report.

1. Unfold the iPhone Duo simulator and run the app on the inner screen.
2. Change the appearance: `xcrun simctl ui <udid> appearance dark`.
3. The page stays gold, and `RequestedThemeChanged` isn't raised.
