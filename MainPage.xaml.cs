namespace MaxWidthMargin;

public partial class MainPage : ContentPage
{
	public MainPage()
	{
		InitializeComponent();
		Dispatcher.DispatchDelayed(TimeSpan.FromSeconds(2), () =>
		{
			SameSizes.Text = Describe(Same, SameText);
			AroundSizes.Text = Describe(Around, AroundText);
		});
	}

	static string Describe(Border box, Label text) =>
		$"MAUI {typeof(Label).Assembly.GetName().Version} box {box.Width:0.#} x {box.Height:0.#}, desired {box.DesiredSize.Width:0.#} x {box.DesiredSize.Height:0.#}; "
		+ $"text needs {text.Measure(text.Width, double.PositiveInfinity).Height:0.#} at width {text.Width:0.#}";
}
