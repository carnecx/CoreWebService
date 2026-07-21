using System;
using System.Collections.Generic;
using System.Configuration;
using CoreWebService.LogicaNegocio.Servicios;
using CoreWebService.Modelos;

namespace CoreWebService.Servicio
{
    // servicio wcf para los puestos y concursos
    public class ServicioPuestos : IServicioPuestos
    {
        // servicio de logica de negocio
        private readonly PuestoServicio puestoServicio;

        // constructor
        public ServicioPuestos()
        {
            var cadenaConexion =
                ConfigurationManager.ConnectionStrings["CoreWebServiceDb"].ConnectionString;

            puestoServicio =
                new PuestoServicio(cadenaConexion);
        }

        // obtiene los puestos activos
        public List<Puesto> ObtenerPuestosActivos()
        {
            try
            {
                return puestoServicio.ObtenerActivos();
            }
            catch
            {
                throw;
            }
        }

        // obtiene un concurso por id
        public ConcursoDisponible ObtenerConcursoPorId(string idConcurso)
        {
            try
            {
                int id;

                if (!int.TryParse(idConcurso, out id))
                {
                    return null;
                }

                return puestoServicio.ObtenerConcursoPorId(id);
            }
            catch
            {
                throw;
            }
        }

        // obtiene los concursos vigentes
        public List<ConcursoDisponible> ObtenerConcursosVigentes()
        {
            try
            {
                return puestoServicio.ObtenerConcursosVigentes();
            }
            catch
            {
                throw;
            }
        }
    }
}