namespace CadastroClienteBTG
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            var window = new Window(new AppShell());
            
            window.X = 0;
            window.Y = 0;
            window.Width = 1280;
            window.Height = 720;
            
            return window;
        }
    }
}