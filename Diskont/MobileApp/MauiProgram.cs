using Microsoft.Extensions.Logging;

namespace MobileApp;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
            });

        builder.Services.AddMauiBlazorWebView();

        // Android emulator vidi računar na adresi 10.0.2.2 (localhost je sam emulator)
        string apiUrl = DeviceInfo.Platform == DevicePlatform.Android
            ? "http://10.0.2.2:5001/"
            : "http://localhost:5001/";

        builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(apiUrl) });

#if DEBUG
        builder.Services.AddBlazorWebViewDeveloperTools();
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
