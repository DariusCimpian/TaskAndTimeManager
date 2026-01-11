using Microsoft.Extensions.Logging;
using Proiect2MIP.Services;
using Proiect2MIP.ViewModels;
using Proiect2MIP.Views;

namespace Proiect2MIP;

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
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        builder.Services.AddSingleton<DatabaseService>();


       
        builder.Services.AddTransient<SubjectsViewModel>();
        builder.Services.AddTransient<TasksViewModel>();
        builder.Services.AddTransient<StatsViewModel>();

       
        builder.Services.AddSingleton<TimerViewModel>();


    

        builder.Services.AddTransient<SubjectsPage>();
        builder.Services.AddTransient<TasksPage>();
        builder.Services.AddTransient<StatsPage>();
        builder.Services.AddTransient<TimerPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}