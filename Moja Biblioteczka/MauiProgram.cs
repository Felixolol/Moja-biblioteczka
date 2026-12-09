using Microsoft.Extensions.Logging;
using Moja_Biblioteczka.Serwisy;
using Moja_Biblioteczka.ViewModele;
using Moja_Biblioteczka.Widoki;
namespace Moja_Biblioteczka
{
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

#if DEBUG
    		builder.Logging.AddDebug();
#endif
            builder.Services.AddSingleton(new MagazynKsiazek(FileSystem.AppDataDirectory));
            builder.Services.AddTransient<ListaViewModel>();
            builder.Services.AddTransient<FormularzViewModel>();
            builder.Services.AddTransient<StatystykiViewModel>();
            builder.Services.AddTransient<ListaStrona>();
            builder.Services.AddTransient<FormularzStrona>();
            builder.Services.AddTransient<StatystykiStrona>();
            return builder.Build();
        }
    }
}
