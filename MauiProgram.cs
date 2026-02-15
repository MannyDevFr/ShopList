using Microsoft.Extensions.Logging;
using ShopList.Services;
using ShopList.ViewModels;
using ShopList.Pages;

namespace ShopList;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		SQLitePCL.Batteries_V2.Init();

		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});

		builder.Services.AddSingleton<IDataService, DataService>();
		builder.Services.AddTransient<ListsViewModel>();
		builder.Services.AddTransient<ListDetailViewModel>();
		builder.Services.AddTransient<AddEditListViewModel>();
		builder.Services.AddTransient<AddEditItemViewModel>();
		builder.Services.AddTransient<ListsPage>();
		builder.Services.AddTransient<ListDetailPage>();
		builder.Services.AddTransient<AddEditListPage>();
		builder.Services.AddTransient<AddEditItemPage>();
		builder.Services.AddSingleton<AppShell>();

#if DEBUG
		builder.Logging.AddDebug();
#endif

		var app = builder.Build();
		ServiceProvider = app.Services;
		return app;
	}

	public static IServiceProvider? ServiceProvider { get; private set; }
}
