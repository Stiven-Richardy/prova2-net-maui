using Microsoft.Extensions.Logging;
using Prova2Livros.Services;
using Prova2Livros.Views;

namespace Prova2Livros;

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

        ConfigurarHandlersDeEntrada();

        builder.Services.AddSingleton<DatabaseService>();

        builder.Services.AddTransient<LivrosPage>();
        builder.Services.AddTransient<LivroFormPage>();
        builder.Services.AddTransient<LivroDetalhePage>();
        builder.Services.AddTransient<LocalizacaoPage>();
        builder.Services.AddTransient<CreditosPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }

    private static void ConfigurarHandlersDeEntrada()
    {
        Microsoft.Maui.Handlers.EntryHandler.Mapper.AppendToMapping("RemoverBordasNativas", (handler, view) =>
        {
#if WINDOWS
            var tb = handler.PlatformView;
            tb.BorderThickness = new Microsoft.UI.Xaml.Thickness(0);
            tb.FocusVisualPrimaryThickness = new Microsoft.UI.Xaml.Thickness(0);
            tb.FocusVisualSecondaryThickness = new Microsoft.UI.Xaml.Thickness(0);

            var transparente = new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.Transparent);
            tb.Resources["TextControlBorderBrush"] = transparente;
            tb.Resources["TextControlBorderBrushPointerOver"] = transparente;
            tb.Resources["TextControlBorderBrushFocused"] = transparente;
            tb.Resources["TextControlElevationBorderBrush"] = transparente;
            tb.Resources["TextControlElevationBorderBrushFocused"] = transparente;
            tb.Resources["TextControlBackground"] = transparente;
            tb.Resources["TextControlBackgroundPointerOver"] = transparente;
            tb.Resources["TextControlBackgroundFocused"] = transparente;
#elif ANDROID
            handler.PlatformView.BackgroundTintList =
                Android.Content.Res.ColorStateList.ValueOf(Android.Graphics.Color.Transparent);
#endif
        });
    }
}