using System.Collections.Generic;
using System.ServiceModel;
using System.ServiceModel.Web;
using CoreWebService.Modelos;

namespace CoreWebService.Servicio
{
    [ServiceContract]
    public interface IServicioPuestos
    {
        [OperationContract]
        [WebGet(UriTemplate = "ObtenerPuestosActivos", ResponseFormat = WebMessageFormat.Json)]
        List<Puesto> ObtenerPuestosActivos();

        [OperationContract]
        [WebGet(UriTemplate = "ObtenerConcursoPorId/{idConcurso}", ResponseFormat = WebMessageFormat.Json)]
        ConcursoDisponible ObtenerConcursoPorId(string idConcurso);

        [OperationContract]
        [WebGet(UriTemplate = "ObtenerConcursosVigentes", ResponseFormat = WebMessageFormat.Json)]
        List<ConcursoDisponible> ObtenerConcursosVigentes();
    }
}