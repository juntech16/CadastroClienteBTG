using CadastroClienteBTG.Views;

namespace CadastroClienteBTG
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            
            Routing.RegisterRoute(nameof(ClientePage), typeof(ClientePage));
            Routing.RegisterRoute(nameof(ClienteDetalhePage), typeof(ClienteDetalhePage));
        }
    }
}
