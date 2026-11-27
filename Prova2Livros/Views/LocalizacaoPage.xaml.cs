using System.Globalization;
using System.Text.Json;

namespace Prova2Livros.Views;

public partial class LocalizacaoPage : ContentPage
{
    private static readonly HttpClient _httpClient = new()
    {
        Timeout = TimeSpan.FromSeconds(5)
    };

    private bool _mapaPronto;
    private Location? _localizacaoAtual;
    private string _ultimoModo = "Posição Atual";
    private string _ultimoEndereco = string.Empty;

    public LocalizacaoPage()
    {
        InitializeComponent();
        CarregarHtmlLeaflet();
    }

    private async void CarregarHtmlLeaflet()
    {
        using var stream = await FileSystem.OpenAppPackageFileAsync("mapa.html");
        using var reader = new StreamReader(stream);
        string html = await reader.ReadToEndAsync();

        MapaWebView.Source = new HtmlWebViewSource { Html = html };
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await ObterLocalizacaoAsync(usarUltimaConhecida: false);
    }

    private async void OnMapNavigated(object? sender, WebNavigatedEventArgs e)
    {
        _mapaPronto = true;
        if (_localizacaoAtual is not null)
        {
            await PlotarNoMapaAsync(_localizacaoAtual, _ultimoModo, _ultimoEndereco);
        }
    }

    private async void OnVoltarTapped(object? sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }

    private async void OnUltimaLocalizacaoClicked(object? sender, EventArgs e)
    {
        await ObterLocalizacaoAsync(usarUltimaConhecida: true);
    }

    private async void OnAtualizarLocalizacaoClicked(object? sender, EventArgs e)
    {
        await ObterLocalizacaoAsync(usarUltimaConhecida: false);
    }

    private async Task ObterLocalizacaoAsync(bool usarUltimaConhecida)
    {
        AlternarCarregamento(true);
        StatusLabel.Text = usarUltimaConhecida
            ? "Consultando última localização conhecida..."
            : "Obtendo coordenadas atuais via GPS...";

        try
        {
            var status = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();
            if (status != PermissionStatus.Granted)
            {
                status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
            }

            if (status != PermissionStatus.Granted)
            {
                StatusLabel.Text = "Permissão de localização negada.";
                await DisplayAlertAsync(
                    "Permissão Necessária",
                    "Conceda permissão de localização para exibir sua posição no mapa.",
                    "OK");
                return;
            }

            Location? location;
            if (usarUltimaConhecida)
            {
                location = await Geolocation.Default.GetLastKnownLocationAsync();
                _ultimoModo = "Última Localização Conhecida";
            }
            else
            {
                var request = new GeolocationRequest(GeolocationAccuracy.Best, TimeSpan.FromSeconds(10));
                location = await Geolocation.Default.GetLocationAsync(request);
                _ultimoModo = "Localização Atual (GPS)";
            }

            if (location is null)
            {
                StatusLabel.Text = "Nenhuma coordenada disponível no momento.";
                await DisplayAlertAsync(
                    "Localização Indisponível",
                    "Não foi possível obter a localização. Verifique se o GPS está ativado.",
                    "OK");
                return;
            }

            _localizacaoAtual = location;
            AtualizarPainelTelemetria(location);
            AbrirMapaNativoBtn.IsEnabled = true;

            EnderecoLabel.Text = "Identificando endereço aproximado...";
            _ultimoEndereco = await ObterEnderecoAproximadoAsync(location);
            EnderecoLabel.Text = _ultimoEndereco;

            if (_mapaPronto)
            {
                await PlotarNoMapaAsync(location, _ultimoModo, _ultimoEndereco);
            }
        }
        catch (FeatureNotSupportedException)
        {
            StatusLabel.Text = "GPS não suportado neste dispositivo.";
        }
        catch (FeatureNotEnabledException)
        {
            StatusLabel.Text = "Serviço de localização desativado.";
            await DisplayAlertAsync(
                "GPS Desativado",
                "Ative os Serviços de Localização nas configurações do dispositivo.",
                "OK");
        }
        catch (PermissionException)
        {
            StatusLabel.Text = "Sem permissão de acesso ao GPS.";
        }
        catch (Exception ex)
        {
            StatusLabel.Text = "Erro ao consultar localização.";
            await DisplayAlertAsync("Erro de Localização", ex.Message, "OK");
        }
        finally
        {
            AlternarCarregamento(false);
        }
    }

