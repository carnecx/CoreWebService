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

        public List<ConcursoDisponible> ObtenerVigentes()
        {
            var concursos = new List<ConcursoDisponible>();
            using (var conexion = CrearConexion())
            using (var comando = conexion.CreateCommand())
            {
                comando.CommandText = @"
                    SELECT c.id_concurso, c.codigo AS codigo_concurso, c.estado, p.nombre AS nombre_puesto
                    FROM concurso c
                    INNER JOIN puesto p ON p.id_puesto = c.id_puesto
                    WHERE c.estado = 'Vigente'
                    ORDER BY p.nombre ASC;";
                conexion.Open();
                using (var lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        concursos.Add(new ConcursoDisponible
                        {
                            IdConcurso = lector.GetInt32("id_concurso"),
                            CodigoConcurso = lector.GetString("codigo_concurso"),
                            Estado = lector.GetString("estado"),
                            NombrePuesto = lector.GetString("nombre_puesto")
                        });
                    }
                }
            }
            return concursos;
        }

        public ConcursoDisponible ObtenerConcursoPorId(int idConcurso)
        {
            using (var conexion = CrearConexion())
            using (var comando = conexion.CreateCommand())
            {
                comando.CommandText = @"
                    SELECT c.id_concurso, c.codigo AS codigo_concurso, c.estado, p.nombre AS nombre_puesto
                    FROM concurso c
                    INNER JOIN puesto p ON p.id_puesto = c.id_puesto
                    WHERE c.id_concurso = @id;";
                comando.Parameters.AddWithValue("@id", idConcurso);
                conexion.Open();
                using (var lector = comando.ExecuteReader())
                {
                    if (lector.Read())
                    {
                        return new ConcursoDisponible
                        {
                            IdConcurso = lector.GetInt32("id_concurso"),
                            CodigoConcurso = lector.GetString("codigo_concurso"),
                            Estado = lector.GetString("estado"),
                            NombrePuesto = lector.GetString("nombre_puesto")
                        };
                    }
                    return null;
                }
            }
        }
    }
}