
using FITFINAL.Services;
using FITFINAL.ViewModels;

namespace FITFINAL.Views
{
    public partial class HomePage : ContentPage
    {
        public HomePage()
        {
            InitializeComponent();

            BindingContext = new HomeViewModel(DataService.Instance);
        }

        // =====================================================
        // NAVEGACIÓN
        // =====================================================

        // IR A PRESUPUESTO
        private async void OnVerPresupuestoClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("//budget");
        }

        // IR A REGISTRAR
        private async void OnRegistrarClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("//register");
        }

        // IR A METAS
        private async void OnMetasClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("//goals");
        }

        // IR A REPORTES
        private async void OnReportesClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("//reports");
        }

        // =====================================================
        // CERRAR SESIÓN
        // =====================================================

        private async void OnCerrarSesionClicked(object sender, EventArgs e)
        {
            bool confirmar = await DisplayAlert(
                "Cerrar sesión",
                "¿Deseas salir de tu cuenta?",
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
