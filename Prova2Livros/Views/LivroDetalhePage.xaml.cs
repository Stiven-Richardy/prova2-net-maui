using Prova2Livros.Models;
using Prova2Livros.Services;

namespace Prova2Livros.Views;

public partial class LivroDetalhePage : ContentPage, IQueryAttributable
{
    private readonly DatabaseService _databaseService;
    private int _livroId;
    private Livro? _livro;

    public LivroDetalhePage(DatabaseService databaseService)
    {
        InitializeComponent();
        _databaseService = databaseService;
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("LivroId", out var valor) && valor is int id)
        {
            _livroId = id;
        }
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (_livroId <= 0) return;

        _livro = await _databaseService.ObterPorIdAsync(_livroId);
        if (_livro is null)
        {
            await Shell.Current.GoToAsync("..");
            return;
        }

        NomeLabel.Text = _livro.Nome;
        AutorHeroLabel.Text = $"por {_livro.Autor}";
        AutorLabel.Text = _livro.Autor;
        EmailLabel.Text = _livro.EmailAutor;
        IsbnBadgeLabel.Text = $"ISBN {_livro.IsbnFormatado}";
        IsbnLabel.Text = _livro.IsbnFormatado;
        DataLabel.Text = _livro.DataFormatada;
    }

    private async void OnVoltarTapped(object? sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }

    private async void OnEditarTapped(object? sender, TappedEventArgs e)
    {
        if (_livro is null) return;

        await Shell.Current.GoToAsync(nameof(LivroFormPage), new Dictionary<string, object>
        {
            ["Livro"] = _livro
        });
    }

    private async void OnExcluirTapped(object? sender, TappedEventArgs e)
    {
        if (_livro is null) return;

        bool confirmar = await DisplayAlertAsync(
            "Excluir Livro",
            $"Deseja realmente excluir \"{_livro.Nome}\"?",
            "Excluir",
            "Cancelar");

        if (confirmar)
        {
            await _databaseService.ExcluirAsync(_livro);
            await Shell.Current.GoToAsync("..");
        }
    }

    private async void OnCopiarEmailClicked(object? sender, EventArgs e)
    {
        if (_livro is null) return;
        await Clipboard.Default.SetTextAsync(_livro.EmailAutor);
        await DisplayAlertAsync("Copiado", "E-mail do autor copiado para a área de transferência.", "OK");
    }

    private async void OnCopiarIsbnClicked(object? sender, EventArgs e)
    {
        if (_livro is null) return;
        await Clipboard.Default.SetTextAsync(_livro.IsbnFormatado);
        await DisplayAlertAsync("Copiado", "ISBN copiado para a área de transferência.", "OK");
    }
}