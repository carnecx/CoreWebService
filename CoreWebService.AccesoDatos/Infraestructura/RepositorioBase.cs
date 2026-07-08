using System;
using MySql.Data.MySqlClient;

namespace CoreWebService.AccesoDatos.Infraestructura
{
    public class RepositorioBase
    {
        private readonly string cadenaConexion;

        public RepositorioBase(string cadenaConexion)
        {
            this.cadenaConexion = cadenaConexion;
        }

        protected MySqlConnection CrearConexion()
        {
            return new MySqlConnection(cadenaConexion);
        }
    }
}
