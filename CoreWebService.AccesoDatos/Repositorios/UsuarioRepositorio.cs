// importa las clases necesarias para trabajar con mysql
using MySql.Data.MySqlClient;

// importa la clase base que permite crear conexiones a la base de datos
using CoreWebService.AccesoDatos.Infraestructura;

// importa el modelo usuario
using CoreWebService.Modelos;

namespace CoreWebService.AccesoDatos.Repositorios
{
    // repositorio encargado de consultar y actualizar datos de usuarios
    public class UsuarioRepositorio : RepositorioBase
    {
        // recibe la cadena de conexion y la envia a la clase base
        public UsuarioRepositorio(string cadenaConexion)
            : base(cadenaConexion)
        {
        }

        // busca un usuario por su nombre de usuario
        public Usuario ObtenerUsuario(string usuario)
        {
            // crea y libera automaticamente la conexion
            using (var conexion = CrearConexion())

            // crea y libera automaticamente el comando sql
            using (var comando = conexion.CreateCommand())
            {
                // consulta los datos del usuario y su rol
                comando.CommandText = @"
                    SELECT
                        u.id_usuario,
                        u.nombre_usuario,
                        u.nombre_completo,
                        u.contrasena,
                        u.estado,
                        u.intentos_fallidos,
                        r.nombre_rol
                    FROM usuario AS u
                    LEFT JOIN usuario_rol AS ur
                        ON ur.id_usuario = u.id_usuario
                    LEFT JOIN rol AS r
                        ON r.id_rol = ur.id_rol
                    WHERE u.nombre_usuario = @usuario
                    LIMIT 1;";

                // agrega el nombre de usuario como parametro para evitar sql injection
                comando.Parameters.Add(
                    "@usuario",
                    MySqlDbType.VarChar
                ).Value = usuario;

                // abre la conexion con la bd
                conexion.Open();

                // ejecuta la consulta y obtiene los resultados
                using (var lector = comando.ExecuteReader())
                {
                    // si no se encontro ningun usuario devuelve null
                    if (!lector.Read())
                    {
                        return null;
                    }

                    // obtiene la posicion de cada columna
                    int posicionNombreCompleto =
                        lector.GetOrdinal("nombre_completo");

                    int posicionContrasena =
                        lector.GetOrdinal("contrasena");

                    int posicionEstado =
                        lector.GetOrdinal("estado");

                    int posicionRol =
                        lector.GetOrdinal("nombre_rol");

                    int posicionIntentos =
                        lector.GetOrdinal("intentos_fallidos");

                    // obtiene el estado actual del usuario
                    string estado =
                        lector.IsDBNull(posicionEstado)
                            ? string.Empty
                            : lector.GetString(posicionEstado);

                    // crea y devuelve un objeto usuario con los datos encontrados
                    return new Usuario
                    {
                        // obtiene el id del usuario
                        IdUsuario =
                            lector.GetInt32("id_usuario"),

                        // obtiene el nombre usado para iniciar sesion
                        UsuarioLogin =
                            lector.GetString("nombre_usuario"),

                        // obtiene el nombre completo del usuario
                        NombreCompleto =
                            lector.IsDBNull(posicionNombreCompleto)
                                ? string.Empty
                                : lector.GetString(posicionNombreCompleto),

                        // obtiene la contrasena encriptada guardada en la base de datos
                        Contrasena =
                            lector.IsDBNull(posicionContrasena)
                                ? string.Empty
                                : lector.GetString(posicionContrasena),

                        // valida si el usuario tiene un rol asignado
                        Rol =
                            lector.IsDBNull(posicionRol)
                                ? "Sin rol"
                                : lector.GetString(posicionRol),

                        // convierte el estado activo en un valor verdadero o falso
                        Activo =
                            estado == "Activo",

                        // obtiene la cantidad de intentos fallidos
                        Intentos =
                            lector.IsDBNull(posicionIntentos)
                                ? 0
                                : lector.GetInt32(posicionIntentos)
                    };
                }
            }
        }

        // aumenta en uno la cantidad de intentos fallidos del usuario
        public void IncrementarIntentosFallidos(int idUsuario)
        {
            // crea y libera automaticamente la conexion
            using (var conexion = CrearConexion())

            // crea y libera automaticamente el comando sql
            using (var comando = conexion.CreateCommand())
            {
                // actualiza la cantidad de intentos fallidos
                comando.CommandText = @"
                    UPDATE usuario
                    SET intentos_fallidos = intentos_fallidos + 1
                    WHERE id_usuario = @idUsuario;";

                // agrega el id del usuario como parametro
                comando.Parameters.Add(
                    "@idUsuario",
                    MySqlDbType.Int32
                ).Value = idUsuario;

                // abre la conexion
                conexion.Open();

                // ejecuta la actualizacion
                comando.ExecuteNonQuery();
            }
        }

        // reinicia los intentos fallidos cuando el usuario inicia sesion correctamente
        public void ReiniciarIntentosFallidos(int idUsuario)
        {
            // crea y libera automaticamente la conexion
            using (var conexion = CrearConexion())

            // crea y libera automaticamente el comando sql
            using (var comando = conexion.CreateCommand())
            {
                // coloca los intentos fallidos en cero
                comando.CommandText = @"
                    UPDATE usuario
                    SET intentos_fallidos = 0
                    WHERE id_usuario = @idUsuario;";

                // agrega el id del usuario como parametro
                comando.Parameters.Add(
                    "@idUsuario",
                    MySqlDbType.Int32
                ).Value = idUsuario;

                // abre la conexion
                conexion.Open();

                // ejecuta la actualizacion
                comando.ExecuteNonQuery();
            }
        }

        // cambia el estado del usuario a bloqueado
        public void BloquearUsuario(int idUsuario)
        {
            // crea y libera automaticamente la conexion
            using (var conexion = CrearConexion())

            // crea y libera automaticamente el comando sql
            using (var comando = conexion.CreateCommand())
            {
                // actualiza el estado del usuario
                comando.CommandText = @"
                    UPDATE usuario
                    SET estado = 'Bloqueado'
                    WHERE id_usuario = @idUsuario;";

                // agrega el id del usuario como parametro
                comando.Parameters.Add(
                    "@idUsuario",
                    MySqlDbType.Int32
                ).Value = idUsuario;

                // abre la conexion
                conexion.Open();

                // ejecuta la actualizacion
                comando.ExecuteNonQuery();
            }
        }
    }
}