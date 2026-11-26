namespace FITFINAL
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
        }
        private async void OnCerrarSesionClicked(object sender, EventArgs e)
        {
            bool confirmar = await DisplayAlert(
                "Cerrar sesión",
                "¿Deseas cerrar tu sesión?",
                "Sí",
                "No");

            if (confirmar)
            {
                Application.Current!.MainPage =
                    new NavigationPage(new FITFINAL.Views.LoginPage());
            }
        }
    }

}
