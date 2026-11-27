namespace Prova2Livros.Views;

public partial class CreditosPage : ContentPage
{
    public CreditosPage()
    {
        InitializeComponent();
    }

    private async void OnVoltarTapped(object? sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }

    private async void OnFecharClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}