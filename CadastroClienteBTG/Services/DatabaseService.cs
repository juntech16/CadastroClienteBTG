using CadastroClienteBTG.Models;
using SQLite;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CadastroClienteBTG.Services
{
    public class DatabaseService
    {
        private SQLiteAsyncConnection _database;

        public const string DatabaseFilename = "clients.db3";

        public static string DatabasePath
        {
            get
            {
                var basePath = FileSystem.AppDataDirectory;
                return Path.Combine(basePath, DatabaseFilename);
            }
        }

        public DatabaseService()
        {
        }

        private async Task InicializaDatabase()
        {
            if (_database != null)
                return;

            try
            {
                _database = new SQLiteAsyncConnection(DatabasePath);
                await _database.CreateTableAsync<Cliente>();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Erro ao inicializar o banco de dados: {ex.Message}");
            }
        }

        public async Task<List<Cliente>> GetClients()
        {
            await InicializaDatabase();
            return await _database.Table<Cliente>().ToListAsync();
        }

        public async Task<Cliente> GetClient(Guid id)
        {
            await InicializaDatabase();
            return await _database.Table<Cliente>()
                .Where(c => c.Id == id)
                .FirstOrDefaultAsync();
        }

        public async Task<int> SaveClient(Cliente client)
        {
            await InicializaDatabase();

            if (await GetClient(client.Id) != null)
            {
                return await _database.UpdateAsync(client);
            }
            else
            {
                return await _database.InsertAsync(client);
            }
        }

        public async Task<int> DeleteClient(Cliente client)
        {
            await InicializaDatabase();
            return await _database.DeleteAsync(client);
        }

        public async Task<int> DeleteClient(Guid id)
        {
            await InicializaDatabase();
            var client = await GetClient(id);
            if (client != null)
            {
                return await _database.DeleteAsync(client);
            }
            return 0;
        }
    }
}
