using System.Collections.Generic;
using CoreWebService.AccesoDatos.Repositorios;
using CoreWebService.Modelos;

namespace CoreWebService.LogicaNegocio.Servicios
{
    public class OferenteServicio
    {
        private readonly OferenteRepositorio repositorio;

        public OferenteServicio(string cadenaConexion)
        {
            repositorio = new OferenteRepositorio(cadenaConexion);
        }

        public List<OferenteElegible> ObtenerElegiblesPorPuesto(string codigoPuesto)
        {
            return repositorio.ObtenerElegiblesPorPuesto(codigoPuesto);
        }

        public OferenteDetalle ObtenerDetalle(string identificacion)
        {
            return repositorio.ObtenerDetallePorIdentificacion(identificacion);
        }
    }
}