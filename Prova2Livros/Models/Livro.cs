using Prova2Livros.Services;
using SQLite;

namespace Prova2Livros.Models;

[Table("Livros")]
public class Livro
{
    private static readonly (string Fundo, string Texto)[] PaletaAvatares =
    [
        ("#EFF6FF", "#2563EB"),
        ("#F0FDFA", "#0D9488"),
        ("#F5F3FF", "#7C3AED"),
        ("#FFFBEB", "#D97706"),
        ("#FFF1F2", "#E11D48"),
        ("#ECFDF5", "#059669")
    ];

    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [NotNull, MaxLength(150)]
    public string Nome { get; set; } = string.Empty;

    [NotNull, MaxLength(120)]
    public string Autor { get; set; } = string.Empty;

    [NotNull, MaxLength(150)]
    public string EmailAutor { get; set; } = string.Empty;

    [NotNull, MaxLength(30)]
    public string Isbn { get; set; } = string.Empty;

    public DateTime DataCadastro { get; set; } = DateTime.Now;

    [Ignore]
    public string IsbnFormatado => DatabaseService.FormatarIsbn(Isbn);

    [Ignore]
    public string Iniciais
    {
        get
        {
            if (string.IsNullOrWhiteSpace(Nome))
                return "LV";

            var partes = Nome.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (partes.Length == 1)
                return partes[0][..Math.Min(2, partes[0].Length)].ToUpperInvariant();

            return $"{char.ToUpperInvariant(partes[0][0])}{char.ToUpperInvariant(partes[1][0])}";
        }
    }

    [Ignore]
    public Color AvatarFundo => Color.FromArgb(PaletaAvatares[ObterIndiceCor()].Fundo);

    [Ignore]
    public Color AvatarTexto => Color.FromArgb(PaletaAvatares[ObterIndiceCor()].Texto);

    [Ignore]
    public string DataFormatada => DataCadastro.ToString("dd/MM/yyyy 'às' HH:mm");

    private int ObterIndiceCor()
    {
        int soma = 0;
        foreach (char c in Nome)
            soma += c;
        return Math.Abs(soma) % PaletaAvatares.Length;
    }
}