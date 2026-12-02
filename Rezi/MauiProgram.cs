using Microsoft.Extensions.Logging;

namespace Rezi;

public static class MauiProgram {
    public static MauiApp CreateMauiApp() {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts => {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        builder.Services.AddSingleton<ApiClient>();
        builder.Services.AddSingleton<LiveClient>();
        builder.Services.AddTransient<MyScoresViewModel>();
        builder.Services.AddTransient<MyScoresPage>();
        builder.Services.AddTransient<ScoreViewModel>();
        builder.Services.AddTransient<ScorePage>();
        builder.Services.AddTransient<RankingViewModel>();
        builder.Services.AddTransient<RankingPage>();
        builder.Services.AddTransient<SpecialtiesViewModel>();
        builder.Services.AddTransient<SpecialtiesPage>();
        builder.Services.AddTransient<AdminViewModel>();
        builder.Services.AddTransient<AdminPage>();
        builder.Services.AddTransient<AccountViewModel>();
        builder.Services.AddTransient<AccountPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
