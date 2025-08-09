using CadastroClienteBTG.Models;
using CadastroClienteBTG.ViewModels;
using System.Diagnostics;

namespace CadastroClienteBTG.Views;

public partial class ClienteDetalhePage : ContentPage, IQueryAttributable
{
    private ClienteDetalheViewModel _viewModel;
    
    public ClienteDetalhePage(ClienteDetalheViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
    }
    
    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.ContainsKey("Cliente") && query["Cliente"] is Cliente cliente)
        {            
            _viewModel.SetCliente(cliente);
        }
    }
    
    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (_viewModel != null)
        {
            _viewModel.OnAppearing();
        }
    }
}