    private void AtualizarPainelTelemetria(Location loc)
    {
        LatitudeLabel.Text = loc.Latitude.ToString("F6", CultureInfo.InvariantCulture);
        LongitudeLabel.Text = loc.Longitude.ToString("F6", CultureInfo.InvariantCulture);
        PrecisaoLabel.Text = loc.Accuracy.HasValue
            ? $"± {loc.Accuracy.Value:F1} m"
            : "N/D";
        ProvedorLabel.Text = loc.IsFromMockProvider
            ? "Fused (Simulado)"
            : "Fused / MAUI Sensors";
        StatusLabel.Text = $"{_ultimoModo} • {DateTime.Now:HH:mm:ss}";
    }

    private async Task<string> ObterEnderecoAproximadoAsync(Location loc)
    {
        try
        {
            var placemarks = await Geocoding.Default.GetPlacemarksAsync(loc.Latitude, loc.Longitude);
            var local = placemarks?.FirstOrDefault();
            if (local is not null)
            {
                var partes = new[]
                {
                    local.Thoroughfare,
                    local.SubLocality,
                    local.Locality ?? local.SubAdminArea,
                    local.AdminArea
                }
                .Where(p => !string.IsNullOrWhiteSpace(p))
                .Distinct();

                string enderecoNativo = string.Join(", ", partes);
                if (!string.IsNullOrWhiteSpace(enderecoNativo))
                    return enderecoNativo;
            }
        }
        catch
        {
        }

        try
        {
            string lat = loc.Latitude.ToString(CultureInfo.InvariantCulture);
            string lng = loc.Longitude.ToString(CultureInfo.InvariantCulture);
            string url = $"https://api.bigdatacloud.net/data/reverse-geocode-client?latitude={lat}&longitude={lng}&localityLanguage=pt";

            using var response = await _httpClient.GetAsync(url);
            if (response.IsSuccessStatusCode)
            {
                using var stream = await response.Content.ReadAsStreamAsync();
                using var doc = await JsonDocument.ParseAsync(stream);
                var root = doc.RootElement;

                string? bairro = root.TryGetProperty("locality", out var l) ? l.GetString() : null;
                string? cidade = root.TryGetProperty("city", out var c) ? c.GetString() : null;
                string? estado = root.TryGetProperty("principalSubdivision", out var e) ? e.GetString() : null;
                string? pais = root.TryGetProperty("countryName", out var p) ? p.GetString() : null;

                var partes = new[] { bairro, cidade, estado, pais }
                    .Where(x => !string.IsNullOrWhiteSpace(x))
                    .Distinct();

                string enderecoWeb = string.Join(", ", partes);
                if (!string.IsNullOrWhiteSpace(enderecoWeb))
                    return enderecoWeb;
            }
        }
        catch
        {
        }

        return "Endereço aproximado indisponível";
    }

    private async Task PlotarNoMapaAsync(Location loc, string titulo, string endereco)
    {
        string lat = loc.Latitude.ToString(CultureInfo.InvariantCulture);
        string lng = loc.Longitude.ToString(CultureInfo.InvariantCulture);
        string acc = (loc.Accuracy ?? 30.0).ToString(CultureInfo.InvariantCulture);

        string coords = $"Lat: {loc.Latitude.ToString("F5", CultureInfo.InvariantCulture)} | Lng: {loc.Longitude.ToString("F5", CultureInfo.InvariantCulture)}";
        string subtitulo = string.IsNullOrWhiteSpace(endereco) ? coords : $"{endereco}<br>{coords}";

        string tituloJs = JsonSerializer.Serialize(titulo);
        string subtituloJs = JsonSerializer.Serialize(subtitulo);

        await MapaWebView.EvaluateJavaScriptAsync(
            $"atualizarLocalizacao({lat}, {lng}, {acc}, {tituloJs}, {subtituloJs});");
    }

    private async void OnAbrirMapaNativoClicked(object? sender, EventArgs e)
    {
        if (_localizacaoAtual is null) return;

        var options = new MapLaunchOptions
        {
            Name = string.IsNullOrWhiteSpace(_ultimoEndereco) ? "Minha Localização Atual" : _ultimoEndereco,
            NavigationMode = NavigationMode.None
        };

        await Map.Default.OpenAsync(_localizacaoAtual, options);
    }

    private void AlternarCarregamento(bool carregando)
    {
        CarregandoIndicator.IsVisible = carregando;
        CarregandoIndicator.IsRunning = carregando;
        UltimaLocBtn.IsEnabled = !carregando;
        AtualizarLocBtn.IsEnabled = !carregando;
    }
}