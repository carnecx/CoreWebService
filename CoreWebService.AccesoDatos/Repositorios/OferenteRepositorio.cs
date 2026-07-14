using System.Collections.Generic;
using MySql.Data.MySqlClient;
using CoreWebService.AccesoDatos.Infraestructura;
using CoreWebService.Modelos;

namespace CoreWebService.AccesoDatos.Repositorios
{
    public class OferenteRepositorio : RepositorioBase
    {
        public OferenteRepositorio(string cadenaConexion) : base(cadenaConexion) { }

        public List<OferenteElegible> ObtenerElegiblesPorPuesto(string codigoPuesto)
        {
            var oferentes = new List<OferenteElegible>();

            using (var conexion = CrearConexion())
            {
                conexion.Open();

                using (var comando = conexion.CreateCommand())
                {
                    comando.CommandText = @"
                        SELECT DISTINCT o.id_oferente, o.identificacion, o.nombre_completo
                        FROM oferente o
                        INNER JOIN oferente_concurso oc ON oc.id_oferente = o.id_oferente
                        INNER JOIN concurso c ON c.id_concurso = oc.id_concurso
                        INNER JOIN puesto p ON p.id_puesto = c.id_puesto
                        WHERE p.codigo = @codigoPuesto;";
                    comando.Parameters.AddWithValue("@codigoPuesto", codigoPuesto);

                    using (var lector = comando.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            oferentes.Add(new OferenteElegible
                            {
                                IdOferente = lector.GetInt32("id_oferente"),
                                Identificacion = lector.GetString("identificacion"),
                                NombreCompleto = lector.GetString("nombre_completo")
                            });
                        }
                    }
                }
            }

            return oferentes;
        }
    }
}