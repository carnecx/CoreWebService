// importa las clases para obtener la configuracion del archivo web.config
using System.Configuration;

// importa la logica de negocio del servicio de usuarios
using CoreWebService.LogicaNegocio.Servicios;

// importa el modelo usuario
using CoreWebService.Modelos;

namespace CoreWebService.Servicio
{
    // implementa el servicio de autenticacion definido en la interfaz
    public class ServicioAutenticacion : IServicioAutenticacion
    {
        // instancia del servicio que contiene la logica de autenticacion
        private readonly UsuarioServicio _usuarioServicio;

        // constructor del servicio
        public ServicioAutenticacion()
        {
            // obtiene la cadena de conexion desde el archivo web.config
            string cadenaConexion =
                ConfigurationManager
                    .ConnectionStrings["CoreWebServiceDb"]
                    .ConnectionString;

            // crea una instancia del servicio de usuarios
            _usuarioServicio = new UsuarioServicio(cadenaConexion);
        }

        // metodo que recibe la solicitud de autenticacion
        public RespuestaAutenticacion Autenticar(
            SolicitudAutenticacion solicitud)
        {
            // valida que la solicitud no venga vacia
            if (solicitud == null)
            {
                return new RespuestaAutenticacion
                {
                    Exito = false,
                    Mensaje = "Solicitud inválida."
                };
            }

            // envia el usuario y la contrasena a la capa de logica
            Usuario usuario = _usuarioServicio.Autenticar(
                solicitud.Usuario,
                solicitud.Contrasena
            );

            // si el usuario no pudo autenticarse devuelve un mensaje de error
            if (usuario == null)
            {
                return new RespuestaAutenticacion
                {
                    Exito = false,
                    Mensaje = "Usuario y/o contraseña incorrectos."
                };
            }

            // si la autenticacion fue correcta devuelve los datos del usuario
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