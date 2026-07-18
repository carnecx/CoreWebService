using System.Collections.Generic;
using System.ServiceModel;
using System.ServiceModel.Web;
using CoreWebService.Modelos;

namespace CoreWebService.Servicio
{
    [ServiceContract]
    public interface IServicioOferentes
    {
        [OperationContract]
        [WebGet(UriTemplate = "ObtenerElegibles/{codigoPuesto}", ResponseFormat = WebMessageFormat.Json)]
        List<OferenteElegible> ObtenerElegiblesPorPuesto(string codigoPuesto);

        [OperationContract]
        [WebGet(UriTemplate = "ObtenerDetalle/{identificacion}", ResponseFormat = WebMessageFormat.Json)]
        OferenteDetalle ObtenerDetalle(string identificacion);

        [OperationContract]
        [WebInvoke(
            Method = "POST",
            UriTemplate = "RegistrarOferente",
            RequestFormat = WebMessageFormat.Json,
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Bare)]
        OferenteRegistroResultado RegistrarOferente(OferenteRegistro datos);
    }
}