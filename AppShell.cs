namespace FlyoutImageRace;

/// <summary>
/// Changes its flyout's background image from the flyout. After each change the flyout should show the image that the
/// label names, but on Android it can keep showing the old one.
/// </summary>
public class AppShell : Shell
{
	readonly Label _expected = new() { BackgroundColor = Colors.White, TextColor = Colors.Black, FontSize = 18, Padding = 10 };

	public AppShell()
	{
		FlyoutBehavior = FlyoutBehavior.Flyout;
		FlyoutBackgroundImageAspect = Aspect.Fill;
		SetOldImage();

		FlyoutContent = new VerticalStackLayout
		{
			Padding = 10,
			Spacing = 10,
			Children =
			{
				_expected,
				CreateButton("Reset", SetOldImage),
				CreateButton("Color, then image", () => { ChangeColor(); SetNewImage(); }),
				CreateButton("Image, then color", () => { SetNewImage(); ChangeColor(); }),
				CreateButton("Two images", () => { SetOldImage(); SetNewImage(); }),
			},
		};
		var page = new ContentPage();
		page.Loaded += (_, _) => FlyoutIsPresented = true;
		Items.Add(new ShellContent { Title = "Open the flyout", Content = page });
	}

	static Button CreateButton(string text, Action action)
	{
		var button = new Button { Text = text };
		button.Clicked += (_, _) => action();
		return button;
	}

	void ChangeColor() =>
		FlyoutBackgroundColor = Equals(FlyoutBackgroundColor, Colors.Green) ? Colors.Orange : Colors.Green;

	void SetOldImage() => SetImage("old_large_red.png", "OLD (red)");

	void SetNewImage() => SetImage("new_small_blue.png", "NEW (blue)");

	void SetImage(string fileName, string description)
	{
		FlyoutBackgroundImage = ImageSource.FromStream(_ => FileSystem.OpenAppPackageFileAsync(fileName));
		_expected.Text = $"Image set: {description}";
	}
}
