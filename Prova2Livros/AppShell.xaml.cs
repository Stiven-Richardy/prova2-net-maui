using Prova2Livros.Views;

namespace Prova2Livros;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute(nameof(LivroFormPage), typeof(LivroFormPage));
        Routing.RegisterRoute(nameof(LivroDetalhePage), typeof(LivroDetalhePage));
        Routing.RegisterRoute(nameof(LocalizacaoPage), typeof(LocalizacaoPage));
        Routing.RegisterRoute(nameof(CreditosPage), typeof(CreditosPage));
    }
}