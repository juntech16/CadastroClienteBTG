using CadastroClienteBTG.Models;
using CadastroClienteBTG.ViewModels;

namespace CadastroClienteBTG.Views;

public partial class ClientePage : ContentPage
{
    private ClienteViewModel _viewModel;
    public ClientePage(ClienteViewModel viewModel)
	{
		InitializeComponent();

        _viewModel = viewModel;
        BindingContext = _viewModel;
    }
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadClientsAsync();
    }
    private async void BtnEditar_Clicked(object sender, EventArgs e)
    {
        Button button = (Button)sender;
        Cliente cliente = (Cliente)button.CommandParameter;
        await _viewModel.GoToClienteDetalheAsync(cliente);
    }

    private async void BtnExcluir_Clicked(object sender, EventArgs e)
    {
        Button button = (Button)sender;
        Cliente cliente = (Cliente)button.CommandParameter;
        await _viewModel.DeleteClientAsync(cliente);
    }
    
    private async void BtnAdicionar_Clicked(object sender, EventArgs e)
    {
        await _viewModel.GoToClienteDetalheAsync();
    }
}