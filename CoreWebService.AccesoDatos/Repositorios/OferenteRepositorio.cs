using System;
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

        public int GuardarOferenteYRelaciones(OferenteRegistro datos)
        {
            using (var conexion = CrearConexion())
            {
                conexion.Open();
                using (var transaccion = conexion.BeginTransaction())
                {
                    try
                    {
                        int? idExistente = null;
                        using (var cmd = conexion.CreateCommand())
                        {
                            cmd.Transaction = transaccion;
                            cmd.CommandText = "SELECT id_oferente FROM oferente WHERE identificacion = @identificacion";
                            cmd.Parameters.AddWithValue("@identificacion", datos.Identificacion);
                            var r = cmd.ExecuteScalar();
                            if (r != null) idExistente = Convert.ToInt32(r);
                        }

                        int idOferente;
                        if (idExistente.HasValue)
                        {
                            idOferente = idExistente.Value;
                            using (var cmd = conexion.CreateCommand())
                            {
                                cmd.Transaction = transaccion;
                                cmd.CommandText = @"UPDATE oferente SET tipo_identificacion=@tipo,
                                    nombre_completo=@nombre, fecha_nacimiento=@fecha, ruta_curriculum=@ruta
                                    WHERE id_oferente=@id";
                                cmd.Parameters.AddWithValue("@tipo", datos.TipoIdentificacion);
                                cmd.Parameters.AddWithValue("@nombre", datos.NombreCompleto);
                                cmd.Parameters.AddWithValue("@fecha", datos.FechaNacimiento);
                                cmd.Parameters.AddWithValue("@ruta", datos.RutaCurriculum);
                                cmd.Parameters.AddWithValue("@id", idOferente);
                                cmd.ExecuteNonQuery();
                            }
                            using (var cmd = conexion.CreateCommand())
                            {
                                cmd.Transaction = transaccion;
                                cmd.CommandText = "DELETE FROM oferente_correo WHERE id_oferente=@id";
                                cmd.Parameters.AddWithValue("@id", idOferente);
                                cmd.ExecuteNonQuery();
                            }
                            using (var cmd = conexion.CreateCommand())
                            {
                                cmd.Transaction = transaccion;
                                cmd.CommandText = "DELETE FROM oferente_telefono WHERE id_oferente=@id";
                                cmd.Parameters.AddWithValue("@id", idOferente);
                                cmd.ExecuteNonQuery();
                            }
                        }
                        else
                        {
                            using (var cmd = conexion.CreateCommand())
                            {
                                cmd.Transaction = transaccion;
                                cmd.CommandText = @"INSERT INTO oferente
                                    (identificacion, tipo_identificacion, nombre_completo, fecha_nacimiento, ruta_curriculum)
                                    VALUES (@identificacion, @tipo, @nombre, @fecha, @ruta);
                                    SELECT LAST_INSERT_ID();";
                                cmd.Parameters.AddWithValue("@identificacion", datos.Identificacion);
                                cmd.Parameters.AddWithValue("@tipo", datos.TipoIdentificacion);
                                cmd.Parameters.AddWithValue("@nombre", datos.NombreCompleto);
                                cmd.Parameters.AddWithValue("@fecha", datos.FechaNacimiento);
                                cmd.Parameters.AddWithValue("@ruta", datos.RutaCurriculum);
                                idOferente = Convert.ToInt32(cmd.ExecuteScalar());
                            }
                        }

                        using (var cmd = conexion.CreateCommand())
                        {
                            cmd.Transaction = transaccion;
                            cmd.CommandText = "INSERT INTO oferente_correo (id_oferente, correo) VALUES (@id, @correo)";
                            var pId = cmd.Parameters.Add("@id", MySqlDbType.Int32);
                            var pCorreo = cmd.Parameters.Add("@correo", MySqlDbType.VarChar);
                            foreach (var correo in datos.Correos)
                            {
                                pId.Value = idOferente; pCorreo.Value = correo;
                                cmd.ExecuteNonQuery();
                            }
                        }

                        using (var cmd = conexion.CreateCommand())
                        {
                            cmd.Transaction = transaccion;
                            cmd.CommandText = "INSERT INTO oferente_telefono (id_oferente, telefono) VALUES (@id, @telefono)";
                            var pId = cmd.Parameters.Add("@id", MySqlDbType.Int32);
                            var pTel = cmd.Parameters.Add("@telefono", MySqlDbType.VarChar);
                            foreach (var tel in datos.Telefonos)
                            {
                                pId.Value = idOferente; pTel.Value = tel;
                                cmd.ExecuteNonQuery();
                            }
                        }

                        if (!string.IsNullOrWhiteSpace(datos.CodigoConcurso))
                        {
                            using (var cmd = conexion.CreateCommand())
                            {
                                cmd.Transaction = transaccion;
                                cmd.CommandText = @"INSERT IGNORE INTO oferente_concurso (id_oferente, id_concurso)
                                    SELECT @idOferente, c.id_concurso FROM concurso c WHERE c.codigo=@codigo";
                                cmd.Parameters.AddWithValue("@idOferente", idOferente);
                                cmd.Parameters.AddWithValue("@codigo", datos.CodigoConcurso);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        transaccion.Commit();
                        return idOferente;
                    }
                    catch
                    {
                        transaccion.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}