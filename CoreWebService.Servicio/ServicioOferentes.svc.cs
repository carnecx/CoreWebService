using System.Collections.Generic;
using System.Configuration;
using CoreWebService.LogicaNegocio.Servicios;
using CoreWebService.Modelos;

namespace CoreWebService.Servicio
{
public class ServicioOferentes : IServicioOferentes
{
private readonly OferenteServicio oferenteServicio;

public ServicioOferentes()
{
var cadenaConexion = ConfigurationManager.ConnectionStrings["CoreWebServiceDb"].ConnectionString;
oferenteServicio = new OferenteServicio(cadenaConexion);
}

public List<OferenteElegible> ObtenerElegiblesPorPuesto(string codigoPuesto)
        {
            return oferenteServicio.ObtenerElegiblesPorPuesto(codigoPuesto);
        }

        public OferenteDetalle ObtenerDetalle(string identificacion)
        {
            return oferenteServicio.ObtenerDetalle(identificacion);
        }

        public OferenteRegistroResultado RegistrarOferente(OferenteRegistro datos)
        {
            return oferenteServicio.RegistrarOferente(datos);
        }
    }
}