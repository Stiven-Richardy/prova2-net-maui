using System.Collections.ObjectModel;
using Prova2Livros.Models;
using Prova2Livros.Services;

namespace Prova2Livros.Views;

public partial class LivrosPage : ContentPage
{
    private readonly DatabaseService _databaseService;
    private readonly ObservableCollection<Livro> _livrosFiltrados = [];
    private List<Livro> _todosOsLivros = [];
    private bool _ordenarPorRecentes;

    public LivrosPage(DatabaseService databaseService)
    {
        InitializeComponent();
        _databaseService = databaseService;
        LivrosCollection.ItemsSource = _livrosFiltrados;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await CarregarLivrosAsync();
    }

    private async Task CarregarLivrosAsync()
    {
        _todosOsLivros = await _databaseService.ListarTodosAsync(_ordenarPorRecentes);
        AplicarFiltro(BuscaEntry.Text);
    }

    private void AplicarFiltro(string? termo)
    {
        _livrosFiltrados.Clear();

        IEnumerable<Livro> resultado = _todosOsLivros;
        if (!string.IsNullOrWhiteSpace(termo))
        {
            string busca = termo.Trim();
            string buscaIsbn = DatabaseService.NormalizarIsbn(busca);

            resultado = _todosOsLivros.Where(l =>
                l.Nome.Contains(busca, StringComparison.OrdinalIgnoreCase) ||
                l.Autor.Contains(busca, StringComparison.OrdinalIgnoreCase) ||
                l.IsbnFormatado.Contains(busca, StringComparison.OrdinalIgnoreCase) ||
                (!string.IsNullOrEmpty(buscaIsbn) &&
                 DatabaseService.NormalizarIsbn(l.Isbn).Contains(buscaIsbn, StringComparison.OrdinalIgnoreCase)));
        }

        foreach (var livro in resultado)
        {
            _livrosFiltrados.Add(livro);
        }

        int total = _todosOsLivros.Count;
        ContadorLabel.Text = total == 1
            ? "1 livro cadastrado"
            : $"{total} livros cadastrados";
    }

    private void OnBuscaFocused(object? sender, FocusEventArgs e)
    {
        BuscaBorder.Stroke = (Color)Application.Current!.Resources["BrandPrimary"];
        BuscaBorder.StrokeThickness = 1.5;
    }

    private void OnBuscaUnfocused(object? sender, FocusEventArgs e)
    {
        BuscaBorder.Stroke = Color.FromArgb("#334155");
        BuscaBorder.StrokeThickness = 1;
    }

    private void OnBuscaTextChanged(object? sender, TextChangedEventArgs e)
    {
        LimparBuscaBtn.IsVisible = !string.IsNullOrEmpty(e.NewTextValue);
        AplicarFiltro(e.NewTextValue);
    }

    private void OnLimparBuscaClicked(object? sender, EventArgs e)
    {
        BuscaEntry.Text = string.Empty;
    }

    private async void OnAbaTodosTapped(object? sender, TappedEventArgs e)
    {
        if (!_ordenarPorRecentes) return;

        _ordenarPorRecentes = false;
        AtualizarVisualAbas();
        await CarregarLivrosAsync();
    }

    private async void OnAbaRecentesTapped(object? sender, TappedEventArgs e)
    {
        if (_ordenarPorRecentes) return;

        _ordenarPorRecentes = true;
        AtualizarVisualAbas();
        await CarregarLivrosAsync();
    }

    private void AtualizarVisualAbas()
    {
        AbaTodosLabel.TextColor = _ordenarPorRecentes
            ? (Color)Application.Current!.Resources["Gray400"]
            : Colors.White;
        AbaTodosLabel.FontAttributes = _ordenarPorRecentes ? FontAttributes.None : FontAttributes.Bold;
        AbaTodosIndicador.Color = _ordenarPorRecentes
            ? Colors.Transparent
            : (Color)Application.Current!.Resources["BrandPrimary"];

        AbaRecentesLabel.TextColor = _ordenarPorRecentes
            ? Colors.White
            : (Color)Application.Current!.Resources["Gray400"];
        AbaRecentesLabel.FontAttributes = _ordenarPorRecentes ? FontAttributes.Bold : FontAttributes.None;
        AbaRecentesIndicador.Color = _ordenarPorRecentes
            ? (Color)Application.Current!.Resources["BrandPrimary"]
            : Colors.Transparent;
    }

    private async void OnAdicionarTapped(object? sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(LivroFormPage));
    }

    private async void OnLivroTapped(object? sender, TappedEventArgs e)
    {
        if (sender is BindableObject { BindingContext: Livro livro })
        {
            await Shell.Current.GoToAsync(nameof(LivroDetalhePage), new Dictionary<string, object>
            {
                ["LivroId"] = livro.Id
            });
        }
    }

    private async void OnEditarItemTapped(object? sender, TappedEventArgs e)
    {
        if (sender is BindableObject { BindingContext: Livro livro })
        {
            await Shell.Current.GoToAsync(nameof(LivroFormPage), new Dictionary<string, object>
            {
                ["Livro"] = livro
            });
        }
    }

    private async void OnExcluirItemTapped(object? sender, TappedEventArgs e)
    {
        if (sender is not BindableObject { BindingContext: Livro livro })
            return;

        bool confirmar = await DisplayAlertAsync(
            "Excluir Livro",
            $"Deseja realmente excluir \"{livro.Nome}\"?",
            "Excluir",
            "Cancelar");

        if (confirmar)
        {
            await _databaseService.ExcluirAsync(livro);
            await CarregarLivrosAsync();
        }
    }

    private async void OnMapaTapped(object? sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(LocalizacaoPage));
    }

    private async void OnCreditosTapped(object? sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(CreditosPage));
    }
}