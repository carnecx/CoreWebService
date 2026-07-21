// importa las clases para trabajar con excepciones
using System;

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
        // usuario utilizado cuando todavia no existe un usuario autenticado
        private const int IdUsuarioSistema = 1;

        // instancia del servicio que contiene la logica de autenticacion
        private readonly UsuarioServicio _usuarioServicio;

        // instancia del servicio utilizado para registrar acciones
        private readonly BitacoraServicio _bitacoraServicio;

        // constructor del servicio
        public ServicioAutenticacion()
        {
            // obtiene la cadena de conexion desde el archivo web.config
            string cadenaConexion =
                ConfigurationManager
                    .ConnectionStrings["CoreWebServiceDb"]
                    .ConnectionString;

            // crea una instancia del servicio de usuarios
            _usuarioServicio =
                new UsuarioServicio(cadenaConexion);

            // crea una instancia del servicio de bitacora
            _bitacoraServicio =
                new BitacoraServicio(cadenaConexion);
        }

        // metodo que recibe la solicitud de autenticacion
        public RespuestaAutenticacion Autenticar(
            SolicitudAutenticacion solicitud)
        {
            try
            {
                // valida que la solicitud no venga vacia
                if (solicitud == null)
                {
                    // crea el json de la solicitud invalida
                    string jsonSolicitud =
                        "{"
                        + "\"solicitud\":null,"
                        + "\"motivo\":\"solicitud de autenticacion vacia\""
                        + "}";

                    // registra la solicitud invalida
                    _bitacoraServicio.Registrar(
                        IdUsuarioSistema,
                        "CORE - servicio WCF de autenticacion - "
                        + "solicitud invalida. "
                        + jsonSolicitud
                    );

                    // devuelve la respuesta de error
                    return new RespuestaAutenticacion
                    {
                        Exito = false,
                        Mensaje = "Solicitud inválida."
                    };
                }

                // envia el usuario y la contrasena a la capa de logica
                Usuario usuario =
                    _usuarioServicio.Autenticar(
                        solicitud.Usuario,
                        solicitud.Contrasena
                    );

                // si el usuario no pudo autenticarse devuelve el mensaje de la logica
                if (usuario == null)
                {
                    return new RespuestaAutenticacion
                    {
                        Exito = false,
                        Mensaje =
                            _usuarioServicio.MensajeAutenticacion
                    };
                }

                // si la autenticacion fue correcta devuelve los datos del usuario
                return new RespuestaAutenticacion
                {
                    Exito = true,
                    Mensaje =
                        _usuarioServicio.MensajeAutenticacion,
                    IdUsuario = usuario.IdUsuario,
                    NombreCompleto = usuario.NombreCompleto,
                    Rol = usuario.Rol
                };
            }
            catch (Exception ex)
            {
                // crea el json con la informacion del error tecnico
                string jsonError =
                    "{"
                    + "\"modulo\":\"servicio WCF de autenticacion\","
                    + "\"metodo\":\"Autenticar\","
                    + "\"tipoError\":\""
                    + EscaparJson(ex.GetType().Name)
                    + "\","
                    + "\"mensaje\":\""
                    + EscaparJson(ex.Message)
                    + "\","
                    + "\"usuario\":\""
                    + EscaparJson(
                        solicitud == null
                            ? string.Empty
                            : solicitud.Usuario
                    )
                    + "\""
                    + "}";

                // registra el error tecnico
                // no se guarda la contrasena en la bitacora
                _bitacoraServicio.Registrar(
                    IdUsuarioSistema,
                    "CORE - error tecnico en el servicio WCF de autenticacion. "
                    + jsonError
                );

                // devuelve una respuesta controlada
                return new RespuestaAutenticacion
                {
                    Exito = false,
                    Mensaje =
                        "Ocurrió un error al procesar la autenticación."
                };
            }
        }

        // escapa caracteres especiales para formar un json valido
        private string EscaparJson(string valor)
        {
            // devuelve una cadena vacia cuando el valor es nulo
            if (valor == null)
            {
                return string.Empty;
            }

            // reemplaza caracteres especiales
            return valor
                .Replace("\\", "\\\\")
                .Replace("\"", "\\\"")
                .Replace("\r", "\\r")
                .Replace("\n", "\\n")
                .Replace("\t", "\\t");
        }
    }
}