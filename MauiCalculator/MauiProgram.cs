using MauiCalculator.ViewModels; // Ekledik
using MauiCalculator.Views;     // Ekledik

namespace MauiCalculator;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>().ConfigureFonts(fonts =>
            {fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
             fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold"); });

        // ----- BAĞIMLILIK ENJEKSİYONU KAYITLARI -----
        // ViewModel'i Singleton olarak kaydediyoruz. Bu, uygulama boyunca SADECE BİR TANE
        // CalculatorViewModel örneği olacağı anlamına gelir. Böylece modlar arasında geçiş yaparken
        // hesaplama durumu (ekrandaki yazı vb.) kaybolmaz.
        builder.Services.AddSingleton<CalculatorViewModel>();

        // View'ları (sayfaları) Transient olarak kaydediyoruz. Bu, her ihtiyaç duyulduğunda
        // yeni bir sayfa örneği oluşturulacağı anlamına gelir.
        builder.Services.AddTransient<StandardCalculatorPage>();
        builder.Services.AddTransient<ScientificCalculatorPage>();

        return builder.Build();
    }
}