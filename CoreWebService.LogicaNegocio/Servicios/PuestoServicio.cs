using System;
using System.Collections.Generic;
using System.Text;
using CoreWebService.AccesoDatos.Repositorios;
using CoreWebService.Modelos;

namespace CoreWebService.LogicaNegocio.Servicios
{
    // servicio encargado de la logica de puestos y concursos
    public class PuestoServicio
    {
        // usuario temporal mientras se obtiene el usuario autenticado
        private const int IdUsuarioSistema = 1;

        // repositorio de puestos
        private readonly PuestoRepositorio repositorio;

        // servicio de bitacora
        private readonly BitacoraServicio bitacoraServicio;

        // constructor
        public PuestoServicio(string cadenaConexion)
        {
            repositorio = new PuestoRepositorio(cadenaConexion);
            bitacoraServicio = new BitacoraServicio(cadenaConexion);
        }

        // obtiene los puestos activos
        public List<Puesto> ObtenerActivos()
        {
            try
            {
                List<Puesto> puestos = repositorio.ObtenerActivos();

                bitacoraServicio.Registrar(
                    IdUsuarioSistema,
                    "El usuario consulta los puestos activos."
                );

                return puestos;
            }
            catch (Exception ex)
            {
                bitacoraServicio.Registrar(
                    IdUsuarioSistema,
                    "CORE - error tecnico. " +
                    CrearJsonError(
                        "PuestoServicio",
                        "ObtenerActivos",
                        ex
                    )
                );

                throw;
            }
        }

        // obtiene un concurso por id
        public ConcursoDisponible ObtenerConcursoPorId(int idConcurso)
        {
            try
            {
                ConcursoDisponible concurso =
                    repositorio.ObtenerConcursoPorId(idConcurso);

                bitacoraServicio.Registrar(
                    IdUsuarioSistema,
                    "El usuario consulta un concurso. {\"idConcurso\":" +
                    idConcurso +
                    "}"
                );

                return concurso;
            }
            catch (Exception ex)
            {
                bitacoraServicio.Registrar(
                    IdUsuarioSistema,
                    "CORE - error tecnico. " +
                    CrearJsonError(
                        "PuestoServicio",
                        "ObtenerConcursoPorId",
                        ex
                    )
                );

                throw;
            }
        }

        // obtiene los concursos vigentes
        public List<ConcursoDisponible> ObtenerConcursosVigentes()
        {
            try
            {
                List<ConcursoDisponible> concursos =
                    repositorio.ObtenerVigentes();

                bitacoraServicio.Registrar(
                    IdUsuarioSistema,
                    "El usuario consulta los concursos vigentes."
                );

                return concursos;
            }
            catch (Exception ex)
            {
                bitacoraServicio.Registrar(
                    IdUsuarioSistema,
                    "CORE - error tecnico. " +
                    CrearJsonError(
                        "PuestoServicio",
                        "ObtenerConcursosVigentes",
                        ex
                    )
                );

                throw;
            }
        }

        // crea un json para registrar errores
        private string CrearJsonError(
            string modulo,
            string metodo,
            Exception ex)
        {
            StringBuilder json = new StringBuilder();

            json.Append("{");
            json.Append("\"modulo\":\"");
            json.Append(EscaparJson(modulo));
            json.Append("\",");

            json.Append("\"metodo\":\"");
            json.Append(EscaparJson(metodo));
            json.Append("\",");

            json.Append("\"tipoError\":\"");
            json.Append(EscaparJson(ex.GetType().Name));
            json.Append("\",");

            json.Append("\"mensaje\":\"");
            json.Append(EscaparJson(ex.Message));
            json.Append("\"");

            json.Append("}");

            return json.ToString();
        }

        // escapa caracteres especiales para json
        private string EscaparJson(string texto)
        {
            if (texto == null)
            {
                return "";
            }

            return texto
                .Replace("\\", "\\\\")
                .Replace("\"", "\\\"")
                .Replace("\r", "\\r")
                .Replace("\n", "\\n");
        }
    }
}