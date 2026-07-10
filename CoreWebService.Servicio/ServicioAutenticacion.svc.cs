using System.Configuration;
using CoreWebService.LogicaNegocio.Servicios;
using CoreWebService.Modelos;

namespace CoreWebService.Servicio
{
    public class ServicioAutenticacion : IServicioAutenticacion
    {
        private readonly UsuarioServicio _usuarioServicio;

        public ServicioAutenticacion()
        {
            string cadenaConexion =
                ConfigurationManager
                    .ConnectionStrings["CoreWebServiceDb"]
                    .ConnectionString;

            _usuarioServicio = new UsuarioServicio(cadenaConexion);
        }

        public RespuestaAutenticacion Autenticar(
            SolicitudAutenticacion solicitud)
        {
            if (solicitud == null)
            {
                return new RespuestaAutenticacion
                {
                    Exito = false,
                    Mensaje = "Solicitud inválida."
                };
            }

            Usuario usuario = _usuarioServicio.Autenticar(
                solicitud.Usuario,
                solicitud.Contrasena
            );

            if (usuario == null)
            {
                return new RespuestaAutenticacion
                {
                    Exito = false,
                    Mensaje = "Usuario y/o contraseña incorrectos."
                };
            }

            return new RespuestaAutenticacion
            {
                Exito = true,
                Mensaje = "Autenticación realizada correctamente.",
                IdUsuario = usuario.IdUsuario,
                NombreCompleto = usuario.NombreCompleto,
                Rol = usuario.Rol
            };
        }
    }
}