using MauiCalculator.ViewModels; 
using MauiCalculator.Views;    

namespace MauiCalculator;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>().ConfigureFonts(fonts =>
            {fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
             fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold"); });

    
        builder.Services.AddSingleton<CalculatorViewModel>();

       
        builder.Services.AddTransient<StandardCalculatorPage>();
        builder.Services.AddTransient<ScientificCalculatorPage>();

        return builder.Build();
    }
}
