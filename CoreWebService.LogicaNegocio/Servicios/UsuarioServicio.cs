using CoreWebService.AccesoDatos.Repositorios;
using CoreWebService.Modelos;

namespace CoreWebService.LogicaNegocio.Servicios
{
    public class UsuarioServicio
    {
        private const int MaximoIntentos = 3;

        private readonly UsuarioRepositorio _usuarioRepositorio;
        private readonly PasswordService _passwordService;

        public UsuarioServicio(string cadenaConexion)
        {
            _usuarioRepositorio =
                new UsuarioRepositorio(cadenaConexion);

            _passwordService =
                new PasswordService();
        }

        public Usuario Autenticar(
            string usuario,
            string contrasena)
        {
            if (string.IsNullOrWhiteSpace(usuario) ||
                string.IsNullOrWhiteSpace(contrasena))
            {
                return null;
            }

            Usuario usuarioEncontrado =
                _usuarioRepositorio.ObtenerUsuario(usuario);

            if (usuarioEncontrado == null)
            {
                return null;
            }

            if (!usuarioEncontrado.Activo)
            {
                return null;
            }

            bool contrasenaCorrecta =
                _passwordService.Verificar(
                    contrasena,
                    usuarioEncontrado.Contrasena
                );

            if (!contrasenaCorrecta)
            {
                int nuevosIntentos =
                    usuarioEncontrado.Intentos + 1;

                _usuarioRepositorio
                    .IncrementarIntentosFallidos(
                        usuarioEncontrado.IdUsuario
                    );

                if (nuevosIntentos >= MaximoIntentos)
                {
                    _usuarioRepositorio
                        .BloquearUsuario(
                            usuarioEncontrado.IdUsuario
                        );
                }

                return null;
            }

            _usuarioRepositorio
                .ReiniciarIntentosFallidos(
                    usuarioEncontrado.IdUsuario
                );

            usuarioEncontrado.Intentos = 0;

            return usuarioEncontrado;
        }
    }
}