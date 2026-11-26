
using System.Security.Cryptography;
using System.Text;
using Microsoft.Maui.Storage;

namespace FITFINAL.Services
{
    public class AuthService
    {
        private const string UserKey = "fitfinal_user";
        private const string SaltKey = "fitfinal_salt";
        private const string PasswordKey = "fitfinal_password_hash";

        public bool ExisteUsuario()
        {
            return Preferences.ContainsKey(UserKey);
        }

        public async Task<bool> RegistrarAsync(
            string usuario, string password)
        {
            if (string.IsNullOrWhiteSpace(usuario) ||
                string.IsNullOrWhiteSpace(password))
                return false;

            if (ExisteUsuario())
                return false;

            byte[] salt = RandomNumberGenerator.GetBytes(16);
            string saltBase64 = Convert.ToBase64String(salt);
            string hash = HashPassword(password, salt);

            Preferences.Set(UserKey, usuario.Trim());

            await SecureStorage.SetAsync(SaltKey, saltBase64);
            await SecureStorage.SetAsync(PasswordKey, hash);

            return true;
        }

        public async Task<bool> LoginAsync(
            string usuario, string password)
        {
            if (!ExisteUsuario())
                return false;

            string usuarioGuardado = Preferences.Get(UserKey, "");

            if (!string.Equals(usuario.Trim(), usuarioGuardado,
                StringComparison.OrdinalIgnoreCase))
                return false;

            string saltBase64 =
                await SecureStorage.GetAsync(SaltKey);

            string hashGuardado =
                await SecureStorage.GetAsync(PasswordKey);

            if (string.IsNullOrEmpty(saltBase64) ||
                string.IsNullOrEmpty(hashGuardado))
                return false;

            byte[] salt = Convert.FromBase64String(saltBase64);
            string hashIngresado = HashPassword(password, salt);

            return CryptographicOperations.FixedTimeEquals(
                Convert.FromBase64String(hashGuardado),
                Convert.FromBase64String(hashIngresado));
        }

        private string HashPassword(string password, byte[] salt)
        {
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                100000,
                HashAlgorithmName.SHA256,
                32);

            return Convert.ToBase64String(hash);
        }

        public void CerrarSesion()
        {
            // Conserva la cuenta registrada.
        }
    }
}
