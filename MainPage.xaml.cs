using UIKit;

namespace DuoThemeRepro;

public partial class MainPage : ContentPage
{
	private int _themeChanges;

	public MainPage()
	{
		InitializeComponent();
		Application.Current!.RequestedThemeChanged += (_, _) => _themeChanges++;

		// Polls, so that the page shows the platform's values even when MAUI raises no event.
		Dispatcher.StartTimer(TimeSpan.FromSeconds(0.5), () =>
		{
			var scene = (Window?.Handler?.PlatformView as UIWindow)?.WindowScene;
			Status.Text = $"""
				MAUI RequestedTheme: {Application.Current.RequestedTheme}
				RequestedThemeChanged raised: {_themeChanges}

				UIScreen.MainScreen: {UIScreen.MainScreen.TraitCollection.UserInterfaceStyle}
				Window scene: {scene?.TraitCollection.UserInterfaceStyle}
				Window scene's screen: {scene?.Screen.TraitCollection.UserInterfaceStyle}
				""";
			return true;
		});
	}
}
