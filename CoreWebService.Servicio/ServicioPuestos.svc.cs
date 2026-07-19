using System.Collections.Generic;
using System.Configuration;
using CoreWebService.LogicaNegocio.Servicios;
using CoreWebService.Modelos;

namespace CoreWebService.Servicio
{
    public class ServicioPuestos : IServicioPuestos
    {
        private readonly PuestoServicio puestoServicio;

        public ServicioPuestos()
        {
            var cadenaConexion = ConfigurationManager.ConnectionStrings["CoreWebServiceDb"].ConnectionString;
            puestoServicio = new PuestoServicio(cadenaConexion);
        }

        public List<Puesto> ObtenerPuestosActivos()
        {
            return puestoServicio.ObtenerActivos();
        }

        public ConcursoDisponible ObtenerConcursoPorId(string idConcurso)
        {
            int id;
            if (!int.TryParse(idConcurso, out id))
            {
                return null;
            }
            return puestoServicio.ObtenerConcursoPorId(id);
        }

        public List<ConcursoDisponible> ObtenerConcursosVigentes()
        {
            return puestoServicio.ObtenerConcursosVigentes();
        }
    }
}