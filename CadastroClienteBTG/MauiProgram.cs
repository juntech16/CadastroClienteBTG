using CadastroClienteBTG.Services;
using CadastroClienteBTG.Services.Interfaces;
using CadastroClienteBTG.ViewModels;
using CadastroClienteBTG.Views;
using Microsoft.Extensions.Logging;

namespace CadastroClienteBTG
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
    		builder.Logging.AddDebug();
#endif

            // Registrar serviços
            // Usando o serviço SQLite para persistir dados
            builder.Services.AddSingleton<DatabaseService>();
            builder.Services.AddSingleton<IClienteService, ClienteService>();
            
            // Caso queira usar o serviço em memória (sem persistir dados), comente as duas linhas acima e descomente a linha abaixo
            // builder.Services.AddSingleton<IClienteService, InMemoryClienteService>();
            
            // Registrar ViewModels
            builder.Services.AddTransient<ClienteViewModel>();
            builder.Services.AddTransient<ClienteDetalheViewModel>();
            
            // Registrar Views
            builder.Services.AddTransient<ClientePage>();
            builder.Services.AddTransient<ClienteDetalhePage>();
            
            return builder.Build();
        }
    }
}
