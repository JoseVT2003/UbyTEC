using System.Security.Cryptography;
using System.Text;

namespace UbyApi.Services;

/// <summary>
/// Servicio para encriptación y validación de contraseñas
/// Implementa el estándar recomendado de PBKDF2 con SHA256
/// Cumple con el requisito: "Todos los passwords almacenados en la base de datos deben estar encriptados"
/// </summary>
public class EncryptionService
{
    private const int Iterations = 10000;
    private const int SaltSize = 16;
    private const int HashSize = 32;

    /// <summary>
    /// Encripta una contraseña usando PBKDF2 con SHA256
    /// </summary>
    /// <param name="password">Contraseña en texto plano</param>
    /// <returns>Contraseña encriptada en formato iteraciones:salt:hash</returns>
    public static string EncriptarPassword(string password)
    {
        if (string.IsNullOrWhiteSpace(password))
            throw new ArgumentException("La contraseña no puede estar vacía", nameof(password));

        // Generar un salt aleatorio
        byte[] salt = new byte[SaltSize];
        using (var rng = new RNGCryptoServiceProvider())
        {
            rng.GetBytes(salt);
        }

        // Derivar la clave usando PBKDF2
        using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256))
        {
            byte[] hash = pbkdf2.GetBytes(HashSize);

            // Combinar iteraciones, salt y hash en un string
            string saltStr = Convert.ToBase64String(salt);
            string hashStr = Convert.ToBase64String(hash);
            
            return $"{Iterations}:{saltStr}:{hashStr}";
        }
    }

    /// <summary>
    /// Verifica si una contraseña coincide con el hash almacenado
    /// </summary>
    /// <param name="password">Contraseña en texto plano</param>
    /// <param name="hash">Hash almacenado en formato iteraciones:salt:hash</param>
    /// <returns>true si la contraseña es correcta, false en caso contrario</returns>
    public static bool VerificarPassword(string password, string hash)
    {
        if (string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(hash))
            return false;

        try
        {
            // Separa los componentes del hash
            string[] parts = hash.Split(':');
            if (parts.Length != 3)
                return false;

            if (!int.TryParse(parts[0], out int iterations))
                return false;

            byte[] salt = Convert.FromBase64String(parts[1]);
            byte[] hashStored = Convert.FromBase64String(parts[2]);

            // Derivar la clave de la contraseña proporcionada
            using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA256))
            {
                byte[] hashNew = pbkdf2.GetBytes(HashSize);

                // Comparar el hash derivado con el almacenado
                return hashNew.SequenceEqual(hashStored);
            }
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// Encripta un texto usando AES-256
    /// Útil para encriptar datos sensibles como SINPE
    /// </summary>
    /// <param name="plainText">Texto a encriptar</param>
    /// <param name="encryptionKey">Clave de encriptación (debe tener exactamente 32 bytes para AES-256)</param>
    /// <returns>Texto encriptado en formato base64</returns>
    public static string EncriptarDatos(string plainText, byte[]? encryptionKey = null)
    {
        if (string.IsNullOrWhiteSpace(plainText))
            throw new ArgumentException("El texto no puede estar vacío", nameof(plainText));

        // Usar una clave por defecto si no se proporciona
        encryptionKey ??= Encoding.UTF8.GetBytes("CAMBIA_ESTA_CLAVE_AES_DE_32_CARACTERES_EXACTOS");

        if (encryptionKey.Length != 32)
            throw new ArgumentException("La clave de encriptación debe tener exactamente 32 bytes para AES-256");

        using (var aes = Aes.Create())
        {
            aes.Key = encryptionKey;
            aes.Mode = CipherMode.CBC;
            aes.Padding = PaddingMode.PKCS7;

            using (var encryptor = aes.CreateEncryptor(aes.Key, aes.IV))
            {
                byte[] plainBytes = Encoding.UTF8.GetBytes(plainText);
                byte[] encryptedBytes = encryptor.TransformFinalBlock(plainBytes, 0, plainBytes.Length);

                // Combinar IV + datos encriptados
                byte[] result = new byte[aes.IV.Length + encryptedBytes.Length];
                Buffer.BlockCopy(aes.IV, 0, result, 0, aes.IV.Length);
                Buffer.BlockCopy(encryptedBytes, 0, result, aes.IV.Length, encryptedBytes.Length);

                return Convert.ToBase64String(result);
            }
        }
    }

    /// <summary>
    /// Desencripta un texto previamente encriptado con EncriptarDatos
    /// </summary>
    /// <param name="encryptedText">Texto encriptado en formato base64</param>
    /// <param name="encryptionKey">Clave de desencriptación (debe ser la misma usada en la encriptación)</param>
    /// <returns>Texto desencriptado</returns>
    public static string DesencriptarDatos(string encryptedText, byte[]? encryptionKey = null)
    {
        if (string.IsNullOrWhiteSpace(encryptedText))
            throw new ArgumentException("El texto encriptado no puede estar vacío", nameof(encryptedText));

        // Usar una clave por defecto si no se proporciona
        encryptionKey ??= Encoding.UTF8.GetBytes("CAMBIA_ESTA_CLAVE_AES_DE_32_CARACTERES_EXACTOS");

        if (encryptionKey.Length != 32)
            throw new ArgumentException("La clave de encriptación debe tener exactamente 32 bytes para AES-256");

        try
        {
            byte[] buffer = Convert.FromBase64String(encryptedText);

            using (var aes = Aes.Create())
            {
                aes.Key = encryptionKey;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;

                // Extraer IV de los primeros 16 bytes
                byte[] iv = new byte[aes.IV.Length];
                Buffer.BlockCopy(buffer, 0, iv, 0, iv.Length);
                aes.IV = iv;

                // Extraer datos encriptados
                byte[] encryptedBytes = new byte[buffer.Length - iv.Length];
                Buffer.BlockCopy(buffer, iv.Length, encryptedBytes, 0, encryptedBytes.Length);

                using (var decryptor = aes.CreateDecryptor(aes.Key, aes.IV))
                {
                    byte[] decryptedBytes = decryptor.TransformFinalBlock(encryptedBytes, 0, encryptedBytes.Length);
                    return Encoding.UTF8.GetString(decryptedBytes);
                }
            }
        }
        catch (Exception ex)
        {
            throw new Exception($"Error al desencriptar datos: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Genera una contraseña aleatoria segura
    /// Útil para crear contraseñas temporales para nuevos usuariosVMy
    /// </summary>
    /// <param name="length">Longitud de la contraseña (mínimo 8 caracteres)</param>
    /// <returns>Contraseña aleatoria generada</returns>
    public static string GenerarPasswordAleatorio(int length = 12)
    {
        if (length < 8)
            throw new ArgumentException("La contraseña debe tener mínimo 8 caracteres", nameof(length));

        const string validChars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789!@#$%^&*";
        StringBuilder result = new StringBuilder();

        using (var rng = new RNGCryptoServiceProvider())
        {
            byte[] randomBytes = new byte[length];
            rng.GetBytes(randomBytes);

            foreach (byte randomByte in randomBytes)
            {
                result.Append(validChars[randomByte % validChars.Length]);
            }
        }

        return result.ToString();
    }
}
