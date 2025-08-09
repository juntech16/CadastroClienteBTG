using CadastroClienteBTG.Models;
using CadastroClienteBTG.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CadastroClienteBTG.Services
{
    public class ClienteService : IClienteService
    {
        private readonly DatabaseService _databaseService;

        public ClienteService(DatabaseService databaseService)
        {
            _databaseService = databaseService;
        }

        public async Task<IEnumerable<Cliente>> GetClientsAsync()
        {
            return await _databaseService.GetClients();
        }

        public async Task<Cliente> GetClientByIdAsync(Guid id)
        {
            return await _databaseService.GetClient(id);
        }

        public async Task AddClientAsync(Cliente client)
        {
            if (client == null)
                throw new ArgumentNullException(nameof(client));

            await _databaseService.SaveClient(client);
        }

        public async Task UpdateClientAsync(Cliente client)
        {
            if (client == null)
                throw new ArgumentNullException(nameof(client));

            var existingClient = await _databaseService.GetClient(client.Id);
            if (existingClient == null)
                throw new InvalidOperationException($"Cliente com ID {client.Id} não encontrado.");

            await _databaseService.SaveClient(client);
        }

        public async Task DeleteClientAsync(Guid id)
        {
            await _databaseService.DeleteClient(id);
        }
    }
}
