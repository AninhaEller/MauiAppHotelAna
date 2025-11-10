namespace MauiAppHotel.Views;

public partial class HospedagemContratada : ContentPage
{
    public HospedagemContratada()
    {
        InitializeComponent();
    }

    private async void IrParaSobre_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new SobrePage());
    }

    private void Button_Clicked(object sender, EventArgs e)
    {
        // Exemplo: voltar para a página anterior
        Navigation.PopAsync();
    }
}