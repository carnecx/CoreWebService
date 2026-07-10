using MySql.Data.MySqlClient;
using CoreWebService.AccesoDatos.Infraestructura;
using CoreWebService.Modelos;

namespace CoreWebService.AccesoDatos.Repositorios
{
    public class UsuarioRepositorio : RepositorioBase
    {
        public UsuarioRepositorio(string cadenaConexion)
            : base(cadenaConexion)
        {
        }

        public Usuario ObtenerUsuario(string usuario)
        {
            using (var conexion = CrearConexion())
            using (var comando = conexion.CreateCommand())
            {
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

                comando.Parameters.Add(
                    "@usuario",
                    MySqlDbType.VarChar
                ).Value = usuario;

                conexion.Open();

                using (var lector = comando.ExecuteReader())
                {
                    if (!lector.Read())
                    {
                        return null;
                    }

                    string estado = lector.GetString("estado");

                    return new Usuario
                    {
                        IdUsuario = lector.GetInt32("id_usuario"),
                        UsuarioLogin = lector.GetString("nombre_usuario"),
                        NombreCompleto = lector.GetString("nombre_completo"),
                        Contrasena = lector.GetString("contrasena"),

                        Rol = lector.IsDBNull(
                            lector.GetOrdinal("nombre_rol")
                        )
                            ? "Sin rol"
                            : lector.GetString("nombre_rol"),

                        Activo = estado == "Activo",
                        Intentos = lector.GetInt32("intentos_fallidos")
                    };
                }
            }
        }

        public void IncrementarIntentosFallidos(int idUsuario)
        {
            using (var conexion = CrearConexion())
            using (var comando = conexion.CreateCommand())
            {
                comando.CommandText = @"
                    UPDATE usuario
                    SET intentos_fallidos = intentos_fallidos + 1
                    WHERE id_usuario = @idUsuario;";

                comando.Parameters.Add(
                    "@idUsuario",
                    MySqlDbType.Int32
                ).Value = idUsuario;

                conexion.Open();
                comando.ExecuteNonQuery();
            }
        }

        public void ReiniciarIntentosFallidos(int idUsuario)
        {
            using (var conexion = CrearConexion())
            using (var comando = conexion.CreateCommand())
            {
                comando.CommandText = @"
                    UPDATE usuario
                    SET intentos_fallidos = 0
                    WHERE id_usuario = @idUsuario;";

                comando.Parameters.Add(
                    "@idUsuario",
                    MySqlDbType.Int32
                ).Value = idUsuario;

                conexion.Open();
                comando.ExecuteNonQuery();
            }
        }

        public void BloquearUsuario(int idUsuario)
        {
            using (var conexion = CrearConexion())
            using (var comando = conexion.CreateCommand())
            {
                comando.CommandText = @"
                    UPDATE usuario
                    SET estado = 'Bloqueado'
                    WHERE id_usuario = @idUsuario;";

                comando.Parameters.Add(
                    "@idUsuario",
                    MySqlDbType.Int32
                ).Value = idUsuario;

                conexion.Open();
                comando.ExecuteNonQuery();
            }
        }
    }
}