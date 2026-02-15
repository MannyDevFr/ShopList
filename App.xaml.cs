using System.Globalization;
using Microsoft.Extensions.DependencyInjection;
using ShopList.Helpers;

namespace ShopList;

public partial class App : Application
{
	public App()
	{
		InitializeComponent();
		SetDefaultCulture();
	}

	private static void SetDefaultCulture()
	{
		var ci = CultureInfo.CurrentUICulture;
		if (ci.Name.StartsWith("es")) LocalizationHelper.SetCulture("es");
		else if (ci.Name.StartsWith("fr")) LocalizationHelper.SetCulture("fr");
		else LocalizationHelper.SetCulture("en");
	}

	protected override Window CreateWindow(IActivationState? activationState)
	{
		var shell = MauiProgram.ServiceProvider!.GetRequiredService<AppShell>();
		return new Window(shell);
	}
}