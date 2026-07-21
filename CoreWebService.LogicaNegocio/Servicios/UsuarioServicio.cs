using System;
using CoreWebService.AccesoDatos.Repositorios;
using CoreWebService.Modelos;

namespace CoreWebService.LogicaNegocio.Servicios
{
    // servicio encargado de la logica de autenticacion
    public class UsuarioServicio
    {
        // cantidad maxima de intentos permitidos
        private const int MaximoIntentos = 3;

        // usuario utilizado para registrar acciones cuando no existe un usuario identificado
        private const int IdUsuarioSistema = 1;

        // repositorio utilizado para consultar y actualizar usuarios
        private readonly UsuarioRepositorio _usuarioRepositorio;

        // servicio utilizado para validar contrasenas
        private readonly PasswordService _passwordService;

        // servicio utilizado para registrar acciones en la bitacora
        private readonly BitacoraServicio _bitacoraServicio;

        // mensaje que se devuelve despues del proceso de autenticacion
        public string MensajeAutenticacion { get; private set; }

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

            // mensaje inicial
            MensajeAutenticacion =
                "Usuario y/o contraseña incorrectos.";
        }

        // autentica al usuario con su nombre de usuario y contrasena
        public Usuario Autenticar(
            string usuario,
            string contrasena)
        {
            // mensaje predeterminado
            MensajeAutenticacion =
                "Usuario y/o contraseña incorrectos.";

            // guarda el usuario que se utilizara para registrar errores
            int idUsuarioBitacora = IdUsuarioSistema;

            try
            {
                // valida que los datos no esten vacios
                if (string.IsNullOrWhiteSpace(usuario) ||
                    string.IsNullOrWhiteSpace(contrasena))
                {
                    // crea el json con los datos permitidos
                    string jsonDatosVacios =
                        "{"
                        + "\"usuario\":\"" + EscaparJson(usuario) + "\","
                        + "\"motivo\":\"usuario o contrasena vacios\""
                        + "}";

                    // registra el intento con datos incompletos
                    _bitacoraServicio.Registrar(
                        IdUsuarioSistema,
                        "CORE - servicio de autenticacion - "
                        + "intento de inicio de sesion con datos incompletos. "
                        + jsonDatosVacios
                    );

                    MensajeAutenticacion =
                        "Debe completar el usuario y la contraseña.";

                    return null;
                }

                // elimina espacios del nombre de usuario
                usuario = usuario.Trim();

                // busca el usuario en la base de datos
                Usuario usuarioEncontrado =
                    _usuarioRepositorio.ObtenerUsuario(usuario);

                // si el usuario no existe registra el intento
                if (usuarioEncontrado == null)
                {
                    // crea el json sin incluir la contrasena
                    string jsonUsuarioNoExiste =
                        "{"
                        + "\"usuario\":\"" + EscaparJson(usuario) + "\","
                        + "\"motivo\":\"usuario no encontrado\""
                        + "}";

                    // registra el intento realizado
                    _bitacoraServicio.Registrar(
                        IdUsuarioSistema,
                        "CORE - servicio de autenticacion - "
                        + "intento de inicio de sesion con usuario inexistente. "
                        + jsonUsuarioNoExiste
                    );

                    MensajeAutenticacion =
                        "Usuario y/o contraseña incorrectos.";

                    return null;
                }

                // guarda el usuario real para los siguientes registros
                idUsuarioBitacora =
                    usuarioEncontrado.IdUsuario;

                // si el usuario no esta activo no permite el ingreso
                if (!usuarioEncontrado.Activo)
                {
                    // crea el json del usuario bloqueado
                    string jsonUsuarioInactivo =
                        "{"
                        + "\"idUsuario\":" + usuarioEncontrado.IdUsuario + ","
                        + "\"usuarioLogin\":\""
                        + EscaparJson(usuarioEncontrado.UsuarioLogin) + "\","
                        + "\"activo\":"
                        + ConvertirBooleanoJson(usuarioEncontrado.Activo) + ","
                        + "\"intentos\":"
                        + usuarioEncontrado.Intentos
                        + "}";

                    // registra el intento del usuario bloqueado
                    _bitacoraServicio.Registrar(
                        usuarioEncontrado.IdUsuario,
                        "CORE - servicio de autenticacion - "
                        + "intento de inicio de sesion de un usuario bloqueado. "
                        + jsonUsuarioInactivo
                    );

                    MensajeAutenticacion =
                        "El usuario se encuentra bloqueado.";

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
                    // guarda la cantidad anterior de intentos
                    int intentosAnteriores =
                        usuarioEncontrado.Intentos;

                    // calcula la nueva cantidad de intentos
                    int nuevosIntentos =
                        intentosAnteriores + 1;

                    // aumenta el contador en la base de datos
                    _usuarioRepositorio
                        .IncrementarIntentosFallidos(
                            usuarioEncontrado.IdUsuario
                        );

                    // crea el json anterior
                    string jsonAnteriorIntentos =
                        "{"
                        + "\"idUsuario\":" + usuarioEncontrado.IdUsuario + ","
                        + "\"usuarioLogin\":\""
                        + EscaparJson(usuarioEncontrado.UsuarioLogin) + "\","
                        + "\"intentos\":" + intentosAnteriores
                        + "}";

                    // crea el json actual
                    string jsonActualIntentos =
                        "{"
                        + "\"idUsuario\":" + usuarioEncontrado.IdUsuario + ","
                        + "\"usuarioLogin\":\""
                        + EscaparJson(usuarioEncontrado.UsuarioLogin) + "\","
                        + "\"intentos\":" + nuevosIntentos
                        + "}";

                    // registra la actualizacion de intentos
                    _bitacoraServicio.Registrar(
                        usuarioEncontrado.IdUsuario,
                        "CORE - servicio de autenticacion - "
                        + "actualizacion de intentos fallidos. "
                        + "Anterior: " + jsonAnteriorIntentos + " "
                        + "Actual: " + jsonActualIntentos
                    );

                    // registra el intento fallido
                    _bitacoraServicio.Registrar(
                        usuarioEncontrado.IdUsuario,
                        "CORE - servicio de autenticacion - "
                        + "intento de inicio de sesion fallido."
                    );

                    // bloquea al usuario al alcanzar el maximo
                    if (nuevosIntentos >= MaximoIntentos)
                    {
                        // crea el json anterior del estado
                        string jsonAnteriorBloqueo =
                            "{"
                            + "\"idUsuario\":" + usuarioEncontrado.IdUsuario + ","
                            + "\"usuarioLogin\":\""
                            + EscaparJson(usuarioEncontrado.UsuarioLogin) + "\","
                            + "\"activo\":true,"
                            + "\"intentos\":" + nuevosIntentos
                            + "}";

                        // cambia el estado a bloqueado
                        _usuarioRepositorio
                            .BloquearUsuario(
                                usuarioEncontrado.IdUsuario
                            );

                        // crea el json actual del estado
                        string jsonActualBloqueo =
                            "{"
                            + "\"idUsuario\":" + usuarioEncontrado.IdUsuario + ","
                            + "\"usuarioLogin\":\""
                            + EscaparJson(usuarioEncontrado.UsuarioLogin) + "\","
                            + "\"activo\":false,"
                            + "\"intentos\":" + nuevosIntentos
                            + "}";

                        // registra la actualizacion del estado
                        _bitacoraServicio.Registrar(
                            usuarioEncontrado.IdUsuario,
                            "CORE - servicio de autenticacion - "
                            + "usuario bloqueado por exceder el numero de intentos fallidos. "
                            + "Anterior: " + jsonAnteriorBloqueo + " "
                            + "Actual: " + jsonActualBloqueo
                        );

                        MensajeAutenticacion =
                            "El usuario se encuentra bloqueado por exceder los 3 intentos permitidos.";
                    }
                    else
                    {
                        MensajeAutenticacion =
                            "Usuario y/o contraseña incorrectos.";
                    }

                    // devuelve null porque la autenticacion fallo
                    return null;
                }

                // guarda los intentos anteriores
                int intentosAntesDelIngreso =
                    usuarioEncontrado.Intentos;

                // reinicia los intentos despues de un ingreso correcto
                _usuarioRepositorio
                    .ReiniciarIntentosFallidos(
                        usuarioEncontrado.IdUsuario
                    );

                // actualiza el objeto en memoria
                usuarioEncontrado.Intentos = 0;

                // registra el cambio solamente si tenia intentos fallidos
                if (intentosAntesDelIngreso > 0)
                {
                    // crea el json anterior
                    string jsonAnteriorReinicio =
                        "{"
                        + "\"idUsuario\":" + usuarioEncontrado.IdUsuario + ","
                        + "\"usuarioLogin\":\""
                        + EscaparJson(usuarioEncontrado.UsuarioLogin) + "\","
                        + "\"intentos\":" + intentosAntesDelIngreso
                        + "}";

                    // crea el json actual
                    string jsonActualReinicio =
                        "{"
                        + "\"idUsuario\":" + usuarioEncontrado.IdUsuario + ","
                        + "\"usuarioLogin\":\""
                        + EscaparJson(usuarioEncontrado.UsuarioLogin) + "\","
                        + "\"intentos\":0"
                        + "}";

                    // registra el reinicio de intentos
                    _bitacoraServicio.Registrar(
                        usuarioEncontrado.IdUsuario,
                        "CORE - servicio de autenticacion - "
                        + "reinicio de intentos fallidos. "
                        + "Anterior: " + jsonAnteriorReinicio + " "
                        + "Actual: " + jsonActualReinicio
                    );
                }

                // registra el inicio de sesion exitoso
                _bitacoraServicio.Registrar(
                    usuarioEncontrado.IdUsuario,
                    "CORE - servicio de autenticacion - "
                    + "inicio de sesion exitoso."
                );

                MensajeAutenticacion =
                    "Autenticación realizada correctamente.";

                // devuelve el usuario autenticado
                return usuarioEncontrado;
            }
            catch (Exception ex)
            {
                // crea el json con la informacion del error tecnico
                string jsonError =
                    "{"
                    + "\"modulo\":\"servicio de autenticacion\","
                    + "\"metodo\":\"Autenticar\","
                    + "\"tipoError\":\""
                    + EscaparJson(ex.GetType().Name) + "\","
                    + "\"mensaje\":\""
                    + EscaparJson(ex.Message) + "\","
                    + "\"usuario\":\""
                    + EscaparJson(usuario) + "\""
                    + "}";

                // registra el error tecnico sin guardar la contrasena
                _bitacoraServicio.Registrar(
                    idUsuarioBitacora,
                    "CORE - error tecnico en el servicio de autenticacion. "
                    + jsonError
                );

                MensajeAutenticacion =
                    "Ocurrió un error interno al intentar iniciar sesión.";

                // devuelve null para indicar que el ingreso fallo
                return null;
            }
        }

        // escapa caracteres especiales para crear un json valido
        private string EscaparJson(string valor)
        {
            // devuelve una cadena vacia cuando el valor es nulo
            if (valor == null)
            {
                return string.Empty;
            }

            // reemplaza los caracteres especiales
            return valor
                .Replace("\\", "\\\\")
                .Replace("\"", "\\\"")
                .Replace("\r", "\\r")
                .Replace("\n", "\\n")
                .Replace("\t", "\\t");
        }

        // convierte un valor booleano al formato utilizado por json
        private string ConvertirBooleanoJson(bool valor)
        {
            // json utiliza true y false en minuscula
            return valor ? "true" : "false";
        }
    }
}