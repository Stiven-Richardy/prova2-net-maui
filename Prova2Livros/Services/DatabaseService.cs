using System.Text;
using Prova2Livros.Models;
using SQLite;

namespace Prova2Livros.Services;

public class DatabaseService
{
    private const string NomeBanco = "prova2_livros.db3";
    private const SQLiteOpenFlags Flags =
        SQLiteOpenFlags.ReadWrite |
        SQLiteOpenFlags.Create |
        SQLiteOpenFlags.SharedCache;

    private readonly SemaphoreSlim _initLock = new(1, 1);
    private SQLiteAsyncConnection? _connection;

    private async Task<SQLiteAsyncConnection> ObterConexaoAsync()
    {
        if (_connection is not null)
            return _connection;

        await _initLock.WaitAsync();
        try
        {
            if (_connection is null)
            {
                string dbPath = Path.Combine(FileSystem.AppDataDirectory, NomeBanco);
                _connection = new SQLiteAsyncConnection(dbPath, Flags);
                await _connection.CreateTableAsync<Livro>();
            }
        }
        finally
        {
            _initLock.Release();
        }

        return _connection;
    }

    public static string NormalizarIsbn(string? isbn)
    {
        if (string.IsNullOrWhiteSpace(isbn))
            return string.Empty;

        var sb = new StringBuilder(13);
        foreach (char c in isbn.ToUpperInvariant())
        {
            if (sb.Length == 10 && sb[9] == 'X')
                break;

            if (char.IsDigit(c))
                sb.Append(c);
            else if (c == 'X' && sb.Length == 9)
                sb.Append(c);

            if (sb.Length == 13)
                break;
        }

        return sb.ToString();
    }

    public static string FormatarIsbn(string? isbn)
    {
        string d = NormalizarIsbn(isbn);
        if (d.Length <= 3) return d;
        if (d.Length <= 5) return $"{d[..3]}-{d[3..]}";
        if (d.Length <= 9) return $"{d[..3]}-{d[3..5]}-{d[5..]}";
        if (d.Length <= 12) return $"{d[..3]}-{d[3..5]}-{d[5..9]}-{d[9..]}";
        return $"{d[..3]}-{d[3..5]}-{d[5..9]}-{d[9..12]}-{d[12..]}";
    }

    public async Task<bool> ExisteIsbnAsync(string isbn, int ignorarId = 0)
    {
        string isbnAlvo = NormalizarIsbn(isbn);
        if (string.IsNullOrEmpty(isbnAlvo))
            return false;

        var db = await ObterConexaoAsync();
        var livros = await db.Table<Livro>().ToListAsync();

        return livros.Any(l =>
            l.Id != ignorarId &&
            string.Equals(NormalizarIsbn(l.Isbn), isbnAlvo, StringComparison.Ordinal));
    }

    public async Task<List<Livro>> ListarTodosAsync(bool maisRecentesPrimeiro = false)
    {
        var db = await ObterConexaoAsync();
        var query = db.Table<Livro>();

        return maisRecentesPrimeiro
            ? await query.OrderByDescending(l => l.DataCadastro).ToListAsync()
            : await query.OrderBy(l => l.Nome).ToListAsync();
    }

    public async Task<Livro?> ObterPorIdAsync(int id)
    {
        var db = await ObterConexaoAsync();
        return await db.Table<Livro>().FirstOrDefaultAsync(l => l.Id == id);
    }

    public async Task<int> SalvarAsync(Livro livro)
    {
        livro.Isbn = FormatarIsbn(livro.Isbn);

        if (await ExisteIsbnAsync(livro.Isbn, livro.Id))
            throw new InvalidOperationException("Já existe um livro cadastrado com este ISBN.");

        var db = await ObterConexaoAsync();
        if (livro.Id == 0)
        {
            livro.DataCadastro = DateTime.Now;
            return await db.InsertAsync(livro);
        }

        return await db.UpdateAsync(livro);
    }

    public async Task<int> ExcluirAsync(Livro livro)
    {
        var db = await ObterConexaoAsync();
        return await db.DeleteAsync(livro);
    }
}