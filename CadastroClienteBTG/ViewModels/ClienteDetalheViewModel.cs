using CadastroClienteBTG.Models;
using CadastroClienteBTG.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace CadastroClienteBTG.ViewModels
{
    public class ClienteDetalheViewModel : BaseViewModel
    {
        private readonly IClienteService _clientService;
        private string _name;
        private string _lastname;
        private string _ageText; 
        private string _address;
        private bool _isNewClient;
        private Cliente _client;
        private string _errorMessage;

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        public string Name
        {
            get => _name;
            set => SetProperty(ref _name, value);
        }

        public string Lastname
        {
            get => _lastname;
            set => SetProperty(ref _lastname, value);
        }

        public string AgeText
        {
            get => _ageText;
            set => SetProperty(ref _ageText, value);
        }

        public string Address
        {
            get => _address;
            set => SetProperty(ref _address, value);
        }

        public Cliente Cliente
        {
            get => _client;
            private set
            {
                _client = value;
                LoadClient();
            }
        }
        
        public void SetCliente(Cliente cliente)
        {
            _isNewClient = false;
            _client = cliente;
            Title = "Editar Cliente";
            LoadClient();
        }
        
        public void OnAppearing()
        {
          
        }
        private void LoadClient()
        {
            if (_client == null)
                return;

            Name = _client.Name;
            Lastname = _client.Lastname;
            AgeText = _client.Age.ToString();
            Address = _client.Address;
        }
        public string ErrorMessage
        {
            get => _errorMessage;
            set => SetProperty(ref _errorMessage, value);
        }

        public ClienteDetalheViewModel(IClienteService clientService)
        {
            _clientService = clientService;
            _isNewClient = true;

            Title = "Novo Cliente";
            _client = new Cliente();

            SaveCommand = new Command(async () => await SaveClientAsync());
            CancelCommand = new Command(async () => await GoBackAsync());
        }

        public ClienteDetalheViewModel(IClienteService clientService, Cliente client)
        {
            _clientService = clientService;
            _isNewClient = false;

            Title = "Editar Cliente";
            _client = client;
            LoadClient();

            SaveCommand = new Command(async () => await SaveClientAsync());
            CancelCommand = new Command(async () => await GoBackAsync());
        }

        private bool ValidateData()
        {
            ErrorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(Name))
            {
                ErrorMessage = "Nome é obrigatório";
                return false;
            }

            if (string.IsNullOrWhiteSpace(Lastname))
            {
                ErrorMessage = "Sobrenome é obrigatório";
                return false;
            }

            if (string.IsNullOrWhiteSpace(AgeText))
            {
                ErrorMessage = "Idade é obrigatória";
                return false;
            }

            if (!int.TryParse(AgeText, out int age))
            {
                ErrorMessage = "Idade deve ser um número válido";
                return false;
            }

            if (age <= 0 || age > 120)
            {
                ErrorMessage = "Idade deve estar entre 1 e 120 anos";
                return false;
            }

            if (string.IsNullOrWhiteSpace(Address))
            {
                ErrorMessage = "Endereço é obrigatório";
                return false;
            }

            return true;
        }

        private async Task SaveClientAsync()
        {
            if (!ValidateData())
                return;

            _client.Name = Name;
            _client.Lastname = Lastname;
            _client.Age = int.Parse(AgeText);
            _client.Address = Address;

            if (_isNewClient)
            {
                await _clientService.AddClientAsync(_client);
            }
            else
            {
                await _clientService.UpdateClientAsync(_client);
            }

            await GoBackAsync();
        }

        private async Task GoBackAsync()
        {
            await Shell.Current.GoToAsync("..");
        }
    }
}
