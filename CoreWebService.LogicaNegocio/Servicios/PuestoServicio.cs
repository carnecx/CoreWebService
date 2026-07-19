using System.Collections.Generic;
using CoreWebService.AccesoDatos.Repositorios;
using CoreWebService.Modelos;

namespace CoreWebService.LogicaNegocio.Servicios
{
    public class PuestoServicio
    {
        private readonly PuestoRepositorio repositorio;

        public PuestoServicio(string cadenaConexion)
        {
            repositorio = new PuestoRepositorio(cadenaConexion);
        }

        public List<Puesto> ObtenerActivos()
        {
            return repositorio.ObtenerActivos();
        }

        public ConcursoDisponible ObtenerConcursoPorId(int idConcurso)
        {
            return repositorio.ObtenerConcursoPorId(idConcurso);
        }

        public List<ConcursoDisponible> ObtenerConcursosVigentes()
        {
            return repositorio.ObtenerVigentes();
        }
    }
}