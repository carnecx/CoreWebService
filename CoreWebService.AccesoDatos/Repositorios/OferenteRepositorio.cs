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

        public OferenteDetalle ObtenerDetallePorIdentificacion(string identificacion)
        {
            OferenteDetalle oferente = null;
            int idOferente = 0;

            using (var conexion = CrearConexion())
            {
                conexion.Open();

                using (var comando = conexion.CreateCommand())
                {
                    comando.CommandText = @"
                        SELECT id_oferente, identificacion, tipo_identificacion,
                               nombre_completo, fecha_nacimiento
                        FROM oferente
                        WHERE identificacion = @identificacion;";
                    comando.Parameters.AddWithValue("@identificacion", identificacion);

                    using (var lector = comando.ExecuteReader())
                    {
                        if (!lector.Read())
                        {
                            return null;
                        }

                        idOferente = lector.GetInt32("id_oferente");
                        oferente = new OferenteDetalle
                        {
                            IdOferente = idOferente,
                            Identificacion = lector.GetString("identificacion"),
                            TipoIdentificacion = lector.GetString("tipo_identificacion"),
                            NombreCompleto = lector.GetString("nombre_completo"),
                            FechaNacimiento = lector.GetDateTime("fecha_nacimiento").ToString("yyyy-MM-dd")
                        };
                    }
                }

                using (var comando = conexion.CreateCommand())
                {
                    comando.CommandText = "SELECT correo FROM oferente_correo WHERE id_oferente = @id;";
                    comando.Parameters.AddWithValue("@id", idOferente);
                    using (var lector = comando.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            oferente.Correos.Add(lector.GetString("correo"));
                        }
                    }
                }

                using (var comando = conexion.CreateCommand())
                {
                    comando.CommandText = "SELECT telefono FROM oferente_telefono WHERE id_oferente = @id;";
                    comando.Parameters.AddWithValue("@id", idOferente);
                    using (var lector = comando.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            oferente.Telefonos.Add(lector.GetString("telefono"));
                        }
                    }
                }

                using (var comando = conexion.CreateCommand())
                {
                    comando.CommandText = @"
                        SELECT ie.nombre AS institucion, pa.titulo, pa.fecha_inicio, pa.fecha_fin
                        FROM preparacion_academica pa
                        INNER JOIN institucion_educativa ie ON ie.id_institucion = pa.id_institucion
                        WHERE pa.id_oferente = @id;";
                    comando.Parameters.AddWithValue("@id", idOferente);
                    using (var lector = comando.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            oferente.PreparacionAcademica.Add(new PreparacionAcademicaDto
                            {
                                Institucion = lector.GetString("institucion"),
                                Titulo = lector.GetString("titulo"),
                                FechaInicio = lector.GetDateTime("fecha_inicio").ToString("yyyy-MM-dd"),
                                FechaFin = lector.GetDateTime("fecha_fin").ToString("yyyy-MM-dd")
                            });
                        }
                    }
                }

                using (var comando = conexion.CreateCommand())
                {
                    comando.CommandText = @"
                        SELECT empresa, puesto_desempenado, fecha_inicio, fecha_fin
                        FROM experiencia_laboral
                        WHERE id_oferente = @id;";
                    comando.Parameters.AddWithValue("@id", idOferente);
                    using (var lector = comando.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            oferente.ExperienciaLaboral.Add(new ExperienciaLaboralDto
                            {
                                Empresa = lector.GetString("empresa"),
                                PuestoDesempenado = lector.GetString("puesto_desempenado"),
                                FechaInicio = lector.GetDateTime("fecha_inicio").ToString("yyyy-MM-dd"),
                                FechaFin = lector.GetDateTime("fecha_fin").ToString("yyyy-MM-dd")
                            });
                        }
                    }
                }
            }

            return oferente;
        }
    }
} 