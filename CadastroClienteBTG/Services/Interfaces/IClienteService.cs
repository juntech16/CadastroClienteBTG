using CadastroClienteBTG.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CadastroClienteBTG.Services.Interfaces
{
    public interface IClienteService
    {
        Task<IEnumerable<Cliente>> GetClientsAsync();
        Task<Cliente> GetClientByIdAsync(Guid id);
        Task AddClientAsync(Cliente client);
        Task UpdateClientAsync(Cliente client);
        Task DeleteClientAsync(Guid id);
    }
}
