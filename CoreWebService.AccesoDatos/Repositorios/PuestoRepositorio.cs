using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using CoreWebService.AccesoDatos.Infraestructura;
using CoreWebService.Modelos;

namespace CoreWebService.AccesoDatos.Repositorios
{
    public class PuestoRepositorio : RepositorioBase
    {
        public PuestoRepositorio(string cadenaConexion) : base(cadenaConexion)
        {
        }

        public List<Puesto> ObtenerActivos()
        {
            var puestos = new List<Puesto>();
            using (var conexion = CrearConexion())

            using (var comando = conexion.CreateCommand())
            {
                comando.CommandText = "SELECT id_puesto, codigo, nombre FROM puesto ORDER BY nombre;";
                conexion.Open();
                using (var lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        puestos.Add(new Puesto
                        {
                            IdPuesto = lector.GetInt32("id_puesto"),
                            Codigo = lector.GetString("codigo"),
                            Nombre = lector.GetString("nombre")
                        });
                    }
                }
            }
            return puestos;
        }
    }
}