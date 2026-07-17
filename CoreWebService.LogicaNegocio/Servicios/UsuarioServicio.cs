using CoreWebService.AccesoDatos.Repositorios;
using CoreWebService.Modelos;

namespace CoreWebService.LogicaNegocio.Servicios
{
    // servicio encargado de la logica de autenticacion
    public class UsuarioServicio
    {
        // cantidad maxima de intentos permitidos
        private const int MaximoIntentos = 3;

        // repositorio utilizado para consultar y actualizar usuarios
        private readonly UsuarioRepositorio _usuarioRepositorio;

        // servicio utilizado para validar contrasenas
        private readonly PasswordService _passwordService;

        // servicio utilizado para registrar acciones en la bitacora
        private readonly BitacoraServicio _bitacoraServicio;

        // constructor del servicio
        public UsuarioServicio(string cadenaConexion)
        {
            // crea el repositorio de usuarios
            _usuarioRepositorio =
                new UsuarioRepositorio(cadenaConexion);

            // crea el servicio de contrasenas
            _passwordService =
                new PasswordService();

            // crea el servicio de bitacora
            _bitacoraServicio =
                new BitacoraServicio(cadenaConexion);
        }

        // autentica al usuario con su nombre de usuario y contrasena
        public Usuario Autenticar(
            string usuario,
            string contrasena)
        {
            // valida que los datos no esten vacios
            if (string.IsNullOrWhiteSpace(usuario) ||
                string.IsNullOrWhiteSpace(contrasena))
            {
                return null;
            }

            // busca el usuario en la base de datos
            Usuario usuarioEncontrado =
                _usuarioRepositorio.ObtenerUsuario(usuario);

            // si el usuario no existe devuelve null
            if (usuarioEncontrado == null)
            {
                return null;
            }

            // si el usuario no esta activo no permite el ingreso
            if (!usuarioEncontrado.Activo)
            {
                return null;
            }

            // verifica la contrasena digitada
            bool contrasenaCorrecta =
                _passwordService.Verificar(
                    contrasena,
                    usuarioEncontrado.Contrasena
                );

            // procesa una contrasena incorrecta
            if (!contrasenaCorrecta)
            {
                // calcula cuantos intentos tendra el usuario
                int nuevosIntentos =
                    usuarioEncontrado.Intentos + 1;

                // aumenta el contador en la base de datos
                _usuarioRepositorio
                    .IncrementarIntentosFallidos(
                        usuarioEncontrado.IdUsuario
                    );

                // registra el intento fallido indicando el modulo
                _bitacoraServicio.Registrar(
                    usuarioEncontrado.IdUsuario,
                    "CORE - servicio de autenticacion - intento de inicio de sesion fallido."
                );

                // bloquea al usuario al alcanzar el maximo
                if (nuevosIntentos >= MaximoIntentos)
                {
                    // cambia el estado a bloqueado
                    _usuarioRepositorio
                        .BloquearUsuario(
                            usuarioEncontrado.IdUsuario
                        );

                    // registra el bloqueo indicando el modulo
                    _bitacoraServicio.Registrar(
                        usuarioEncontrado.IdUsuario,
                        "CORE - servicio de autenticacion - usuario bloqueado por exceder el numero de intentos fallidos."
                    );
                }

                // devuelve null porque la autenticacion fallo
                return null;
            }

            // reinicia los intentos despues de un ingreso correcto
            _usuarioRepositorio
                .ReiniciarIntentosFallidos(
                    usuarioEncontrado.IdUsuario
                );

            // actualiza el objeto en memoria
            usuarioEncontrado.Intentos = 0;

            // registra el inicio de sesion exitoso indicando el modulo
            _bitacoraServicio.Registrar(
                usuarioEncontrado.IdUsuario,
                "CORE - servicio de autenticacion - inicio de sesion exitoso."
            );

            // devuelve el usuario autenticado
            return usuarioEncontrado;
        }
    }
}