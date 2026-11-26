
using FITFINAL.Services;

namespace FITFINAL.Views;

public partial class CreateAccountPage : ContentPage
{
    private readonly AuthService authService = new AuthService();

    public CreateAccountPage()
    {
        InitializeComponent();
    }

    private async void OnRegistrarClicked(object sender, EventArgs e)
    {
        string usuario = UsuarioEntry.Text ?? "";
        string password = PasswordEntry.Text ?? "";
        string confirmar = ConfirmarPasswordEntry.Text ?? "";

        if (string.IsNullOrWhiteSpace(usuario) ||
            string.IsNullOrWhiteSpace(password) ||
            string.IsNullOrWhiteSpace(confirmar))
        {
            MensajeLabel.Text = "Completa todos los campos.";
            return;
        }

        if (password.Length < 8)
        {
            MensajeLabel.Text =
                "La contraseña debe tener al menos 8 caracteres.";
            return;
        }

        if (password != confirmar)
        {
            MensajeLabel.Text = "Las contraseñas no coinciden.";
            return;
        }

        if (authService.ExisteUsuario())
        {
            MensajeLabel.Text =
                "Ya existe una cuenta en este dispositivo.";
            return;
        }

        try
        {
            bool registrado = await authService.RegistrarAsync(
                usuario, password);

            if (registrado)
            {
                await DisplayAlert(
                    "Cuenta creada",
                    "Tu cuenta se registró correctamente. Ya puedes iniciar sesión.",
                    "Aceptar");

                await Navigation.PopAsync();
            }
        }
        catch (Exception)
        {
            MensajeLabel.Text =
                "No se pudo guardar la cuenta. Intenta nuevamente.";
        }
    }
}
