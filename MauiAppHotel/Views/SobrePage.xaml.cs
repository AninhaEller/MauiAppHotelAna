namespace MauiAppHotel.Views;

public partial class SobrePage : ContentPage
{
    public SobrePage()
    {
        InitializeComponent(); // Este método é gerado automaticamente
    }

    private async void Voltar_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}