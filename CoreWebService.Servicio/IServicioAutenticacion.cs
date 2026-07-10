using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;

namespace CoreWebService.Servicio
{
    [ServiceContract]
    public interface IServicioAutenticacion
    {
        [OperationContract]
        [WebInvoke(
            Method = "POST",
            UriTemplate = "/Autenticar",
            RequestFormat = WebMessageFormat.Json,
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Bare)]
        RespuestaAutenticacion Autenticar(
            SolicitudAutenticacion solicitud);
    }

    [DataContract]
    public class SolicitudAutenticacion
    {
        [DataMember]
        public string Usuario { get; set; }

        [DataMember]
        public string Contrasena { get; set; }
    }

    [DataContract]
    public class RespuestaAutenticacion
    {
        [DataMember]
        public bool Exito { get; set; }

        [DataMember]
        public string Mensaje { get; set; }

        [DataMember]
        public int IdUsuario { get; set; }

        [DataMember]
        public string NombreCompleto { get; set; }

        [DataMember]
        public string Rol { get; set; }
    }
}