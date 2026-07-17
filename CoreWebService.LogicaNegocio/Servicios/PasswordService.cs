// importa clases basicas de .net
using System;

// importa funciones para convertir texto a bytes y bytes a texto
using System.Text;

// importa las clases principales de bouncy castle
using Org.BouncyCastle.Crypto;

// importa el motor de cifrado aes
using Org.BouncyCastle.Crypto.Engines;

// importa el modo de cifrado gcm
using Org.BouncyCastle.Crypto.Modes;

// importa las clases para configurar la clave y los parametros
using Org.BouncyCastle.Crypto.Parameters;

// importa la clase para generar valores aleatorios seguros
using Org.BouncyCastle.Security;

namespace CoreWebService.LogicaNegocio.Servicios
{
    // servicio encargado de encriptar, desencriptar y verificar contrasenas
    public class PasswordService
    {
        // clave de 32 caracteres utilizada para trabajar con aes de 256 bits
        private const string Clave =
            "12345678901234567890123456789012";

        // recibe un texto normal y devuelve el texto encriptado
        public string Encriptar(string texto)
        {
            // convierte la clave de texto a un arreglo de bytes
            byte[] key = Encoding.UTF8.GetBytes(Clave);

            // crea un nonce de 12 bytes para el cifrado
            byte[] nonce = new byte[12];

            // crea un generador de valores aleatorios seguros
            SecureRandom random = new SecureRandom();

            // llena el nonce con valores aleatorios
            random.NextBytes(nonce);

            // convierte el texto original a bytes
            byte[] textoBytes = Encoding.UTF8.GetBytes(texto);

            // crea el cifrador gcm utilizando el algoritmo aes
            GcmBlockCipher cipher =
                new GcmBlockCipher(new AesEngine());

            // configura la clave, el tamano del tag y el nonce
            AeadParameters parametros =
                new AeadParameters(
                    new KeyParameter(key),
                    128,
                    nonce,
                    null
                );

            // inicializa el cifrador en modo de encriptacion
            cipher.Init(true, parametros);

            // crea el arreglo donde se guardara el resultado del cifrado
            byte[] salida =
                new byte[cipher.GetOutputSize(textoBytes.Length)];

            // procesa los bytes del texto original
            int longitud = cipher.ProcessBytes(
                textoBytes,
                0,
                textoBytes.Length,
                salida,
                0
            );

            // termina el proceso de cifrado y actualiza la longitud
            longitud += cipher.DoFinal(salida, longitud);

            // define que el tag de autenticacion tendra 16 bytes
            int longitudTag = 16;

            // calcula la longitud real del texto cifrado
            int longitudCifrado = longitud - longitudTag;

            // crea el arreglo para guardar solo el texto cifrado
            byte[] cifrado = new byte[longitudCifrado];

            // crea el arreglo para guardar el tag de autenticacion
            byte[] tag = new byte[longitudTag];

            // copia la parte del texto cifrado desde la salida
            Array.Copy(
                salida,
                0,
                cifrado,
                0,
                longitudCifrado
            );

            // copia la parte del tag desde la salida
            Array.Copy(
                salida,
                longitudCifrado,
                tag,
                0,
                longitudTag
            );

            // devuelve nonce, texto cifrado y tag separados por puntos
            return Convert.ToBase64String(nonce)
                   + "."
                   + Convert.ToBase64String(cifrado)
                   + "."
                   + Convert.ToBase64String(tag);
        }

        // recibe un texto encriptado y devuelve el texto original
        public string Desencriptar(string textoEncriptado)
        {
            // valida que el texto encriptado no este vacio
            if (string.IsNullOrWhiteSpace(textoEncriptado))
            {
                // genera un error si no se recibio una contrasena cifrada
                throw new ArgumentException(
                    "La contraseña cifrada está vacía."
                );
            }

            // separa el nonce, el texto cifrado y el tag
            string[] partes = textoEncriptado.Split('.');

            // valida que existan exactamente tres partes
            if (partes.Length != 3)
            {
                // genera un error si el formato no es correcto
                throw new FormatException(
                    "El formato de la contraseña cifrada no es válido."
                );
            }

            // convierte la clave a bytes
            byte[] key = Encoding.UTF8.GetBytes(Clave);

            // convierte el nonce de base64 a bytes
            byte[] nonce = Convert.FromBase64String(partes[0]);

            // convierte el texto cifrado de base64 a bytes
            byte[] cifrado = Convert.FromBase64String(partes[1]);

            // convierte el tag de base64 a bytes
            byte[] tag = Convert.FromBase64String(partes[2]);

            // crea un arreglo para unir el cifrado y el tag
            byte[] entrada =
                new byte[cifrado.Length + tag.Length];

            // copia el texto cifrado al arreglo de entrada
            Array.Copy(
                cifrado,
                0,
                entrada,
                0,
                cifrado.Length
            );

            // copia el tag despues del texto cifrado
            Array.Copy(
                tag,
                0,
                entrada,
                cifrado.Length,
                tag.Length
            );

            // crea el descifrador gcm utilizando aes
            GcmBlockCipher cipher =
                new GcmBlockCipher(new AesEngine());

            // configura la clave, el tamano del tag y el nonce
            AeadParameters parametros =
                new AeadParameters(
                    new KeyParameter(key),
                    128,
                    nonce,
                    null
                );

            // inicializa el cifrador en modo de desencriptacion
            cipher.Init(false, parametros);

            // crea el arreglo donde se guardara el texto original
            byte[] salida =
                new byte[cipher.GetOutputSize(entrada.Length)];

            // procesa los bytes cifrados
            int longitud = cipher.ProcessBytes(
                entrada,
                0,
                entrada.Length,
                salida,
                0
            );

            // termina el proceso de desencriptacion
            longitud += cipher.DoFinal(salida, longitud);

            // convierte los bytes desencriptados a texto y los devuelve
            return Encoding.UTF8.GetString(
                salida,
                0,
                longitud
            );
        }

        // compara la contrasena digitada con la contrasena cifrada
        public bool Verificar(
            string contrasenaDigitada,
            string contrasenaCifrada)
        {
            try
            {
                // desencripta la contrasena guardada en la base de datos
                string contrasenaOriginal =
                    Desencriptar(contrasenaCifrada);

                // compara la contrasena digitada con la original
                return contrasenaDigitada ==
                       contrasenaOriginal;
            }
            catch
            {
                // si ocurre un error durante la validacion devuelve falso
                return false;
            }
        }
    }
}