using CadastroClienteBTG.Models;
using CadastroClienteBTG.Services.Interfaces;
using CadastroClienteBTG.Views;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CadastroClienteBTG.ViewModels
{
    public class ClienteViewModel : BaseViewModel
    {
        private readonly IClienteService _clientService;
        private ObservableCollection<Cliente> _clientes;
        private Cliente _selectedClient;

        public ObservableCollection<Cliente> Clientes
        {
            get => _clientes;
            set => SetProperty(ref _clientes, value);
        }

        public ClienteViewModel(IClienteService clientService)
        {
            _clientService = clientService;
            Clientes = new ObservableCollection<Cliente>();
        }
        public async Task LoadClientsAsync()
        {
            if (IsBusy)
                return;

            try
            {
                IsBusy = true;

                var clients = await _clientService.GetClientsAsync();
                Clientes.Clear();
                foreach (var client in clients)
                {
                    Clientes.Add(client);
                }
            }
            finally
            {
                IsBusy = false;
            }
        }
        public async Task GoToClienteDetalheAsync(Cliente client = null)
        {
            if (client == null)
            {
                // Criar novo cliente
                await Shell.Current.GoToAsync($"{nameof(ClienteDetalhePage)}");
            }
            else
            {
                // Editar cliente existente - passa o cliente como parâmetro na navegação
                await Shell.Current.GoToAsync($"{nameof(ClienteDetalhePage)}", 
                    new Dictionary<string, object>
                    {
                        { "Cliente", client }
                    });
            }
        }
        public async Task DeleteClientAsync(Cliente client)
        {
            if (client == null)
                return;

            bool answer = await Application.Current.MainPage.DisplayAlert(
                "Confirmar exclusão",
                $"Deseja realmente excluir o cliente {client.FullName}?",
                "Sim", "Não");

            if (answer)
            {
                await _clientService.DeleteClientAsync(client.Id);
                await LoadClientsAsync();
            }
        }

    }
}
