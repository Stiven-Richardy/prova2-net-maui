using System.Net.Mail;
using Prova2Livros.Models;
using Prova2Livros.Services;

namespace Prova2Livros.Views;

public partial class LivroFormPage : ContentPage, IQueryAttributable
{
    private readonly DatabaseService _databaseService;
    private Livro _livroAtual = new();
    private bool _atualizandoIsbn;

    public LivroFormPage(DatabaseService databaseService)
    {
        InitializeComponent();
        _databaseService = databaseService;
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("Livro", out var valor) && valor is Livro livro)
        {
            _livroAtual = livro;
            TituloPaginaLabel.Text = "Editar Livro";
            SalvarBtn.Text = "Atualizar Livro";

            NomeEntry.Text = livro.Nome;
            AutorEntry.Text = livro.Autor;
            EmailEntry.Text = livro.EmailAutor;
            IsbnEntry.Text = DatabaseService.FormatarIsbn(livro.Isbn);
        }
    }

    private async void OnVoltarTapped(object? sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }

    private void OnCampoFocused(object? sender, FocusEventArgs e)
    {
        if (ObterBorderDoCampo(sender) is Border border)
        {
            border.Stroke = (Color)Application.Current!.Resources["BrandPrimary"];
            border.StrokeThickness = 1.5;
        }
    }

    private void OnCampoUnfocused(object? sender, FocusEventArgs e)
    {
        if (ObterBorderDoCampo(sender) is Border border)
        {
            border.Stroke = (Color)Application.Current!.Resources["CardBorder"];
            border.StrokeThickness = 1;
        }
    }

    private void OnCampoTextChanged(object? sender, TextChangedEventArgs e)
    {
        if (ErroBanner.IsVisible)
        {
            ErroBanner.IsVisible = false;
            LimparDestaquesErro(sender);
        }
    }

    private void OnIsbnTextChanged(object? sender, TextChangedEventArgs e)
    {
        if (_atualizandoIsbn)
            return;

        if (ErroBanner.IsVisible)
        {
            ErroBanner.IsVisible = false;
            LimparDestaquesErro(sender);
        }

        string formatado = DatabaseService.FormatarIsbn(e.NewTextValue);
        string normalizado = DatabaseService.NormalizarIsbn(formatado);

        AtualizarIndicadorIsbn(normalizado);

        if (formatado != e.NewTextValue)
        {
            _atualizandoIsbn = true;
            IsbnEntry.Text = formatado;
            IsbnEntry.CursorPosition = formatado.Length;
            _atualizandoIsbn = false;
        }
    }

    private void AtualizarIndicadorIsbn(string normalizado)
    {
        if (normalizado.Length == 13)
        {
            IsbnStatusLabel.Text = "ISBN-13 válido";
            IsbnStatusLabel.TextColor = (Color)Application.Current!.Resources["MapAccent"];
        }
        else if (normalizado.Length == 10)
        {
            IsbnStatusLabel.Text = "ISBN-10 válido";
            IsbnStatusLabel.TextColor = (Color)Application.Current!.Resources["MapAccent"];
        }
        else
        {
            IsbnStatusLabel.Text = $"{normalizado.Length}/13 dígitos";
            IsbnStatusLabel.TextColor = (Color)Application.Current!.Resources["TextMuted"];
        }
    }

    private async void OnSalvarClicked(object? sender, EventArgs e)
    {
        LimparDestaquesErro(null);
        ErroBanner.IsVisible = false;

        string nome = NomeEntry.Text?.Trim() ?? string.Empty;
        string autor = AutorEntry.Text?.Trim() ?? string.Empty;
        string email = EmailEntry.Text?.Trim() ?? string.Empty;
        string isbn = DatabaseService.FormatarIsbn(IsbnEntry.Text);

        if (string.IsNullOrWhiteSpace(nome))
        {
            ExibirErro("Informe o nome do livro.", NomeBorder, NomeEntry);
            return;
        }

        if (string.IsNullOrWhiteSpace(autor))
        {
            ExibirErro("Informe o nome do autor.", AutorBorder, AutorEntry);
            return;
        }

        if (string.IsNullOrWhiteSpace(email))
        {
            ExibirErro("Informe o e-mail do autor.", EmailBorder, EmailEntry);
            return;
        }

        if (!EmailValido(email))
        {
            ExibirErro("Informe um e-mail válido (ex.: autor@editora.com).", EmailBorder, EmailEntry);
            return;
        }

        if (string.IsNullOrWhiteSpace(isbn))
        {
            ExibirErro("Informe o ISBN do livro.", IsbnBorder, IsbnEntry);
            return;
        }

        if (!IsbnValido(isbn))
        {
            ExibirErro("ISBN inválido. Informe 10 ou 13 dígitos numéricos.", IsbnBorder, IsbnEntry);
            return;
        }

        if (await _databaseService.ExisteIsbnAsync(isbn, _livroAtual.Id))
        {
            ExibirErro("Já existe um livro cadastrado com este ISBN.", IsbnBorder, IsbnEntry);
            return;
        }

        _livroAtual.Nome = nome;
        _livroAtual.Autor = autor;
        _livroAtual.EmailAutor = email;
        _livroAtual.Isbn = isbn;

        try
        {
            await _databaseService.SalvarAsync(_livroAtual);
            await Shell.Current.GoToAsync("..");
        }
        catch (InvalidOperationException ex)
        {
            ExibirErro(ex.Message, IsbnBorder, IsbnEntry);
        }
    }

    private void ExibirErro(string mensagem, Border campoBorder, Entry campoEntry)
    {
        campoEntry.Focus();
        campoBorder.Stroke = (Color)Application.Current!.Resources["DangerColor"];
        campoBorder.StrokeThickness = 1.5;

        ErroLabel.Text = mensagem;
        ErroBanner.IsVisible = true;
    }

    private void LimparDestaquesErro(object? campoAtivo)
    {
        var corPadrao = (Color)Application.Current!.Resources["CardBorder"];
        var corFoco = (Color)Application.Current!.Resources["BrandPrimary"];
        var borderAtivo = ObterBorderDoCampo(campoAtivo);

        foreach (var border in new[] { NomeBorder, AutorBorder, EmailBorder, IsbnBorder })
        {
            bool focado = border == borderAtivo;
            border.Stroke = focado ? corFoco : corPadrao;
            border.StrokeThickness = focado ? 1.5 : 1;
        }
    }

    private Border? ObterBorderDoCampo(object? sender)
    {
        if (ReferenceEquals(sender, NomeEntry)) return NomeBorder;
        if (ReferenceEquals(sender, AutorEntry)) return AutorBorder;
        if (ReferenceEquals(sender, EmailEntry)) return EmailBorder;
        if (ReferenceEquals(sender, IsbnEntry)) return IsbnBorder;
        return null;
    }

    private static bool EmailValido(string email)
    {
        try
        {
            var addr = new MailAddress(email);
            return string.Equals(addr.Address, email, StringComparison.OrdinalIgnoreCase);
        }
        catch
        {
            return false;
        }
    }

    private static bool IsbnValido(string isbn)
    {
        string limpo = DatabaseService.NormalizarIsbn(isbn);

        if (limpo.Length == 13)
            return limpo.All(char.IsDigit);

        if (limpo.Length == 10)
            return limpo[..9].All(char.IsDigit) && (char.IsDigit(limpo[9]) || limpo[9] == 'X');

        return false;
    }
}