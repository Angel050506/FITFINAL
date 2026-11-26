
using FITFINAL.Services;

namespace FITFINAL.Views;

public partial class LoginPage : ContentPage
{
    private readonly AuthService authService = new AuthService();

    public LoginPage()
    {
        InitializeComponent();
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        string usuario = UsuarioEntry.Text ?? "";
        string password = PasswordEntry.Text ?? "";

        if (string.IsNullOrWhiteSpace(usuario) ||
            string.IsNullOrWhiteSpace(password))
        {
            MensajeLabel.Text = "Completa todos los campos.";
            return;
        }

        try
        {
            bool correcto = await authService.LoginAsync(usuario, password);

            if (correcto)
            {
                MensajeLabel.Text = "";

                Application.Current!.MainPage = new AppShell();
            }
            else
            {
                MensajeLabel.Text = "Usuario o contraseña incorrectos.";
            }
        }
        catch (Exception)
        {
            MensajeLabel.Text = "Error al validar la cuenta.";
        }
    }

    private async void OnCrearCuentaClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new CreateAccountPage());
    }
}
