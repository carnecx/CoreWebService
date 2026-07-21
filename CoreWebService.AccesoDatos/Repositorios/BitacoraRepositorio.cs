using MySql.Data.MySqlClient;
using CoreWebService.AccesoDatos.Infraestructura;

namespace CoreWebService.AccesoDatos.Repositorios
{
    // repositorio encargado de guardar registros en la tabla bitacora
    public class BitacoraRepositorio : RepositorioBase
    {
        // recibe la cadena de conexion y la envia a la clase base
        public BitacoraRepositorio(string cadenaConexion)
            : base(cadenaConexion)
        {
        }

        // registra una accion realizada por un usuario
        public void Registrar(
            int idUsuario,
            string descripcion)
        {
            // evita guardar un valor nulo
            if (descripcion == null)
            {
                descripcion = string.Empty;
            }

            // crea y libera automaticamente la conexion
            using (var conexion = CrearConexion())

            // crea y libera automaticamente el comando sql
            using (var comando = conexion.CreateCommand())
            {
                // inserta el usuario y la descripcion
                // la fecha se genera automaticamente en mysql
                comando.CommandText = @"
                    INSERT INTO bitacora
                    (
                        id_usuario,
                        descripcion
                    )
                    VALUES
                    (
                        @idUsuario,
                        @descripcion
                    );";

                // agrega el identificador del usuario como parametro
                comando.Parameters.Add(
                    "@idUsuario",
                    MySqlDbType.Int32
                ).Value = idUsuario;

                // agrega la descripcion como parametro
                comando.Parameters.Add(
                    "@descripcion",
                    MySqlDbType.Text
                ).Value = descripcion;

                // abre la conexion con mysql
                conexion.Open();

                // ejecuta el registro en la tabla
                comando.ExecuteNonQuery();
            }
        }
    }
}