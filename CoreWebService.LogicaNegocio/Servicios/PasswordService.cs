using System;
using System.Text;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Engines;
using Org.BouncyCastle.Crypto.Modes;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Security;

namespace CoreWebService.LogicaNegocio.Servicios
{
    public class PasswordService
    {
        private const string Clave =
            "12345678901234567890123456789012";

        public string Encriptar(string texto)
        {
            byte[] key = Encoding.UTF8.GetBytes(Clave);
            byte[] nonce = new byte[12];

            SecureRandom random = new SecureRandom();
            random.NextBytes(nonce);

            byte[] textoBytes = Encoding.UTF8.GetBytes(texto);

            GcmBlockCipher cipher =
                new GcmBlockCipher(new AesEngine());

            AeadParameters parametros =
                new AeadParameters(
                    new KeyParameter(key),
                    128,
                    nonce,
                    null
                );

            cipher.Init(true, parametros);

            byte[] salida =
                new byte[cipher.GetOutputSize(textoBytes.Length)];

            int longitud = cipher.ProcessBytes(
                textoBytes,
                0,
                textoBytes.Length,
                salida,
                0
            );

            longitud += cipher.DoFinal(salida, longitud);

            int longitudTag = 16;
            int longitudCifrado = longitud - longitudTag;

            byte[] cifrado = new byte[longitudCifrado];
            byte[] tag = new byte[longitudTag];

            Array.Copy(
                salida,
                0,
                cifrado,
                0,
                longitudCifrado
            );

            Array.Copy(
                salida,
                longitudCifrado,
                tag,
                0,
                longitudTag
            );

            return Convert.ToBase64String(nonce)
                   + "."
                   + Convert.ToBase64String(cifrado)
                   + "."
                   + Convert.ToBase64String(tag);
        }

        public string Desencriptar(string textoEncriptado)
        {
            if (string.IsNullOrWhiteSpace(textoEncriptado))
            {
                throw new ArgumentException(
                    "La contraseña cifrada está vacía."
                );
            }

            string[] partes = textoEncriptado.Split('.');

            if (partes.Length != 3)
            {
                throw new FormatException(
                    "El formato de la contraseña cifrada no es válido."
                );
            }

            byte[] key = Encoding.UTF8.GetBytes(Clave);
            byte[] nonce = Convert.FromBase64String(partes[0]);
            byte[] cifrado = Convert.FromBase64String(partes[1]);
            byte[] tag = Convert.FromBase64String(partes[2]);

            byte[] entrada =
                new byte[cifrado.Length + tag.Length];

            Array.Copy(
                cifrado,
                0,
                entrada,
                0,
                cifrado.Length
            );

            Array.Copy(
                tag,
                0,
                entrada,
                cifrado.Length,
                tag.Length
            );

            GcmBlockCipher cipher =
                new GcmBlockCipher(new AesEngine());

            AeadParameters parametros =
                new AeadParameters(
                    new KeyParameter(key),
                    128,
                    nonce,
                    null
                );

            cipher.Init(false, parametros);

            byte[] salida =
                new byte[cipher.GetOutputSize(entrada.Length)];

            int longitud = cipher.ProcessBytes(
                entrada,
                0,
                entrada.Length,
                salida,
                0
            );

            longitud += cipher.DoFinal(salida, longitud);

            return Encoding.UTF8.GetString(
                salida,
                0,
                longitud
            );
        }

        public bool Verificar(
            string contrasenaDigitada,
            string contrasenaCifrada)
        {
            try
            {
                string contrasenaOriginal =
                    Desencriptar(contrasenaCifrada);

                return contrasenaDigitada ==
                       contrasenaOriginal;
            }
            catch
            {
                return false;
            }
        }
    }
}